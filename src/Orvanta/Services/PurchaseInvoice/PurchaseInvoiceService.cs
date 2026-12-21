
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Purchasing;
using System.Data;

namespace Orvanta.Services.Implementations
{
    public class PurchaseInvoiceService : IPurchaseInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public PurchaseInvoiceService(
            IUnitOfWork unitOfWork,
            AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        // =========================================
        // GET ALL PURCHASE INVOICES
        // =========================================

        public async Task<PurchaseInvoiceIndexViewModel> GetAllAsync(
            PurchaseInvoiceIndexViewModel model)
        {
            model.CurrentPage = Math.Max(1, model.CurrentPage);
            model.PageSize = Math.Clamp(model.PageSize, 1, 100);

            var result = await _unitOfWork.PurchaseInvoices.GetAllAsync(
                model.SearchTerm,
                model.SupplierId,
                model.Status,
                model.FromDate,
                model.ToDate,
                model.CurrentPage,
                model.PageSize);

            model.PurchaseInvoices = result.PurchaseInvoices
                .Select(invoice => new PurchaseInvoiceListViewModel
                {
                    Id = invoice.Id,
                    InvoiceNumber = invoice.InvoiceNumber,
                    SupplierInvoiceNumber = invoice.SupplierInvoiceNumber,
                    SupplierName = invoice.Supplier.Name,
                    InvoiceDate = invoice.InvoiceDate,
                    DueDate = invoice.DueDate,
                    TotalAmount = invoice.TotalAmount,
                    Status = invoice.Status,
                    CreatedAt = invoice.CreatedAt
                })
                .ToList();

            model.TotalCount = result.TotalCount;

            var suppliers = await _context.Suppliers
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            model.Suppliers = suppliers.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            });

            return model;
        }

        // =========================================
        // GET PURCHASE INVOICE DETAILS
        // =========================================

        public async Task<PurchaseInvoiceDetailsViewModel?> GetDetailsAsync(int id)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);

            if (invoice == null)
                return null;

            var totalPaid = await _context.SupplierPaymentAllocations
                .AsNoTracking()
                .Where(a => a.PurchaseInvoiceId == id)
                .SumAsync(a => (decimal?)a.AllocatedAmount) ?? 0m;

            return new PurchaseInvoiceDetailsViewModel
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                SupplierInvoiceNumber = invoice.SupplierInvoiceNumber,
                SupplierId = invoice.SupplierId,
                SupplierName = invoice.Supplier.Name,
                InvoiceDate = invoice.InvoiceDate,
                DueDate = invoice.DueDate,

                CreatedByName = invoice.CreatedByUser.UserName ?? "Unknown",
                ApprovedByName = invoice.ApprovedByUser != null
                    ? invoice.ApprovedByUser.UserName
                    : null,

                CreatedAt = invoice.CreatedAt,
                ApprovedAt = invoice.ApprovedAt,
                Status = invoice.Status,

                SubTotal = invoice.SubTotal,
                Discount = invoice.Discount,
                TaxAmount = invoice.TaxAmount,
                TotalAmount = invoice.TotalAmount,

                TotalPaid = totalPaid,
                OutstandingBalance = Math.Max(0, invoice.TotalAmount - totalPaid),

                Items = invoice.Items.Select(item =>
                    new PurchaseInvoiceItemDetailsViewModel
                    {
                        Id = item.Id,
                        GoodsReceiptItemId = item.GoodsReceiptItemId,
                        ReceiptNumber = item.GoodsReceiptItem.GoodsReceipt.ReceiptNumber,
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

        // =========================================
        // GET CREATE VIEW MODEL
        // =========================================

        public async Task<PurchaseInvoiceCreateViewModel> GetCreateViewModelAsync()
        {
            var viewModel = new PurchaseInvoiceCreateViewModel();

            var receipts = await _context.GoodsReceipts
                .AsNoTracking()
                .Include(r => r.PurchaseOrder)
                    .ThenInclude(po => po.Supplier)
                .Include(r => r.Items)
                .Where(r => r.Status == GoodsReceiptStatus.Approved)
                .OrderByDescending(r => r.ReceiptDate)
                .ToListAsync();

            var availableReceipts = new List<SelectListItem>();

            foreach (var receipt in receipts)
            {
                var hasAvailableQuantity = false;

                foreach (var item in receipt.Items)
                {
                    var invoicedQuantity =
                        await _unitOfWork.PurchaseInvoices.GetInvoicedQuantityAsync(item.Id);

                    if (item.ReceivedQuantity > invoicedQuantity)
                    {
                        hasAvailableQuantity = true;
                        break;
                    }
                }

                if (hasAvailableQuantity)
                {
                    availableReceipts.Add(new SelectListItem
                    {
                        Value = receipt.Id.ToString(),
                        Text = $"{receipt.ReceiptNumber} - {receipt.PurchaseOrder.Supplier.Name}"
                    });
                }
            }

            viewModel.GoodsReceipts = availableReceipts;

            return viewModel;
        }   

        // =========================================
        // CREATE PURCHASE INVOICE
        // =========================================

        public async Task<(bool Success, string Message)> CreateAsync(
            PurchaseInvoiceCreateViewModel model,
            string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return (false, "Invalid user.");

            if (model.Items == null || !model.Items.Any(i => i.IsSelected))
                return (false, "Please select at least one item.");

            if (model.Discount < 0)
                return (false, "Discount cannot be negative.");

            var selectedItems = model.Items
                .Where(i => i.IsSelected)
                .ToList();

            if (selectedItems.GroupBy(i => i.GoodsReceiptItemId).Any(g => g.Count() > 1))
                return (false, "Duplicate receipt items are not allowed.");

            if (selectedItems.Any(i =>
                    i.Quantity <= 0 ||
                    i.UnitPrice < 0 ||
                    i.Discount < 0 ||
                    i.TaxAmount < 0))
            {
                return (false, "Please enter valid item quantities and amounts.");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var receipt = await _context.GoodsReceipts
                    .Include(r => r.PurchaseOrder)
                    .Include(r => r.Items)
                        .ThenInclude(i => i.PurchaseOrderItem)
                    .FirstOrDefaultAsync(r =>
                        r.Id == model.GoodsReceiptId &&
                        r.Status == GoodsReceiptStatus.Approved);

                if (receipt == null)
                    return (false, "Approved goods receipt was not found.");

                var supplierId = receipt.PurchaseOrder.SupplierId;

                if (!string.IsNullOrWhiteSpace(model.SupplierInvoiceNumber))
                {
                    var duplicateSupplierInvoice =
                        await _unitOfWork.PurchaseInvoices
                            .ExistsBySupplierInvoiceNumberAsync(
                                supplierId,
                                model.SupplierInvoiceNumber.Trim());

                    if (duplicateSupplierInvoice)
                        return (false, "This supplier invoice number already exists.");
                }

                decimal subTotal = 0;
                decimal totalItemDiscount = 0;
                decimal totalTax = 0;

                var invoiceItems = new List<PurchaseInvoiceItem>();

                foreach (var selectedItem in selectedItems)
                {
                    var receiptItem = receipt.Items.FirstOrDefault(i =>
                        i.Id == selectedItem.GoodsReceiptItemId);

                    if (receiptItem == null)
                        return (false, "One or more selected items do not belong to this receipt.");

                    var previouslyInvoiced =
                        await _unitOfWork.PurchaseInvoices.GetInvoicedQuantityAsync(
                            receiptItem.Id);

                    var availableQuantity =
                        receiptItem.ReceivedQuantity - previouslyInvoiced;

                    if (selectedItem.Quantity > availableQuantity)
                    {
                        return (false,
                            $"The requested quantity for {receiptItem.Product.Name} exceeds the available uninvoiced quantity.");
                    }

                    var grossAmount = Math.Round(
                        selectedItem.Quantity * selectedItem.UnitPrice, 2);

                    if (selectedItem.Discount > grossAmount)
                    {
                        return (false,
                            $"Discount cannot exceed the item amount for {receiptItem.Product.Name}.");
                    }

                    var lineTotal = Math.Round(
                        grossAmount - selectedItem.Discount + selectedItem.TaxAmount, 2);

                    if (lineTotal < 0)
                        return (false, "An item total cannot be negative.");

                    subTotal += grossAmount;
                    totalItemDiscount += selectedItem.Discount;
                    totalTax += selectedItem.TaxAmount;

                    invoiceItems.Add(new PurchaseInvoiceItem
                    {
                        GoodsReceiptItemId = receiptItem.Id,
                        ProductId = receiptItem.ProductId,
                        Quantity = selectedItem.Quantity,
                        UnitPrice = selectedItem.UnitPrice,
                        Discount = selectedItem.Discount,
                        TaxAmount = selectedItem.TaxAmount,
                        LineTotal = lineTotal
                    });
                }

                subTotal = Math.Round(subTotal, 2);
                totalItemDiscount = Math.Round(totalItemDiscount, 2);
                totalTax = Math.Round(totalTax, 2);

                var totalAmount = Math.Round(
                    subTotal - totalItemDiscount - model.Discount + totalTax, 2);

                if (model.Discount > subTotal - totalItemDiscount)
                    return (false, "Invoice discount exceeds the remaining amount.");

                if (totalAmount < 0)
                    return (false, "Invoice total cannot be negative.");

                var invoice = new PurchaseInvoice
                {
                    SupplierId = supplierId,
                    InvoiceNumber = await GenerateInvoiceNumberAsync(),

                    SupplierInvoiceNumber =
                        string.IsNullOrWhiteSpace(model.SupplierInvoiceNumber)
                            ? null
                            : model.SupplierInvoiceNumber.Trim(),

                    InvoiceDate = model.InvoiceDate,
                    DueDate = model.DueDate,

                    SubTotal = subTotal,
                    Discount = Math.Round(model.Discount, 2),
                    TaxAmount = totalTax,
                    TotalAmount = totalAmount,

                    Status = InvoiceStatus.Draft,

                    CreatedByUserId = userId,
                    CreatedAt = DateTime.UtcNow,

                    Items = invoiceItems
                };

                await _unitOfWork.PurchaseInvoices.AddAsync(invoice);

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "Purchase invoice created successfully.");
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                return (false, "A database error occurred while creating the invoice.");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return (false, "An unexpected error occurred while creating the invoice.");
            }
        }

        // =========================================
        // SUBMIT INVOICE
        // =========================================

        public async Task<(bool Success, string Message)> SubmitAsync(int id, string userId)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);

            if (invoice == null)
                return (false, "Purchase invoice not found.");

            if (invoice.CreatedByUserId != userId)
                return (false, "Only the invoice creator can submit it.");

            if (invoice.Status != InvoiceStatus.Draft)
                return (false, "Only draft invoices can be submitted.");

            invoice.Status = InvoiceStatus.PendingApproval;
            await AddApprovalHistoryAsync(id, ApprovalAction.Submitted, userId);
            _unitOfWork.PurchaseInvoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Purchase invoice submitted successfully.");
        }

        // =========================================
        // APPROVE INVOICE
        // =========================================

        public async Task<(bool Success, string Message)> ApproveAsync(int id, string userId, bool isAdmin)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);

            if (invoice == null)
                return (false, "Purchase invoice not found.");

            if (invoice.Status != InvoiceStatus.PendingApproval)
                return (false, "Only pending invoices can be approved.");

            // Admin is exempt from Maker-Checker.
            // Other users cannot approve their own invoices.
            if (!isAdmin && invoice.CreatedByUserId == userId)
                return (false, "You cannot approve an invoice you created.");

            invoice.Status = InvoiceStatus.Approved;
            invoice.ApprovedByUserId = userId;
            invoice.ApprovedAt = DateTime.UtcNow;

            await AddApprovalHistoryAsync(id, ApprovalAction.Approved, userId);
            _unitOfWork.PurchaseInvoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Purchase invoice approved successfully.");
        }

        // =========================================
        // REJECT INVOICE
        // =========================================

        public async Task<(bool Success, string Message)> RejectAsync(PurchaseInvoiceRejectViewModel model,
            string userId, bool isAdmin)
        {
            if (string.IsNullOrWhiteSpace(model.RejectionReason) || model.RejectionReason.Trim().Length < 5)

            {
                return (false, "Please provide a valid rejection reason.");
            }

            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(model.PurchaseInvoiceId);

            if (invoice == null)
                return (false, "Purchase invoice not found.");

            if (invoice.Status != InvoiceStatus.PendingApproval)
                return (false, "Only pending invoices can be rejected.");

            // Admin is exempt from Maker-Checker.
            if (!isAdmin && invoice.CreatedByUserId == userId)
                return (false, "You cannot reject an invoice you created.");

            invoice.Status = InvoiceStatus.Rejected;

            await AddApprovalHistoryAsync(invoice.Id, ApprovalAction.Rejected, userId, model.RejectionReason.Trim());
            _unitOfWork.PurchaseInvoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Purchase invoice rejected successfully.");
        }

        // =========================================
        // POST INVOICE
        // =========================================

        public async Task<(bool Success, string Message)> PostAsync(int id, string userId, bool isAdmin)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);

            if (invoice == null)
                return (false, "Purchase invoice not found.");

            if (invoice.Status != InvoiceStatus.Approved)
                return (false, "Only approved invoices can be posted.");

            invoice.Status = InvoiceStatus.Posted;
            _unitOfWork.PurchaseInvoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Purchase invoice posted successfully.");
        }

        // =========================================
        // CANCEL INVOICE
        // =========================================

        public async Task<(bool Success, string Message)> CancelAsync(int id, string userId, bool isAdmin)
        {
            var invoice = await _unitOfWork.PurchaseInvoices.GetByIdAsync(id);

            if (invoice == null)
                return (false, "Purchase invoice not found.");

            if (invoice.Status == InvoiceStatus.Posted)
            {
                return (false, "Posted invoices cannot be cancelled. A reversal process is required.");
            }

            if (invoice.Status == InvoiceStatus.Cancelled)
                return (false, "This invoice is already cancelled.");

            var hasPayments = await _context.SupplierPaymentAllocations.AnyAsync(a => a.PurchaseInvoiceId == id);
            if (hasPayments)
                return (false, "Invoices with payment allocations cannot be cancelled.");

            invoice.Status = InvoiceStatus.Cancelled;
            _unitOfWork.PurchaseInvoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
            return (true, "Purchase invoice cancelled successfully.");
        }

        // =========================================
        // APPROVAL HISTORY
        // =========================================

        private async Task AddApprovalHistoryAsync(int invoiceId, ApprovalAction action,
            string userId, string? reason = null)
        {
            var history = new InvoiceApprovalHistory
            {
                DocumentType = DocumentType.PurchaseInvoice,
                DocumentId = invoiceId,
                Action = action,
                PerformedByUserId = userId,
                Reason = reason,
                PerformedAt = DateTime.UtcNow
            };

            await _context.InvoiceApprovalHistories.AddAsync(history);
        }

        // =========================================
        // GENERATE INVOICE NUMBER
        // =========================================

        private async Task<string> GenerateInvoiceNumberAsync()
        {
            string invoiceNumber;
            do
            {
                invoiceNumber = $"PI-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
            } while (await _unitOfWork.PurchaseInvoices.ExistsByInvoiceNumberAsync(invoiceNumber));
            return invoiceNumber;
        }

        // =========================================
        // GET GOODS RECEIPT ITEMS
        // =========================================

        public async Task<GoodsReceiptInvoiceItemsViewModel> GetGoodsReceiptItemsAsync(
            int goodsReceiptId)
        {
            var receipt = await _context.GoodsReceipts
                .AsNoTracking()
                .Include(gr => gr.PurchaseOrder)
                    .ThenInclude(po => po.Supplier)
                .Include(gr => gr.Items)
                    .ThenInclude(item => item.Product)
                .Include(gr => gr.Items)
                    .ThenInclude(item => item.PurchaseOrderItem)
                .FirstOrDefaultAsync(gr =>
                    gr.Id == goodsReceiptId &&
                    gr.Status == GoodsReceiptStatus.Approved);

            if (receipt == null)
                return new GoodsReceiptInvoiceItemsViewModel();

            var result = new GoodsReceiptInvoiceItemsViewModel
            {
                SupplierName = receipt.PurchaseOrder.Supplier.Name,
                ReceiptNumber = receipt.ReceiptNumber
            };

            foreach (var item in receipt.Items)
            {
                var previouslyInvoiced =
                    await _unitOfWork.PurchaseInvoices
                        .GetInvoicedQuantityAsync(item.Id);

                var availableQuantity =
                    item.ReceivedQuantity - previouslyInvoiced;

                if (availableQuantity <= 0)
                    continue;

                result.Items.Add(new PurchaseInvoiceItemCreateViewModel
                {
                    GoodsReceiptItemId = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    SKU = item.Product.SKU,

                    ReceivedQuantity = item.ReceivedQuantity,
                    PreviouslyInvoicedQuantity = previouslyInvoiced,
                    AvailableQuantity = availableQuantity,

                    IsSelected = false,
                    Quantity = 0,

                    UnitPrice = item.PurchaseOrderItem.UnitPrice,
                    Discount = 0,
                    TaxAmount = 0,
                    LineTotal = 0
                });
            }

            return result;
        }
    }
}
