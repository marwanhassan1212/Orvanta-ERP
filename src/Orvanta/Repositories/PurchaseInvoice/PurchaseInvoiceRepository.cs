
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class PurchaseInvoiceRepository : IPurchaseInvoiceRepository
    {
        private readonly AppDbContext _db;
        public PurchaseInvoiceRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Purchase Invoices With Filtering And Pagination
        public async Task<(IEnumerable<PurchaseInvoice> PurchaseInvoices, int TotalCount)> GetAllAsync(string? searchTerm,
            int? supplierId, InvoiceStatus? status, DateTime? fromDate, DateTime? toDate,
            int pageNumber,
            int pageSize)

        {
            var query = _db.PurchaseInvoices.AsNoTracking()
                .Include(pi => pi.Supplier)
                .AsQueryable();


            // Search By Invoice Number, Supplier Invoice Number Or Supplier Name
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();
                query = query.Where(pi => pi.InvoiceNumber.Contains(searchTerm) ||
                    (pi.SupplierInvoiceNumber != null &&
                     pi.SupplierInvoiceNumber.Contains(searchTerm)) ||
                    pi.Supplier.Name.Contains(searchTerm));
            }

            // Filter By Supplier
            if (supplierId.HasValue)
            {
                query = query.Where(pi => pi.SupplierId == supplierId.Value);
            }

            // Filter By Status
            if (status.HasValue)
            {
                query = query.Where(pi => pi.Status == status.Value);
            }

            // Filter By From Date
            if (fromDate.HasValue)
            {
                query = query.Where(pi => pi.InvoiceDate >= fromDate.Value);
            }

            // Filter By To Date
            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(pi => pi.InvoiceDate < endDate);
            }

            // Get Total Count After Filtering
            var totalCount = await query.CountAsync();

            // Apply Pagination
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var purchaseInvoices = await query.OrderByDescending(pi => pi.InvoiceDate)
                .ThenByDescending(pi => pi.Id).Skip((pageNumber - 1) * pageSize)
                .Take(pageSize).ToListAsync();
            return (purchaseInvoices, totalCount);
        }

        // Get Purchase Invoice By Id With Complete Details
        public async Task<PurchaseInvoice?> GetByIdAsync(int id)
        {
            return await _db.PurchaseInvoices.Include(pi => pi.Supplier)
                .Include(pi => pi.CreatedByUser)
                .Include(pi => pi.ApprovedByUser)
                .Include(pi => pi.Items)
                    .ThenInclude(item => item.Product)
                .Include(pi => pi.Items)
                    .ThenInclude(item => item.GoodsReceiptItem)
                        .ThenInclude(gri => gri.GoodsReceipt)
                .FirstOrDefaultAsync(pi => pi.Id == id);

        }

        // Get Purchase Invoice By Invoice Number
        public async Task<PurchaseInvoice?> GetByInvoiceNumberAsync(string invoiceNumber)
        {
            return await _db.PurchaseInvoices.AsNoTracking().Include(pi => pi.Supplier)
                .FirstOrDefaultAsync(pi => pi.InvoiceNumber == invoiceNumber);
        }

        // Check Invoice Number Existence
        public async Task<bool> ExistsByInvoiceNumberAsync(string invoiceNumber, int? excludePurchaseInvoiceId = null)
        {
            var query = _db.PurchaseInvoices.AsQueryable();

            if (excludePurchaseInvoiceId.HasValue)
            {
                query = query.Where(pi => pi.Id != excludePurchaseInvoiceId.Value);

            }
            return await query.AnyAsync(pi => pi.InvoiceNumber == invoiceNumber);
        }

        // Check Supplier Invoice Number Existence
        public async Task<bool> ExistsBySupplierInvoiceNumberAsync(int supplierId,
            string supplierInvoiceNumber, int? excludePurchaseInvoiceId = null)
        {
            var query = _db.PurchaseInvoices.AsQueryable();

            if (excludePurchaseInvoiceId.HasValue)
            {
                query = query.Where(pi => pi.Id != excludePurchaseInvoiceId.Value);
            }

            return await query.AnyAsync(pi => pi.SupplierId == supplierId &&
                pi.SupplierInvoiceNumber == supplierInvoiceNumber);
        }

        // Get Previously Invoiced Quantity For A Goods Receipt Item
        public async Task<decimal> GetInvoicedQuantityAsync(int goodsReceiptItemId,
            int? excludePurchaseInvoiceId = null)
        {
            var query = _db.PurchaseInvoiceItems.Where(item => item.GoodsReceiptItemId == goodsReceiptItemId &&
                    item.PurchaseInvoice.Status != InvoiceStatus.Cancelled &&
                    item.PurchaseInvoice.Status != InvoiceStatus.Rejected);

            if (excludePurchaseInvoiceId.HasValue)
            {
                query = query.Where(item => item.PurchaseInvoiceId != excludePurchaseInvoiceId.Value);
            }

            return await query.SumAsync(item => (decimal?)item.Quantity) ?? 0m;
        }

        // Add Purchase Invoice
        public async Task AddAsync(PurchaseInvoice purchaseInvoice)
        {
            await _db.PurchaseInvoices.AddAsync(purchaseInvoice);
        }

        // Update Purchase Invoice
        public void Update(PurchaseInvoice purchaseInvoice)
        {
            _db.PurchaseInvoices.Update(purchaseInvoice);
        }

        // Check Purchase Invoice Existence
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _db.PurchaseInvoices
                .AnyAsync(pi => pi.Id == id);
        }
    }
}
