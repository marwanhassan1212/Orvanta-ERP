
using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Sales;

namespace Orvanta.Services.Implementations
{
    public class SalesOrderService : ISalesOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SalesOrderService(
            IUnitOfWork unitOfWork,
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _userManager = userManager;
        }

        // =====================================================
        // GET ALL
        // =====================================================

        public async Task<SalesOrderIndexViewModel> GetAllAsync(
            SalesOrderIndexViewModel model)
        {
            model.PageNumber = Math.Max(1, model.PageNumber);
            model.PageSize = Math.Clamp(model.PageSize, 1, 100);

            var result = await _unitOfWork.SalesOrders.GetAllAsync(
                model.SearchTerm,
                model.CustomerId,
                model.Status,
                model.FromDate,
                model.ToDate,
                model.PageNumber,
                model.PageSize);

            var orders = result.SalesOrders.ToList();

            var userIds = orders
                .Select(o => o.CreatedByUserId)
                .Distinct()
                .ToList();

            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName ?? "Unknown");

            model.SalesOrders = orders.Select(order =>
                new SalesOrderListViewModel
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    CustomerName = order.Customer.Name,
                    OrderDate = order.OrderDate,
                    ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    CreatedByName = users.GetValueOrDefault(
                        order.CreatedByUserId, "Unknown")
                }).ToList();

            model.TotalCount = result.TotalCount;

            return model;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<SalesOrderDetailsViewModel?> GetByIdAsync(int id)
        {
            var order = await _unitOfWork.SalesOrders.GetByIdAsync(id);

            if (order == null)
                return null;

            return new SalesOrderDetailsViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.Name,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                Status = order.Status,
                SubTotal = order.SubTotal,
                Discount = order.Discount,
                TaxAmount = order.TaxAmount,
                TotalAmount = order.TotalAmount,
                Notes = order.Notes,
                CreatedByName = order.CreatedByUser.UserName ?? "Unknown",
                CreatedAt = order.CreatedAt,
                ApprovedByName = order.ApprovedByUser?.UserName,
                ApprovedAt = order.ApprovedAt,

                Items = order.Items.Select(item =>
                    new SalesOrderItemDetailsViewModel
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        SKU = item.Product.SKU,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Discount = item.Discount,
                        LineTotal = item.LineTotal
                    }).ToList()
            };
        }

        // =====================================================
        // CREATE
        // =====================================================

        public async Task<int> CreateAsync(
            SalesOrderCreateViewModel model,
            string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Id == model.CustomerId);

                if (customer == null)
                    throw new InvalidOperationException("Customer not found.");

                if (!customer.IsActive)
                    throw new InvalidOperationException("Customer is inactive.");

                ValidateOrderDates(
                    model.OrderDate,
                    model.ExpectedDeliveryDate);

                var prepared = await PrepareItemsAsync(model.Items);

                var totals = CalculateTotals(
                    prepared,
                    model.Discount);

                var order = new SalesOrder
                {
                    OrderNumber = await GenerateOrderNumberAsync(),
                    CustomerId = model.CustomerId,
                    OrderDate = model.OrderDate,
                    ExpectedDeliveryDate = model.ExpectedDeliveryDate,
                    Status = SalesOrderStatus.Draft,
                    SubTotal = totals.SubTotal,
                    Discount = totals.Discount,
                    TaxAmount = 0,
                    TotalAmount = totals.TotalAmount,
                    Notes = NormalizeNotes(model.Notes),
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    Items = prepared
                };

                await _unitOfWork.SalesOrders.AddAsync(order);

                await _unitOfWork.SaveChangesAsync();

                await AddAuditLogAsync(
                    userId,
                    "Create",
                    order.Id,
                    null,
                    new
                    {
                        order.OrderNumber,
                        order.Status,
                        order.TotalAmount
                    });

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return order.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================================
        // UPDATE
        // =====================================================

        public async Task<bool> UpdateAsync(
            SalesOrderEditViewModel model,
            string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var order = await _context.SalesOrders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == model.Id);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                if (order.Status != SalesOrderStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft sales orders can be modified.");

                if (order.CreatedByUserId != userId)
                    throw new UnauthorizedAccessException(
                        "You cannot modify this sales order.");

                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Id == model.CustomerId);

                if (customer == null || !customer.IsActive)
                    throw new InvalidOperationException(
                        "Customer is invalid or inactive.");

                ValidateOrderDates(
                    model.OrderDate,
                    model.ExpectedDeliveryDate);

                // Validate submitted item IDs belong to this order.

                var submittedIds = model.Items
                    .Where(i => i.Id > 0)
                    .Select(i => i.Id)
                    .ToList();

                if (submittedIds.Distinct().Count() != submittedIds.Count)
                    throw new InvalidOperationException(
                        "Duplicate sales order item IDs.");

                if (submittedIds.Any(id =>
                    order.Items.All(existing => existing.Id != id)))
                {
                    throw new InvalidOperationException(
                        "Invalid sales order item.");
                }

                var prepared = await PrepareItemsAsync(
                    model.Items.Select(i =>
                        new SalesOrderItemCreateViewModel
                        {
                            ProductId = i.ProductId,
                            Quantity = i.Quantity,
                            Discount = i.Discount
                        }).ToList());

                var totals = CalculateTotals(
                    prepared,
                    model.Discount);

                // Remove old items and replace them with validated items.

                _context.SalesOrderItems.RemoveRange(order.Items);

                order.Items = prepared;

                order.CustomerId = model.CustomerId;
                order.OrderDate = model.OrderDate;
                order.ExpectedDeliveryDate = model.ExpectedDeliveryDate;
                order.SubTotal = totals.SubTotal;
                order.Discount = totals.Discount;
                order.TaxAmount = 0;
                order.TotalAmount = totals.TotalAmount;
                order.Notes = NormalizeNotes(model.Notes);

                _unitOfWork.SalesOrders.Update(order);

                await AddAuditLogAsync(
                    userId,
                    "Update",
                    order.Id,
                    null,
                    new
                    {
                        order.OrderNumber,
                        order.TotalAmount,
                        order.Status
                    });

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================================
        // SUBMIT
        // =====================================================

        public async Task<bool> SubmitAsync(int id, string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.SalesOrders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                if (order.CreatedByUserId != userId)
                    throw new UnauthorizedAccessException(
                        "You cannot submit this sales order.");

                if (order.Status != SalesOrderStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft orders can be submitted.");

                if (!order.Items.Any())
                    throw new InvalidOperationException(
                        "Sales order must contain at least one item.");

                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Id == order.CustomerId);

                if (customer == null || !customer.IsActive)
                    throw new InvalidOperationException(
                        "Customer is inactive.");

                // Revalidate products and refresh their prices.

                var productIds = order.Items
                    .Select(i => i.ProductId)
                    .ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                decimal subTotal = 0;
                decimal itemDiscount = 0;

                foreach (var item in order.Items)
                {
                    if (!products.TryGetValue(item.ProductId, out var product))
                        throw new InvalidOperationException(
                            "Product not found.");

                    if (!product.IsActive)
                        throw new InvalidOperationException(
                            $"Product {product.Name} is inactive.");

                    if (item.Quantity <= 0 || item.Discount < 0)
                        throw new InvalidOperationException(
                            "Invalid item quantity or discount.");

                    var gross = item.Quantity * product.SellingPrice;

                    if (item.Discount > gross)
                        throw new InvalidOperationException(
                            "Item discount exceeds its value.");

                    item.UnitPrice = product.SellingPrice;
                    item.LineTotal = gross - item.Discount;

                    subTotal += gross;
                    itemDiscount += item.Discount;
                }

                if (order.Discount < 0 ||
                    order.Discount > subTotal - itemDiscount)
                    throw new InvalidOperationException(
                        "Invalid order discount.");

                order.SubTotal = subTotal;
                order.Discount = itemDiscount + order.Discount;
                order.TaxAmount = 0;
                order.TotalAmount = subTotal - order.Discount;

                order.Status = SalesOrderStatus.Pending;

                await AddAuditLogAsync(
                    userId,
                    "Submit",
                    order.Id,
                    SalesOrderStatus.Draft.ToString(),
                    SalesOrderStatus.Pending.ToString());

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================================
        // APPROVE + STOCK RESERVATION
        // =====================================================

        public async Task<bool> ApproveAsync(int id, string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var isAdmin = await _userManager.IsInRoleAsync(
                    await GetUserAsync(userId), "Admin");

                var isManager = await _userManager.IsInRoleAsync(
                    await GetUserAsync(userId), "Manager");

                if (!isAdmin && !isManager)
                    throw new UnauthorizedAccessException(
                        "You are not authorized to approve sales orders.");

                var order = await _context.SalesOrders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                if (order.Status != SalesOrderStatus.Pending)
                    throw new InvalidOperationException(
                        "Sales order is not pending approval.");

                if (order.CreatedByUserId == userId && !isAdmin)
                    throw new InvalidOperationException(
                        "You cannot approve your own sales order.");

                // Validate customer.

                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Id == order.CustomerId);

                if (customer == null || !customer.IsActive)
                    throw new InvalidOperationException(
                        "Customer is inactive.");

                // Prevent duplicate reservations.

                var alreadyReserved = await _context.SalesOrderReservations
                    .AnyAsync(r => r.SalesOrderId == order.Id);

                if (alreadyReserved)
                    throw new InvalidOperationException(
                        "Stock has already been reserved for this order.");

                foreach (var item in order.Items)
                {
                    var remainingQuantity = item.Quantity;

                    // Get available stock from all warehouses.

                    var stocks = await _context.InventoryStocks
                        .Where(s =>
                            s.ProductId == item.ProductId &&
                            s.QuantityOnHand > s.QuantityReserved)
                        .OrderByDescending(s =>
                            s.QuantityOnHand - s.QuantityReserved)
                        .ThenBy(s => s.WarehouseId)
                        .ToListAsync();

                    foreach (var stock in stocks)
                    {
                        if (remainingQuantity <= 0)
                            break;

                        var available =
                            stock.QuantityOnHand - stock.QuantityReserved;

                        var reserveQuantity = Math.Min(
                            available,
                            remainingQuantity);

                        if (reserveQuantity <= 0)
                            continue;

                        // Update reserved stock.

                        stock.QuantityReserved += reserveQuantity;

                        // Record exact reservation.

                        var reservation = new SalesOrderReservation
                        {
                            SalesOrderId = order.Id,
                            SalesOrderItemId = item.Id,
                            InventoryStockId = stock.Id,
                            QuantityReserved = reserveQuantity,
                            QuantityReleased = 0,
                            QuantityDispatched = 0,
                            CreatedAt = DateTime.UtcNow
                        };

                        await _context.SalesOrderReservations.AddAsync(
                            reservation);

                        remainingQuantity -= reserveQuantity;
                    }

                    if (remainingQuantity > 0)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient available stock for product: {item.Product.Name}.");
                    }
                }

                order.Status = SalesOrderStatus.Approved;
                order.ApprovedByUserId = userId;
                order.ApprovedAt = DateTime.UtcNow;

                await AddAuditLogAsync(
                    userId,
                    "Approve",
                    order.Id,
                    SalesOrderStatus.Pending.ToString(),
                    SalesOrderStatus.Approved.ToString());

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================================
        // REJECT
        // =====================================================

        public async Task<bool> RejectAsync(
            int id,
            string userId,
            string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException(
                    "Rejection reason is required.");

            var user = await GetUserAsync(userId);

            if (!await _userManager.IsInRoleAsync(user, "Admin") &&
                !await _userManager.IsInRoleAsync(user, "Manager"))
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to reject sales orders.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.SalesOrders
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                if (order.Status != SalesOrderStatus.Pending)
                    throw new InvalidOperationException(
                        "Only pending sales orders can be rejected.");

                order.Status = SalesOrderStatus.Rejected;

                await AddAuditLogAsync(
                    userId,
                    "Reject",
                    order.Id,
                    SalesOrderStatus.Pending.ToString(),
                    new
                    {
                        Status = SalesOrderStatus.Rejected.ToString(),
                        Reason = reason.Trim()
                    });

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================================
        // CANCEL + RELEASE RESERVATIONS
        // =====================================================

        public async Task<bool> CancelAsync(
            int id,
            string userId,
            string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException(
                    "Cancellation reason is required.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var user = await GetUserAsync(userId);

                var isAdmin = await _userManager.IsInRoleAsync(
                    user, "Admin");

                var isManager = await _userManager.IsInRoleAsync(
                    user, "Manager");

                var order = await _context.SalesOrders
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                if (order.Status == SalesOrderStatus.Delivered ||
                    order.Status == SalesOrderStatus.Rejected ||
                    order.Status == SalesOrderStatus.Cancelled)
                {
                    throw new InvalidOperationException(
                        "Sales order cannot be cancelled in its current status.");
                }

                // Employees can cancel their own Draft/Pending orders.
                // Approved orders require Admin or Manager.

                if (order.CreatedByUserId != userId &&
                    !isAdmin && !isManager)
                {
                    throw new UnauthorizedAccessException(
                        "You cannot cancel this sales order.");
                }

                if ((order.Status == SalesOrderStatus.Approved ||
                     order.Status == SalesOrderStatus.Processing ||
                     order.Status == SalesOrderStatus.PartiallyDelivered)
                    && !isAdmin && !isManager)
                {
                    throw new UnauthorizedAccessException(
                        "Manager approval is required to cancel this order.");
                }

                var oldStatus = order.Status;

                // Release only the remaining reserved quantity.
                // Dispatched quantities are never released.

                if (oldStatus == SalesOrderStatus.Approved ||
                    oldStatus == SalesOrderStatus.Processing ||
                    oldStatus == SalesOrderStatus.PartiallyDelivered)
                {
                    var reservations = await _context.SalesOrderReservations
                        .Where(r => r.SalesOrderId == order.Id)
                        .Include(r => r.InventoryStock)
                        .ToListAsync();

                    foreach (var reservation in reservations)
                    {
                        var remainingReserved =
                            reservation.QuantityReserved
                            - reservation.QuantityReleased
                            - reservation.QuantityDispatched;

                        if (remainingReserved <= 0)
                            continue;

                        reservation.InventoryStock.QuantityReserved -=
                            remainingReserved;

                        reservation.QuantityReleased += remainingReserved;
                    }
                }

                order.Status = SalesOrderStatus.Cancelled;

                await AddAuditLogAsync(
                    userId,
                    "Cancel",
                    order.Id,
                    oldStatus.ToString(),
                    new
                    {
                        Status = SalesOrderStatus.Cancelled.ToString(),
                        Reason = reason.Trim()
                    });

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // =====================================================
        // PRIVATE HELPERS
        // =====================================================

        private async Task<List<SalesOrderItem>> PrepareItemsAsync(
            List<SalesOrderItemCreateViewModel> items)
        {
            if (items == null || items.Count == 0)
                throw new InvalidOperationException(
                    "At least one product is required.");

            if (items.GroupBy(i => i.ProductId).Any(g => g.Count() > 1))
                throw new InvalidOperationException(
                    "Duplicate products are not allowed.");

            var productIds = items.Select(i => i.ProductId).ToList();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var result = new List<SalesOrderItem>();

            foreach (var item in items)
            {
                if (item.Quantity <= 0)
                    throw new InvalidOperationException(
                        "Quantity must be greater than zero.");

                if (item.Discount < 0)
                    throw new InvalidOperationException(
                        "Discount cannot be negative.");

                if (!products.TryGetValue(item.ProductId, out var product))
                    throw new InvalidOperationException(
                        "Product not found.");

                if (!product.IsActive)
                    throw new InvalidOperationException(
                        $"Product {product.Name} is inactive.");

                var gross = item.Quantity * product.SellingPrice;

                if (item.Discount > gross)
                    throw new InvalidOperationException(
                        "Item discount cannot exceed its value.");

                result.Add(new SalesOrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.SellingPrice,
                    Discount = item.Discount,
                    LineTotal = gross - item.Discount
                });
            }

            return result;
        }

        private static (
            decimal SubTotal,
            decimal Discount,
            decimal TotalAmount)
            CalculateTotals(
                List<SalesOrderItem> items,
                decimal orderDiscount)
        {
            if (orderDiscount < 0)
                throw new InvalidOperationException(
                    "Order discount cannot be negative.");

            var subTotal = items.Sum(i => i.Quantity * i.UnitPrice);

            var itemDiscount = items.Sum(i => i.Discount);

            if (orderDiscount > subTotal - itemDiscount)
                throw new InvalidOperationException(
                    "Order discount exceeds the remaining amount.");

            var totalDiscount = itemDiscount + orderDiscount;

            var totalAmount = subTotal - totalDiscount;

            return (
                subTotal,
                totalDiscount,
                totalAmount
            );
        }

        private async Task<string> GenerateOrderNumberAsync()
        {
            string orderNumber;

            do
            {
                orderNumber =
                    $"SO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"
                    .Substring(0, 21);

            } while (await _unitOfWork.SalesOrders
                .ExistsByOrderNumberAsync(orderNumber));

            return orderNumber;
        }

        private async Task<ApplicationUser> GetUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new UnauthorizedAccessException(
                    "User not found.");

            return user;
        }

        private static void ValidateOrderDates(
            DateTime orderDate,
            DateTime? expectedDeliveryDate)
        {
            if (expectedDeliveryDate.HasValue &&
                expectedDeliveryDate.Value.Date < orderDate.Date)
            {
                throw new InvalidOperationException(
                    "Expected delivery date cannot be before order date.");
            }
        }

        private static string? NormalizeNotes(string? notes)
        {
            return string.IsNullOrWhiteSpace(notes)
                ? null
                : notes.Trim();
        }

        private async Task AddAuditLogAsync(
            string userId,
            string action,
            int entityId,
            object? oldValues,
            object? newValues)
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = nameof(SalesOrder),
                EntityId = entityId,
                OldValues = oldValues == null
                    ? null
                    : JsonSerializer.Serialize(oldValues),
                NewValues = newValues == null
                    ? null
                    : JsonSerializer.Serialize(newValues),
                IpAddress = null,
                CreatedAt = DateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(log);
        }
    }
}
