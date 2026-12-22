
using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Deliveries;

namespace Orvanta.Services.Implementations
{
    public class DeliveryService : IDeliveryService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DeliveryService(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        public async Task<DeliveryIndexViewModel> GetAllAsync(
            DeliveryIndexViewModel model)
        {
            model.PageNumber = Math.Max(1, model.PageNumber);
            model.PageSize = Math.Clamp(model.PageSize, 1, 100);

            if (model.FromDate.HasValue &&
                model.ToDate.HasValue &&
                model.FromDate.Value.Date > model.ToDate.Value.Date)
            {
                throw new InvalidOperationException(
                    "The start date cannot be later than the end date.");
            }

            var query = _context.Deliveries
                .AsNoTracking()
                .Include(d => d.SalesOrder)
                    .ThenInclude(o => o.Customer)
                .Include(d => d.Warehouse)
                .Include(d => d.Driver)
                    .ThenInclude(d => d.User)
                .Include(d => d.Items)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(d =>
                    d.DeliveryNumber.Contains(search) ||
                    d.SalesOrder.OrderNumber.Contains(search) ||
                    d.SalesOrder.Customer.Name.Contains(search) ||
                    d.Driver.User.UserName!.Contains(search));
            }

            if (model.Status.HasValue)
            {
                query = query.Where(d =>
                    d.Status == model.Status.Value);
            }

            if (model.WarehouseId.HasValue)
            {
                query = query.Where(d =>
                    d.WarehouseId == model.WarehouseId.Value);
            }

            if (model.DriverId.HasValue)
            {
                query = query.Where(d =>
                    d.DriverId == model.DriverId.Value);
            }

            if (model.FromDate.HasValue)
            {
                var from = model.FromDate.Value.Date;

                query = query.Where(d => d.DeliveryDate >= from);
            }

            if (model.ToDate.HasValue)
            {
                var to = model.ToDate.Value.Date.AddDays(1);

                query = query.Where(d => d.DeliveryDate < to);
            }

            model.TotalCount = await query.CountAsync();

            var deliveries = await query
                .OrderByDescending(d => d.DeliveryDate)
                .ThenByDescending(d => d.Id)
                .Skip((model.PageNumber - 1) * model.PageSize)
                .Take(model.PageSize)
                .Select(d => new DeliveryListItemViewModel
                {
                    Id = d.Id,
                    DeliveryNumber = d.DeliveryNumber,
                    OrderNumber = d.SalesOrder.OrderNumber,
                    CustomerName = d.SalesOrder.Customer.Name,
                    WarehouseName = d.Warehouse.Name,
                    DriverName = d.Driver.User.UserName ?? "Unknown",
                    DeliveryDate = d.DeliveryDate,
                    Status = d.Status,
                    ItemsCount = d.Items.Count,
                    TotalQuantity = d.Items.Sum(i => i.Quantity)
                })
                .ToListAsync();

            model.Deliveries = deliveries;

            model.Warehouses = await _context.Warehouses
                .AsNoTracking()
                .Where(w => w.IsActive)
                .OrderBy(w => w.Name)
                .Select(w => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = w.Name
                })
                .ToListAsync();

            model.Drivers = await GetDriverOptionsAsync();

            model.Statuses = Enum.GetValues<DeliveryStatus>()
                .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = s.ToString(),
                    Text = s.ToString()
                })
                .ToList();

            return model;
        }


        public async Task<DeliveryDetailsViewModel?> GetByIdAsync(
            int id,
            string userId)
        {
            var user = await GetUserAsync(userId);

            var delivery = await _context.Deliveries
                .AsNoTracking()
                .Include(d => d.SalesOrder)
                    .ThenInclude(o => o.Customer)
                .Include(d => d.Warehouse)
                .Include(d => d.Driver)
                    .ThenInclude(d => d.User)
                .Include(d => d.DeliveredByUser)
                .Include(d => d.Items)
                    .ThenInclude(i => i.Product)
                .Include(d => d.Items)
                    .ThenInclude(i => i.SalesOrderItem)
                .Include(d => d.SalesOrder)
                    .ThenInclude(o => o.Items)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (delivery == null)
                return null;

            var isAdmin = await _userManager.IsInRoleAsync(
                user, "Admin");

            var isManager = await _userManager.IsInRoleAsync(
                user, "Manager");

            var isWarehouseEmployee =
                await _userManager.IsInRoleAsync(
                    user, "WarehouseEmployee");

            var isDriver = delivery.Driver.UserId == userId;

            if (!isAdmin && !isManager &&
                !isWarehouseEmployee && !isDriver)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view this delivery.");
            }

            var invoice = await _context.SalesInvoices
                .AsNoTracking()
                .FirstOrDefaultAsync(i =>
                    i.SalesOrderId == delivery.SalesOrderId);

            var orderItems = delivery.SalesOrder.Items;

            var allocatedQuantities = await _context.DeliveryItems
                .Where(i =>
                    i.SalesOrderItem.SalesOrderId ==
                    delivery.SalesOrderId &&
                    i.DeliveryId != delivery.Id &&
                    i.Delivery.Status != DeliveryStatus.Cancelled &&
                    i.Delivery.Status != DeliveryStatus.Failed)
                .GroupBy(i => i.SalesOrderItemId)
                .Select(g => new
                {
                    SalesOrderItemId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToDictionaryAsync(
                    x => x.SalesOrderItemId,
                    x => x.Quantity);

            var items = delivery.Items.Select(item =>
            {
                var previouslyAllocated =
                    allocatedQuantities.GetValueOrDefault(
                        item.SalesOrderItemId, 0m);



                return new DeliveryDetailsItemViewModel
                {
                    Id = item.Id,
                    SalesOrderItemId = item.SalesOrderItemId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,
                    Unit = item.Product.Unit,
                    OrderedQuantity = item.SalesOrderItem.Quantity,
                    PreviouslyAllocatedQuantity =
                        previouslyAllocated,
                    Quantity = item.Quantity,
                    UnitPrice = item.SalesOrderItem.UnitPrice
                };
            }).ToList();

            var canManage = isAdmin || isManager || isWarehouseEmployee;
            var canOperate = canManage || isDriver;
            var drivers = await GetDriverOptionsAsync();

            return new DeliveryDetailsViewModel
            {
                Id = delivery.Id,
                DeliveryNumber = delivery.DeliveryNumber,

                SalesOrderId = delivery.SalesOrderId,
                OrderNumber = delivery.SalesOrder.OrderNumber,

                CustomerName = delivery.SalesOrder.Customer.Name,
                CustomerPhone = delivery.SalesOrder.Customer.Phone ?? "",
                CustomerAddress = delivery.SalesOrder.Customer.Address ?? "",

                WarehouseId = delivery.WarehouseId,
                WarehouseName = delivery.Warehouse.Name,

                DriverId = delivery.DriverId,
                DriverName = delivery.Driver.User.UserName ?? "Unknown",

                DeliveryDate = delivery.DeliveryDate,
                Status = delivery.Status,
                Notes = delivery.Notes,

                DeliveredByUserName =
                    delivery.DeliveredByUser.UserName ?? "Unknown",

                CreatedAt = delivery.CreatedAt,

                Items = items,
                ItemsCount = items.Count,
                TotalQuantity = items.Sum(i => i.Quantity),

                CanEdit = canManage &&
                    delivery.Status == DeliveryStatus.Pending,

                CanAssign = canManage &&
                    (delivery.Status == DeliveryStatus.Pending ||
                     delivery.Status == DeliveryStatus.Assigned),

                CanPickup = canOperate &&
                    delivery.Status == DeliveryStatus.Assigned,

                CanStartTransit = canOperate &&
                    delivery.Status == DeliveryStatus.PickedUp,

                CanMarkDelivered = canOperate &&
                    delivery.Status == DeliveryStatus.InTransit,

                CanMarkFailed = canOperate &&
                    (delivery.Status == DeliveryStatus.Assigned ||
                     delivery.Status == DeliveryStatus.PickedUp ||
                     delivery.Status == DeliveryStatus.InTransit),

                CanCancel = canManage &&
                    (delivery.Status == DeliveryStatus.Pending ||
                     delivery.Status == DeliveryStatus.Assigned),

                CanCreateInvoice =
                    canManage &&
                    (delivery.Status == DeliveryStatus.PickedUp ||
                     delivery.Status == DeliveryStatus.InTransit ||
                     delivery.Status == DeliveryStatus.Delivered) &&
                    invoice == null,

                SalesInvoiceId = invoice?.Id,
                InvoiceNumber = invoice?.InvoiceNumber
            };
        }

        public async Task<int> CreateAsync(
            DeliveryCreateViewModel model,
            string userId)
        {
            var user = await GetUserAsync(userId);

            await EnsureManagementPermissionAsync(user);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                if (model.Items == null || !model.Items.Any())
                    throw new InvalidOperationException(
                        "At least one delivery item is required.");

                ValidateDeliveryDate(model.DeliveryDate);

                var order = await _context.SalesOrders
                    .Include(o => o.Items)
                        .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o =>
                        o.Id == model.SalesOrderId);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                if (order.Status != SalesOrderStatus.Approved &&
                    order.Status != SalesOrderStatus.Processing &&
                    order.Status != SalesOrderStatus.PartiallyDelivered)
                {
                    throw new InvalidOperationException(
                        "Only approved or partially delivered sales orders can be delivered.");
                }

                var warehouse = await _context.Warehouses
                    .FirstOrDefaultAsync(w =>
                        w.Id == model.WarehouseId);

                if (warehouse == null || !warehouse.IsActive)
                    throw new InvalidOperationException(
                        "Warehouse is invalid or inactive.");

                var driver = await _context.Drivers
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d =>
                        d.Id == model.DriverId);

                if (driver == null || !driver.User.IsActive)
                    throw new InvalidOperationException(
                        "Driver is invalid or inactive.");

                if (driver.LicenseExpiryDate.HasValue &&
                    driver.LicenseExpiryDate.Value.Date < DateTime.UtcNow.Date)
                {
                    throw new InvalidOperationException(
                        "The driver's license has expired.");
                }

                var preparedItems = await PrepareDeliveryItemsAsync(
                    model.Items.Select(i => new DeliveryItemEditViewModel
                    {
                        SalesOrderItemId = i.SalesOrderItemId,
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList(),
                    order,
                    warehouse.Id);

                var delivery = new Delivery
                {
                    DeliveryNumber = await GenerateDeliveryNumberAsync(),
                    SalesOrderId = order.Id,
                    WarehouseId = warehouse.Id,
                    DriverId = driver.Id,
                    DeliveryDate = model.DeliveryDate,
                    Status = DeliveryStatus.Assigned,
                    Notes = NormalizeNotes(model.Notes),
                    DeliveredByUserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    Items = preparedItems
                };

                await _context.Deliveries.AddAsync(delivery);

                await _context.SaveChangesAsync();

                await AddAuditLogAsync(
                    userId,
                    "Create",
                    delivery.Id,
                    null,
                    new
                    {
                        delivery.DeliveryNumber,
                        delivery.SalesOrderId,
                        delivery.WarehouseId,
                        delivery.DriverId,
                        delivery.Status
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return delivery.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(
            DeliveryEditViewModel model,
            string userId)
        {
            var user = await GetUserAsync(userId);

            await EnsureManagementPermissionAsync(user);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var delivery = await _context.Deliveries
                    .Include(d => d.Items)
                    .Include(d => d.SalesOrder)
                        .ThenInclude(o => o.Items)
                    .FirstOrDefaultAsync(d => d.Id == model.Id);

                if (delivery == null)
                    throw new InvalidOperationException(
                        "Delivery not found.");

                if (delivery.Status != DeliveryStatus.Pending)
                    throw new InvalidOperationException(
                        "Only pending deliveries can be modified.");

                ValidateDeliveryDate(model.DeliveryDate);

                var warehouse = await _context.Warehouses
                    .FirstOrDefaultAsync(w =>
                        w.Id == model.WarehouseId);

                if (warehouse == null || !warehouse.IsActive)
                    throw new InvalidOperationException(
                        "Warehouse is invalid or inactive.");

                var driver = await _context.Drivers
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d =>
                        d.Id == model.DriverId);

                if (driver == null || !driver.User.IsActive)
                    throw new InvalidOperationException(
                        "Driver is invalid or inactive.");

                if (driver.LicenseExpiryDate.HasValue &&
                    driver.LicenseExpiryDate.Value.Date < DateTime.UtcNow.Date)
                {
                    throw new InvalidOperationException(
                        "The driver's license has expired.");
                }

                var preparedItems = await PrepareDeliveryItemsAsync(
                    model.Items,
                    delivery.SalesOrder,
                    warehouse.Id,
                    delivery.Id);

                var oldValues = new
                {
                    delivery.WarehouseId,
                    delivery.DriverId,
                    delivery.DeliveryDate,
                    delivery.Notes,
                    Items = delivery.Items.Select(i => new
                    {
                        i.SalesOrderItemId,
                        i.Quantity
                    }).ToList()
                };

                _context.DeliveryItems.RemoveRange(delivery.Items);

                delivery.Items = preparedItems;
                delivery.WarehouseId = warehouse.Id;
                delivery.DriverId = driver.Id;              
                delivery.Status = DeliveryStatus.Assigned;
                delivery.DeliveryDate = model.DeliveryDate;
                delivery.Notes = NormalizeNotes(model.Notes);

                await AddAuditLogAsync(
                    userId,
                    "Update",
                    delivery.Id,
                    oldValues,
                    new
                    {
                        delivery.WarehouseId,
                        delivery.DriverId,
                        delivery.DeliveryDate,
                        delivery.Notes,
                        Items = preparedItems.Select(i => new
                        {
                            i.SalesOrderItemId,
                            i.Quantity
                        }).ToList()
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> AssignAsync(
            int id,
            int driverId,
            string userId)
        {
            var user = await GetUserAsync(userId);

            await EnsureManagementPermissionAsync(user);

            var delivery = await _context.Deliveries
                .FirstOrDefaultAsync(d => d.Id == id);

            if (delivery == null)
                throw new InvalidOperationException(
                    "Delivery not found.");

            if (delivery.Status != DeliveryStatus.Pending &&
                delivery.Status != DeliveryStatus.Assigned)
            {
                throw new InvalidOperationException(
                    "Driver cannot be assigned at this stage.");
            }

            var driver = await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == driverId);

            if (driver == null || !driver.User.IsActive)
                throw new InvalidOperationException(
                    "Driver is invalid or inactive.");

            if (driver.LicenseExpiryDate.HasValue &&
                driver.LicenseExpiryDate.Value.Date < DateTime.UtcNow.Date)
            {
                throw new InvalidOperationException(
                    "The driver's license has expired.");
            }

            var oldDriverId = delivery.DriverId;

            delivery.DriverId = driver.Id;
            delivery.Status = DeliveryStatus.Assigned;

            await AddAuditLogAsync(
                userId,
                "AssignDriver",
                delivery.Id,
                new { DriverId = oldDriverId },
                new
                {
                    DriverId = driver.Id,
                    Status = delivery.Status.ToString()
                });

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PickupAsync(
            int id,
            string userId)
        {
            var user = await GetUserAsync(userId);

            await EnsureDeliveryOperationPermissionAsync(
                user, id);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var delivery = await _context.Deliveries
                    .Include(d => d.Items)
                        .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (delivery == null)
                    throw new InvalidOperationException(
                        "Delivery not found.");

                if (delivery.Status != DeliveryStatus.Assigned)
                    throw new InvalidOperationException(
                        "Only assigned deliveries can be picked up.");

                if (!delivery.Items.Any())
                    throw new InvalidOperationException(
                        "Delivery has no items.");

                var order = await _context.SalesOrders
                    .FirstOrDefaultAsync(o =>
                        o.Id == delivery.SalesOrderId);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                foreach (var item in delivery.Items)
                {
                    var remainingQuantity = item.Quantity;

                    var reservations = await _context.SalesOrderReservations
                        .Where(r =>
                            r.SalesOrderItemId == item.SalesOrderItemId &&
                            r.InventoryStock.WarehouseId == delivery.WarehouseId)
                        .Include(r => r.InventoryStock)
                        .OrderBy(r => r.Id)
                        .ToListAsync();

                    foreach (var reservation in reservations)
                    {
                        if (remainingQuantity <= 0)
                            break;

                        var availableReserved =
                            reservation.QuantityReserved -
                            reservation.QuantityReleased -
                            reservation.QuantityDispatched;

                        if (availableReserved <= 0)
                            continue;

                        var dispatchQuantity = Math.Min(
                            availableReserved,
                            remainingQuantity);

                        var stock = reservation.InventoryStock;

                        if (stock.QuantityOnHand < dispatchQuantity ||
                            stock.QuantityReserved < dispatchQuantity)
                        {
                            throw new InvalidOperationException(
                                $"Insufficient reserved stock for {item.Product.Name}.");
                        }

                        stock.QuantityOnHand -= dispatchQuantity;
                        stock.QuantityReserved -= dispatchQuantity;

                        stock.LastUpdatedAt = DateTime.UtcNow;

                        reservation.QuantityDispatched +=
                            dispatchQuantity;

                        await _context.InventoryTransactions.AddAsync(
                            new InventoryTransaction
                            {
                                WarehouseId = delivery.WarehouseId,
                                ProductId = item.ProductId,
                                TransactionType =
                                    InventoryTransactionType.Sale,
                                Quantity = dispatchQuantity,
                                UnitCost = item.Product.CostPrice,
                                ReferenceType = nameof(Delivery),
                                ReferenceId = delivery.Id,
                                Notes =
                                    $"Stock dispatched for {delivery.DeliveryNumber}.",
                                CreatedByUserId = userId,
                                CreatedAt = DateTime.UtcNow
                            });

                        remainingQuantity -= dispatchQuantity;
                    }

                    if (remainingQuantity > 0)
                    {
                        throw new InvalidOperationException(
                            $"Reserved stock is insufficient for {item.Product.Name} in the selected warehouse.");
                    }
                }

                var oldStatus = delivery.Status;

                delivery.Status = DeliveryStatus.PickedUp;

                order.Status = SalesOrderStatus.Processing;

                await AddAuditLogAsync(
                    userId,
                    "Pickup",
                    delivery.Id,
                    oldStatus.ToString(),
                    delivery.Status.ToString());

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> StartTransitAsync(
            int id,
            string userId)
        {
            var user = await GetUserAsync(userId);

            await EnsureDeliveryOperationPermissionAsync(
                user, id);

            var delivery = await _context.Deliveries
                .FirstOrDefaultAsync(d => d.Id == id);

            if (delivery == null)
                throw new InvalidOperationException(
                    "Delivery not found.");

            if (delivery.Status != DeliveryStatus.PickedUp)
                throw new InvalidOperationException(
                    "Only picked-up deliveries can start transit.");

            delivery.Status = DeliveryStatus.InTransit;

            await AddAuditLogAsync(
                userId,
                "StartTransit",
                delivery.Id,
                DeliveryStatus.PickedUp.ToString(),
                DeliveryStatus.InTransit.ToString());

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MarkDeliveredAsync(
            int id,
            string userId)
        {
            var user = await GetUserAsync(userId);

            await EnsureDeliveryOperationPermissionAsync(
                user, id);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var delivery = await _context.Deliveries
                    .Include(d => d.Items)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (delivery == null)
                    throw new InvalidOperationException(
                        "Delivery not found.");

                if (delivery.Status != DeliveryStatus.InTransit)
                    throw new InvalidOperationException(
                        "Only deliveries in transit can be marked as delivered.");

                var order = await _context.SalesOrders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o =>
                        o.Id == delivery.SalesOrderId);

                if (order == null)
                    throw new InvalidOperationException(
                        "Sales order not found.");

                delivery.Status = DeliveryStatus.Delivered;

                var deliveredQuantities = await _context.DeliveryItems
                .Where(i =>
                    i.SalesOrderItem.SalesOrderId == order.Id &&
                    i.DeliveryId != delivery.Id &&
                    i.Delivery.Status == DeliveryStatus.Delivered)
                .GroupBy(i => i.SalesOrderItemId)
                .Select(g => new
                {
                    SalesOrderItemId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                }).ToDictionaryAsync(x => x.SalesOrderItemId, x => x.Quantity);


                // Include the current delivery explicitly.
                foreach (var item in delivery.Items)
                {
                    var previouslyDelivered =
                        deliveredQuantities.GetValueOrDefault(
                            item.SalesOrderItemId, 0m);

                    deliveredQuantities[item.SalesOrderItemId] =
                        previouslyDelivered + item.Quantity;
                }

                delivery.Status = DeliveryStatus.Delivered;

                var fullyDelivered = order.Items.All(item =>
                    deliveredQuantities.GetValueOrDefault(item.Id, 0m)
                    >= item.Quantity);

                var anyDelivered = deliveredQuantities.Any(
                    x => x.Value > 0);

                order.Status = fullyDelivered
                    ? SalesOrderStatus.Delivered
                    : anyDelivered
                        ? SalesOrderStatus.PartiallyDelivered
                        : SalesOrderStatus.Processing;

                await AddAuditLogAsync(
                    userId,
                    "MarkDelivered",
                    delivery.Id,
                    DeliveryStatus.InTransit.ToString(),
                    new
                    {
                        Status = DeliveryStatus.Delivered.ToString(),
                        SalesOrderStatus = order.Status.ToString()
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> MarkFailedAsync(
            int id,
            string userId,
            string reason)
        {
            var user = await GetUserAsync(userId);

            await EnsureDeliveryOperationPermissionAsync(
                user, id);

            if (string.IsNullOrWhiteSpace(reason) ||
                reason.Trim().Length > 500)
            {
                throw new InvalidOperationException(
                    "A failure reason is required and cannot exceed 500 characters.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var delivery = await _context.Deliveries
                    .Include(d => d.Items)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (delivery == null)
                    throw new InvalidOperationException(
                        "Delivery not found.");

                if (delivery.Status != DeliveryStatus.Assigned &&
                    delivery.Status != DeliveryStatus.PickedUp &&
                    delivery.Status != DeliveryStatus.InTransit)
                {
                    throw new InvalidOperationException(
                        "This delivery cannot be marked as failed.");
                }

                var oldStatus = delivery.Status;

                delivery.Status = DeliveryStatus.Failed;

                delivery.Notes = AppendReason(
                    delivery.Notes,
                    $"Delivery failed: {reason.Trim()}");

                await RecalculateSalesOrderStatusAsync(
                    delivery.SalesOrderId);

                await AddAuditLogAsync(
                    userId,
                    "MarkFailed",
                    delivery.Id,
                    oldStatus.ToString(),
                    new
                    {
                        Status = delivery.Status.ToString(),
                        Reason = reason.Trim()
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CancelAsync(
            int id,
            string userId,
            string reason)
        {
            var user = await GetUserAsync(userId);

            await EnsureManagementPermissionAsync(user);

            if (string.IsNullOrWhiteSpace(reason) ||
                reason.Trim().Length > 500)
            {
                throw new InvalidOperationException(
                    "A cancellation reason is required and cannot exceed 500 characters.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var delivery = await _context.Deliveries
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (delivery == null)
                    throw new InvalidOperationException(
                        "Delivery not found.");

                if (delivery.Status != DeliveryStatus.Pending &&
                    delivery.Status != DeliveryStatus.Assigned)
                {
                    throw new InvalidOperationException(
                        "Only pending or assigned deliveries can be cancelled.");
                }

                var oldStatus = delivery.Status;

                delivery.Status = DeliveryStatus.Cancelled;

                delivery.Notes = AppendReason(
                    delivery.Notes,
                    $"Cancellation reason: {reason.Trim()}");

                await AddAuditLogAsync(
                    userId,
                    "Cancel",
                    delivery.Id,
                    oldStatus.ToString(),
                    new
                    {
                        Status = delivery.Status.ToString(),
                        Reason = reason.Trim()
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<List<DeliveryItem>> PrepareDeliveryItemsAsync(
            List<DeliveryItemEditViewModel> items,
            SalesOrder order,
            int warehouseId,
            int? currentDeliveryId = null)
        {
            if (items == null || !items.Any())
                throw new InvalidOperationException(
                    "At least one delivery item is required.");

            if (items.Any(i =>
                i.SalesOrderItemId <= 0 ||
                i.ProductId <= 0 ||
                i.Quantity <= 0))
            {
                throw new InvalidOperationException(
                    "Invalid delivery item data.");
            }

            if (items.GroupBy(i => i.SalesOrderItemId)
                .Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException(
                    "Duplicate sales order items are not allowed.");
            }

            var orderItems = order.Items.ToDictionary(i => i.Id);

            var result = new List<DeliveryItem>();

            foreach (var item in items)
            {
                if (!orderItems.TryGetValue(
                    item.SalesOrderItemId, out var orderItem))
                {
                    throw new InvalidOperationException(
                        "The selected item does not belong to this sales order.");
                }

                if (orderItem.ProductId != item.ProductId)
                    throw new InvalidOperationException(
                        "Invalid product for the selected sales order item.");

                if (!orderItem.Product.IsActive)
                    throw new InvalidOperationException(
                        $"Product {orderItem.Product.Name} is inactive.");

                var previouslyAllocated = await _context.DeliveryItems
                    .Where(i =>
                        i.SalesOrderItemId == orderItem.Id &&
                        i.DeliveryId != currentDeliveryId &&
                        i.Delivery.Status != DeliveryStatus.Cancelled &&
                        i.Delivery.Status != DeliveryStatus.Failed)
                    .SumAsync(i => (decimal?)i.Quantity) ?? 0m;

                var remaining = orderItem.Quantity -
                                previouslyAllocated;

                if (item.Quantity > remaining)
                {
                    throw new InvalidOperationException(
                        $"Delivery quantity exceeds the remaining quantity for {orderItem.Product.Name}. Remaining: {remaining}.");
                }

                var availableReservation =
                    await _context.SalesOrderReservations
                        .Where(r =>
                            r.SalesOrderItemId == orderItem.Id &&
                            r.InventoryStock.WarehouseId == warehouseId)
                        .SumAsync(r =>
                            r.QuantityReserved -
                            r.QuantityReleased -
                            r.QuantityDispatched);

                if (availableReservation < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient reserved quantity in the selected warehouse for {orderItem.Product.Name}. Available: {availableReservation}.");
                }

                result.Add(new DeliveryItem
                {
                    SalesOrderItemId = orderItem.Id,
                    ProductId = orderItem.ProductId,
                    Quantity = item.Quantity
                });
            }

            return result;
        }


        private async Task RecalculateSalesOrderStatusAsync(
            int salesOrderId)
        {
            var order = await _context.SalesOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == salesOrderId);

            if (order == null)
                return;

            var delivered = await _context.DeliveryItems
                .Where(i =>
                    i.SalesOrderItem.SalesOrderId == order.Id &&
                    i.Delivery.Status == DeliveryStatus.Delivered)
                .GroupBy(i => i.SalesOrderItemId)
                .Select(g => new
                {
                    Id = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToDictionaryAsync(x => x.Id, x => x.Quantity);

            var fullyDelivered = order.Items.All(item =>
                delivered.GetValueOrDefault(item.Id, 0m) >= item.Quantity);

            var anyDelivered = delivered.Any(x => x.Value > 0);

            order.Status = fullyDelivered
                ? SalesOrderStatus.Delivered
                : anyDelivered
                    ? SalesOrderStatus.PartiallyDelivered
                    : SalesOrderStatus.Approved;
        }


        private async Task<string> GenerateDeliveryNumberAsync()
        {
            string number;

            do
            {
                number =
                    $"DN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"
                    .Substring(0, 21);

            } while (await _context.Deliveries
                .AnyAsync(d => d.DeliveryNumber == number));

            return number;
        }

        private async Task<ApplicationUser> GetUserAsync(
            string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException(
                    "Your session is invalid.");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException(
                    "Your account is unavailable.");

            return user;
        }

        private async Task EnsureManagementPermissionAsync(
            ApplicationUser user)
        {
            var authorized =
                await _userManager.IsInRoleAsync(user, "Admin") ||
                await _userManager.IsInRoleAsync(user, "Manager") ||
                await _userManager.IsInRoleAsync(user, "WarehouseEmployee");

            if (!authorized)
                throw new UnauthorizedAccessException(
                    "You are not authorized to manage deliveries.");
        }

        private async Task EnsureDeliveryOperationPermissionAsync(
            ApplicationUser user,
            int deliveryId)
        {
            var isAdmin = await _userManager.IsInRoleAsync(
                user, "Admin");

            var isManager = await _userManager.IsInRoleAsync(
                user, "Manager");

            var isWarehouseEmployee =
                await _userManager.IsInRoleAsync(
                    user, "WarehouseEmployee");

            var delivery = await _context.Deliveries
                .Include(d => d.Driver)
                .FirstOrDefaultAsync(d => d.Id == deliveryId);

            if (delivery == null)
                throw new InvalidOperationException(
                    "Delivery not found.");

            var isAssignedDriver =
                delivery.Driver.UserId == user.Id;

            if (!isAdmin && !isManager &&
                !isWarehouseEmployee && !isAssignedDriver)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to perform this delivery operation.");
            }
        }

        private async Task<List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>> GetDriverOptionsAsync()
        {
            var today = DateTime.UtcNow.Date;

            var driverUsers = await _userManager.GetUsersInRoleAsync("Driver");

            var eligibleDriverUserIds = driverUsers
                .Where(u => u.IsActive)
                .Select(u => u.Id)
                .ToList();

            return await _context.Drivers
                .AsNoTracking()
                .Where(d =>
                    d.User != null &&
                    eligibleDriverUserIds.Contains(d.UserId) &&
                    (!d.LicenseExpiryDate.HasValue ||
                     d.LicenseExpiryDate.Value.Date >= today))
                .OrderBy(d => d.User.FullName)
                .Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(d.User.FullName)
                        ? d.User.UserName!
                        : d.User.FullName
                })
                .ToListAsync();
        }

        private static void ValidateDeliveryDate(DateTime date)
        {
            if (date == default)
                throw new InvalidOperationException("Please provide a valid delivery date.");
        }

        private static string? NormalizeNotes(string? notes)
        {
            return string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        }

        private static string AppendReason(string? notes, string reason)
        {
            var result = string.IsNullOrWhiteSpace(notes) ? reason : $"{notes.Trim()}\n{reason}";
            return result.Length > 1000 ? result[..1000] : result;
        }

        private async Task AddAuditLogAsync(string userId, string action, int entityId, object? oldValues, object? newValues)
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = nameof(Delivery),
                EntityId = entityId,

                OldValues = oldValues == null ? null : JsonSerializer.Serialize(oldValues),
                NewValues = newValues == null ? null : JsonSerializer.Serialize(newValues),
                IpAddress = null,
                CreatedAt = DateTime.UtcNow
            };
            await _context.AuditLogs.AddAsync(log);
        }


    }
}
