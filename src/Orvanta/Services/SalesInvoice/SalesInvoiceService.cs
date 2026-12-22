
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Sales;
using Orvanta.ViewModels.SalesInvoice;
using System.Data;
using System.Text.Json;

namespace Orvanta.Services.Implementations
{
    public class SalesInvoiceService : ISalesInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SalesInvoiceService(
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

        public async Task<SalesInvoiceIndexViewModel> GetAllAsync(
            SalesInvoiceIndexViewModel model)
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

            var query = _context.SalesInvoices
                .AsNoTracking()
                .Include(i => i.Customer)
                .Include(i => i.SalesOrder)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(i =>
                    i.InvoiceNumber.Contains(search) ||
                    i.Customer.Name.Contains(search) ||
                    i.SalesOrder.OrderNumber.Contains(search));
            }

            if (model.CustomerId.HasValue)
            {
                query = query.Where(i =>
                    i.CustomerId == model.CustomerId.Value);
            }

            if (model.Status.HasValue)
            {
                query = query.Where(i =>
                    i.Status == model.Status.Value);
            }

            if (model.FromDate.HasValue)
            {
                var fromDate = model.FromDate.Value.Date;

                query = query.Where(i =>
                    i.InvoiceDate >= fromDate);
            }

            if (model.ToDate.HasValue)
            {
                var toDate = model.ToDate.Value.Date.AddDays(1);

                query = query.Where(i =>
                    i.InvoiceDate < toDate);
            }

            model.TotalCount = await query.CountAsync();

            var invoices = await query
                .OrderByDescending(i => i.InvoiceDate)
                .ThenByDescending(i => i.Id)
                .Skip((model.PageNumber - 1) * model.PageSize)
                .Take(model.PageSize)
                .Select(i => new
                {
                    i.Id,
                    i.InvoiceNumber,
                    i.SalesOrder.OrderNumber,
                    CustomerName = i.Customer.Name,
                    i.InvoiceDate,
                    i.DueDate,
                    i.TotalAmount,
                    i.Status,
                    PaidAmount = i.PaymentAllocations
                        .Sum(a => (decimal?)a.AllocatedAmount) ?? 0m
                })
                .ToListAsync();

            model.Invoices = invoices.Select(i =>
                new SalesInvoiceListItemViewModel
                {
                    Id = i.Id,
                    InvoiceNumber = i.InvoiceNumber,
                    OrderNumber = i.OrderNumber,
                    CustomerName = i.CustomerName,
                    InvoiceDate = i.InvoiceDate,
                    DueDate = i.DueDate,
                    TotalAmount = i.TotalAmount,
                    PaidAmount = i.PaidAmount,
                    RemainingAmount = i.TotalAmount - i.PaidAmount,
                    Status = i.Status
                }).ToList();

            return model;
        }

        // =====================================================
        // GET BY ID
        // =====================================================

        public async Task<SalesInvoiceDetailsViewModel?> GetByIdAsync(
            int id)
        {
            if (id <= 0)
                throw new InvalidOperationException(
                    "Invalid sales invoice.");

            var invoice = await _context.SalesInvoices
                .AsNoTracking()
                .Include(i => i.Customer)
                .Include(i => i.SalesOrder)
                .Include(i => i.CreatedByUser)
                .Include(i => i.ApprovedByUser)
                .Include(i => i.Items)
                    .ThenInclude(i => i.Product)
                .Include(i => i.PaymentAllocations)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return null;

            var paidAmount = invoice.PaymentAllocations
                .Sum(a => a.AllocatedAmount);

            return new SalesInvoiceDetailsViewModel
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,

                SalesOrderId = invoice.SalesOrderId,
                OrderNumber = invoice.SalesOrder.OrderNumber,

                CustomerName = invoice.Customer.Name,

                InvoiceDate = invoice.InvoiceDate,
                DueDate = invoice.DueDate,

                SubTotal = invoice.SubTotal,
                Discount = invoice.Discount,
                TaxAmount = invoice.TaxAmount,
                TotalAmount = invoice.TotalAmount,

                PaidAmount = paidAmount,
                RemainingAmount = invoice.TotalAmount - paidAmount,

                Status = invoice.Status,

                CreatedByName =
                    invoice.CreatedByUser.UserName ?? "Unknown",

                ApprovedByName =
                    invoice.ApprovedByUser?.UserName,

                CreatedAt = invoice.CreatedAt,
                ApprovedAt = invoice.ApprovedAt,

                Items = invoice.Items.Select(item =>
                    new SalesInvoiceDetailsItemViewModel
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        SKU = item.Product.SKU,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Discount = item.Discount,
                        TaxAmount = item.TaxAmount,
                        LineTotal = item.LineTotal
                    }).ToList()
            };
        }

        // =====================================================
        // CREATE
        // =====================================================

        public async Task<int> CreateAsync(
            SalesInvoiceCreateViewModel model,
            string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                await GetUserAsync(userId);

                if (model.SalesOrderId <= 0)
                    throw new InvalidOperationException(
                        "Please select a valid sales order.");

                ValidateInvoiceDates(
                    model.InvoiceDate,
                    model.DueDate);

                // One invoice per sales order.

                var order = await _context.SalesOrders
                    .Include(o => o.Items)
                        .ThenInclude(i => i.Product)
                    .Include(o => o.Customer)
                    .FirstOrDefaultAsync(
                        o => o.Id == model.SalesOrderId);

                if (order == null)
                    throw new InvalidOperationException(
                        "The selected sales order was not found.");

                var hasInvoiceableDelivery = await HasInvoiceableDeliveryAsync(order.Id);
                if (!hasInvoiceableDelivery)
                {
                    throw new InvalidOperationException(
                          "A sales order can only be invoiced after at least one delivery has been picked up.");
                }

                if (await _context.SalesInvoices.AnyAsync(
                    i => i.SalesOrderId == order.Id))
                {
                    throw new InvalidOperationException(
                        "This sales order already has an invoice.");
                }

                if (!order.Customer.IsActive)
                    throw new InvalidOperationException(
                        "The customer is inactive and cannot be invoiced.");

                if (!order.Items.Any())
                    throw new InvalidOperationException(
                        "The sales order contains no invoiceable items.");

                if (order.Items.Any(i =>
                    i.Quantity <= 0 ||
                    i.UnitPrice < 0 ||
                    i.Discount < 0 ||
                    !i.Product.IsActive))
                {
                    throw new InvalidOperationException(
                        "The sales order contains invalid or inactive products.");
                }

                // Recalculate all financial values from trusted
                // database records, never from submitted totals.

                var preparedItems = PrepareInvoiceItems(order);

                var invoice = new SalesInvoice
                {
                    CustomerId = order.CustomerId,
                    SalesOrderId = order.Id,

                    InvoiceNumber =
                        await GenerateInvoiceNumberAsync(),

                    InvoiceDate = model.InvoiceDate,
                    DueDate = model.DueDate,

                    SubTotal = order.SubTotal,
                    Discount = order.Discount,
                    TaxAmount = order.TaxAmount,
                    TotalAmount = order.TotalAmount,

                    Status = InvoiceStatus.Draft,

                    CreatedByUserId = userId,
                    CreatedAt = DateTime.UtcNow,

                    Items = preparedItems
                };

                await _context.SalesInvoices.AddAsync(invoice);

                await _unitOfWork.SaveChangesAsync();

                await AddAuditLogAsync(
                    userId,
                    "Create",
                    invoice.Id,
                    null,
                    new
                    {
                        invoice.InvoiceNumber,
                        invoice.SalesOrderId,
                        invoice.TotalAmount,
                        invoice.Status
                    });

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return invoice.Id;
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
            SalesInvoiceEditViewModel model,
            string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var invoice = await _context.SalesInvoices
                    .Include(i => i.Items)
                    .FirstOrDefaultAsync(i => i.Id == model.Id);

                if (invoice == null)
                    throw new InvalidOperationException(
                        "Sales invoice not found.");

                if (invoice.Status != InvoiceStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft invoices can be modified.");

                if (invoice.CreatedByUserId != userId)
                    throw new UnauthorizedAccessException(
                        "You are not allowed to modify this invoice.");

                ValidateInvoiceDates(
                    model.InvoiceDate,
                    model.DueDate);

                var oldValues = new
                {
                    invoice.InvoiceDate,
                    invoice.DueDate
                };

                // Financial values and invoice items are locked
                // to the approved and delivered sales order.

                invoice.InvoiceDate = model.InvoiceDate;
                invoice.DueDate = model.DueDate;

                await AddAuditLogAsync(
                    userId,
                    "Update",
                    invoice.Id,
                    oldValues,
                    new
                    {
                        invoice.InvoiceDate,
                        invoice.DueDate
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
        // SUBMIT FOR APPROVAL
        // =====================================================

        public async Task<bool> SubmitAsync(
            int id,
            string userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var invoice = await _context.SalesInvoices
                    .Include(i => i.Items)
                    .Include(i => i.SalesOrder)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (invoice == null)
                    throw new InvalidOperationException(
                        "Sales invoice not found.");

                if (invoice.CreatedByUserId != userId)
                    throw new UnauthorizedAccessException(
                        "You are not allowed to submit this invoice.");

                if (invoice.Status != InvoiceStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft invoices can be submitted for approval.");

                if (!invoice.Items.Any())
                    throw new InvalidOperationException(
                        "The invoice must contain at least one item.");

                var hasInvoiceableDelivery = await HasInvoiceableDeliveryAsync(invoice.SalesOrderId);
                if (!hasInvoiceableDelivery)
                {
                    throw new InvalidOperationException(
                        "The sales order no longer has an eligible delivery for invoicing.");
                }

                var oldStatus = invoice.Status;

                invoice.Status = InvoiceStatus.PendingApproval;

                await AddAuditLogAsync(
                    userId,
                    "Submit",
                    invoice.Id,
                    oldStatus.ToString(),
                    invoice.Status.ToString());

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
        // APPROVE
        // =====================================================

        public async Task<bool> ApproveAsync(
            int id,
            string userId)
        {
            var user = await GetUserAsync(userId);

            var isAdmin = await _userManager.IsInRoleAsync(
                user, "Admin");

            var isManager = await _userManager.IsInRoleAsync(
                user, "Manager");

            var isAccountant = await _userManager.IsInRoleAsync(
                user, "Accountant");

            if (!isAdmin && !isManager && !isAccountant)
                throw new UnauthorizedAccessException(
                    "You are not authorized to approve sales invoices.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var invoice = await _context.SalesInvoices
                    .Include(i => i.SalesOrder)
                    .Include(i => i.Items)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (invoice == null)
                    throw new InvalidOperationException(
                        "Sales invoice not found.");

                if (invoice.Status != InvoiceStatus.PendingApproval)
                    throw new InvalidOperationException(
                        "Only pending invoices can be approved.");

                // Admin is allowed to approve their own document.
                // Other approvers must be different from the creator.

                if (invoice.CreatedByUserId == userId && !isAdmin)
                    throw new InvalidOperationException(
                        "You cannot approve an invoice that you created.");

                var hasInvoiceableDelivery = await HasInvoiceableDeliveryAsync(invoice.SalesOrderId);
                if (!hasInvoiceableDelivery)
                {
                    throw new InvalidOperationException(
                        "The linked sales order has no eligible delivery for invoicing.");
                }

                if (!invoice.Items.Any() ||
                    invoice.TotalAmount <= 0)
                {
                    throw new InvalidOperationException(
                        "The invoice financial data is invalid.");
                }

                var oldStatus = invoice.Status;

                invoice.Status = InvoiceStatus.Approved;
                invoice.ApprovedByUserId = userId;
                invoice.ApprovedAt = DateTime.UtcNow;

                await AddAuditLogAsync(
                    userId,
                    "Approve",
                    invoice.Id,
                    oldStatus.ToString(),
                    invoice.Status.ToString());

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
            var user = await GetUserAsync(userId);

            var isAuthorized =
                await _userManager.IsInRoleAsync(user, "Admin") ||
                await _userManager.IsInRoleAsync(user, "Manager") ||
                await _userManager.IsInRoleAsync(user, "Accountant");

            if (!isAuthorized)
                throw new UnauthorizedAccessException(
                    "You are not authorized to reject sales invoices.");

            if (string.IsNullOrWhiteSpace(reason) ||
                reason.Trim().Length > 500)
            {
                throw new InvalidOperationException(
                    "A rejection reason is required and cannot exceed 500 characters.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var invoice = await _context.SalesInvoices
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (invoice == null)
                    throw new InvalidOperationException(
                        "Sales invoice not found.");

                if (invoice.Status != InvoiceStatus.PendingApproval)
                    throw new InvalidOperationException(
                        "Only pending invoices can be rejected.");

                if (invoice.CreatedByUserId == userId)
                    throw new InvalidOperationException(
                        "You cannot reject an invoice that you created.");

                var oldStatus = invoice.Status;

                invoice.Status = InvoiceStatus.Rejected;

                await AddAuditLogAsync(
                    userId,
                    "Reject",
                    invoice.Id,
                    oldStatus.ToString(),
                    new
                    {
                        Status = invoice.Status.ToString(),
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
        // POST
        // =====================================================

        public async Task<bool> PostAsync(
            int id,
            string userId)
        {
            var user = await GetUserAsync(userId);

            var isAdmin = await _userManager.IsInRoleAsync(
                user, "Admin");

            var isAccountant = await _userManager.IsInRoleAsync(
                user, "Accountant");

            if (!isAdmin && !isAccountant)
                throw new UnauthorizedAccessException(
                    "Only Admins and Accountants can post sales invoices.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var invoice = await _context.SalesInvoices
                    .Include(i => i.SalesOrder)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (invoice == null)
                    throw new InvalidOperationException(
                        "Sales invoice not found.");

                if (invoice.Status != InvoiceStatus.Approved)
                    throw new InvalidOperationException(
                        "Only approved invoices can be posted.");

                var hasInvoiceableDelivery = await HasInvoiceableDeliveryAsync(invoice.SalesOrderId);
                if (!hasInvoiceableDelivery)
                {
                    throw new InvalidOperationException(
                        "The sales order must have an eligible picked-up delivery before posting.");
                }

                var oldStatus = invoice.Status;

                invoice.Status = InvoiceStatus.Posted;

                await AddAuditLogAsync(
                    userId,
                    "Post",
                    invoice.Id,
                    oldStatus.ToString(),
                    invoice.Status.ToString());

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
        // CANCEL
        // =====================================================

        public async Task<bool> CancelAsync(
            int id,
            string userId,
            string reason)
        {
            var user = await GetUserAsync(userId);

            var isAdmin = await _userManager.IsInRoleAsync(
                user, "Admin");

            var isManager = await _userManager.IsInRoleAsync(
                user, "Manager");

            if (!isAdmin && !isManager)
                throw new UnauthorizedAccessException(
                    "You are not authorized to cancel sales invoices.");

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
                var invoice = await _context.SalesInvoices
                    .Include(i => i.PaymentAllocations)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (invoice == null)
                    throw new InvalidOperationException(
                        "Sales invoice not found.");

                if (invoice.Status == InvoiceStatus.Posted)
                    throw new InvalidOperationException(
                        "Posted invoices cannot be cancelled directly. A financial reversal is required.");

                if (invoice.Status == InvoiceStatus.Cancelled)
                    throw new InvalidOperationException(
                        "This invoice is already cancelled.");

                if (invoice.Status != InvoiceStatus.Draft &&
                    invoice.Status != InvoiceStatus.PendingApproval &&
                    invoice.Status != InvoiceStatus.Approved &&
                    invoice.Status != InvoiceStatus.Rejected)
                {
                    throw new InvalidOperationException(
                        "The invoice cannot be cancelled in its current status.");
                }

                if (invoice.PaymentAllocations.Any(a =>
                    a.AllocatedAmount > 0))
                {
                    throw new InvalidOperationException(
                        "Invoices with allocated payments cannot be cancelled until their allocations are reversed.");
                }

                var oldStatus = invoice.Status;

                invoice.Status = InvoiceStatus.Cancelled;

                await AddAuditLogAsync(
                    userId,
                    "Cancel",
                    invoice.Id,
                    oldStatus.ToString(),
                    new
                    {
                        Status = invoice.Status.ToString(),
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

        public async Task<bool> HasInvoiceableDeliveryAsync(int salesOrderId)
        {
            return await _context.Deliveries
                .AsNoTracking()
                .AnyAsync(d =>
                    d.SalesOrderId == salesOrderId &&
                    (
                        d.Status == DeliveryStatus.PickedUp ||
                        d.Status == DeliveryStatus.InTransit ||
                        d.Status == DeliveryStatus.Delivered
                    ));
        }

        private static List<SalesInvoiceItem> PrepareInvoiceItems(
            SalesOrder order)
        {
            var orderItems = order.Items.ToList();

            var grossSubTotal = orderItems.Sum(i =>
                i.Quantity * i.UnitPrice);

            var itemDiscount = orderItems.Sum(i => i.Discount);

            var additionalDiscount = order.Discount - itemDiscount;

            if (additionalDiscount < 0 ||
                order.Discount < 0 ||
                order.TaxAmount < 0 ||
                order.TotalAmount < 0)
            {
                throw new InvalidOperationException(
                    "The sales order contains invalid financial totals.");
            }

            var distributableAmount = orderItems.Sum(i =>
                (i.Quantity * i.UnitPrice) - i.Discount);

            if (additionalDiscount > distributableAmount ||
                order.TotalAmount !=
                grossSubTotal - order.Discount + order.TaxAmount)
            {
                throw new InvalidOperationException(
                    "The sales order financial totals are inconsistent.");
            }

            if (Math.Round(grossSubTotal, 2) !=
                Math.Round(order.SubTotal, 2))
            {
                throw new InvalidOperationException(
                    "The sales order subtotal does not match its items.");
            }

            var result = new List<SalesInvoiceItem>();

            decimal remainingDiscount = additionalDiscount;
            decimal remainingTax = order.TaxAmount;
            decimal remainingTotal = order.TotalAmount;

            for (int index = 0; index < orderItems.Count; index++)
            {
                var source = orderItems[index];

                var gross = source.Quantity * source.UnitPrice;
                var netBeforeOrderDiscount = gross - source.Discount;

                decimal allocatedExtraDiscount;
                decimal allocatedTax;
                decimal lineTotal;

                var isLast = index == orderItems.Count - 1;

                if (isLast)
                {
                    allocatedExtraDiscount = remainingDiscount;
                    allocatedTax = remainingTax;

                    lineTotal = remainingTotal;
                }
                else
                {
                    allocatedExtraDiscount =
                        distributableAmount > 0
                            ? Math.Round(
                                additionalDiscount *
                                netBeforeOrderDiscount /
                                distributableAmount, 2,
                                MidpointRounding.AwayFromZero)
                            : 0;

                    allocatedExtraDiscount = Math.Clamp(
                        allocatedExtraDiscount,
                        0,
                        Math.Min(
                            remainingDiscount,
                            netBeforeOrderDiscount));

                    var lineDiscount =
                        source.Discount + allocatedExtraDiscount;

                    var lineNet = gross - lineDiscount;

                    allocatedTax = distributableAmount > 0
                        ? Math.Round(
                            order.TaxAmount *
                            lineNet /
                            (distributableAmount - additionalDiscount),
                            2,
                            MidpointRounding.AwayFromZero)
                        : 0;

                    allocatedTax = Math.Clamp(
                        allocatedTax, 0, remainingTax);

                    lineTotal = lineNet + allocatedTax;

                    remainingTotal -= lineTotal;
                    remainingDiscount -= allocatedExtraDiscount;
                    remainingTax -= allocatedTax;
                }

                result.Add(new SalesInvoiceItem
                {
                    SalesOrderItemId = source.Id,
                    ProductId = source.ProductId,
                    Quantity = source.Quantity,
                    UnitPrice = source.UnitPrice,
                    Discount = source.Discount +
                               allocatedExtraDiscount,
                    TaxAmount = allocatedTax,
                    LineTotal = lineTotal
                });
            }

            if (result.Sum(i => i.LineTotal) != order.TotalAmount ||
                result.Sum(i => i.Discount) != order.Discount)
            {
                throw new InvalidOperationException(
                    "Invoice item totals could not be reconciled with the sales order.");
            }

            return result;
        }

        private async Task<string> GenerateInvoiceNumberAsync()
        {
            string invoiceNumber;

            do
            {
                invoiceNumber =
                    $"SI-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"
                    .Substring(0, 21);

            } while (await _context.SalesInvoices
                .AnyAsync(i => i.InvoiceNumber == invoiceNumber));

            return invoiceNumber;
        }

        private async Task<ApplicationUser> GetUserAsync(
            string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException(
                    "Your session is invalid. Please sign in again.");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || !user.IsActive)
                throw new UnauthorizedAccessException(
                    "Your account is unavailable. Please contact the administrator.");

            return user;
        }

        private static void ValidateInvoiceDates(
            DateTime invoiceDate,
            DateTime? dueDate)
        {
            if (invoiceDate == default)
                throw new InvalidOperationException(
                    "Please provide a valid invoice date.");

            if (dueDate.HasValue &&
                dueDate.Value.Date < invoiceDate.Date)
            {
                throw new InvalidOperationException(
                    "The due date cannot be earlier than the invoice date.");
            }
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
                EntityType = nameof(SalesInvoice),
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
