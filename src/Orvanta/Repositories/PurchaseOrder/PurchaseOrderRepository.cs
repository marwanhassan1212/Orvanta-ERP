
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly AppDbContext _db;

        public PurchaseOrderRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Purchase Orders With Filtering And Pagination
        public async Task<(IEnumerable<PurchaseOrder> PurchaseOrders, int TotalCount)> GetAllAsync(string? searchTerm,
            int? supplierId, PurchaseOrderStatus? status, DateTime? fromDate,
            DateTime? toDate, int pageNumber, int pageSize)
        {
            var query = _db.PurchaseOrders.AsNoTracking().Include(po => po.Supplier).AsQueryable();

            // Search By Order Number Or Supplier Name
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(po => po.OrderNumber.Contains(searchTerm) || po.Supplier.Name.Contains(searchTerm));
            }

            // Filter By Supplier
            if (supplierId.HasValue)
            {
                query = query.Where(po => po.SupplierId == supplierId.Value);
            }

            // Filter By Status
            if (status.HasValue)
            {
                query = query.Where(po => po.Status == status.Value);
            }

            // Filter By From Date
            if (fromDate.HasValue)
            {
                query = query.Where(po => po.OrderDate >= fromDate.Value);
            }

            // Filter By To Date
            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(po => po.OrderDate < endDate);
            }

            // Get Total Count After Filtering
            var totalCount = await query.CountAsync();

            // Apply Pagination
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var purchaseOrders = await query.OrderByDescending(po => po.OrderDate)
                .ThenByDescending(po => po.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ToListAsync();
            return (purchaseOrders, totalCount);
        }

        // Get Purchase Order By Id
        public async Task<PurchaseOrder?> GetByIdAsync(int id)
        {
            return await _db.PurchaseOrders.Include(po => po.Supplier).Include(po => po.Items)
                    .ThenInclude(item => item.Product).FirstOrDefaultAsync(po => po.Id == id);

        }

        // Get Purchase Order By Order Number
        public async Task<PurchaseOrder?> GetByOrderNumberAsync(string orderNumber)
        {
            return await _db.PurchaseOrders.AsNoTracking().Include(po => po.Supplier)
                .FirstOrDefaultAsync(po => po.OrderNumber == orderNumber);
        }

        // Check Order Number Existence
        public async Task<bool> ExistsByOrderNumberAsync(string orderNumber, int? excludePurchaseOrderId = null)
        {
            var query = _db.PurchaseOrders.AsQueryable();

            if (excludePurchaseOrderId.HasValue)
            {
                query = query.Where(po => po.Id != excludePurchaseOrderId.Value);
            }
            return await query.AnyAsync(po => po.OrderNumber == orderNumber);

        }

        // Add Purchase Order
        public async Task AddAsync(PurchaseOrder purchaseOrder)
        {
            await _db.PurchaseOrders.AddAsync(purchaseOrder);
        }

        // Update Purchase Order
        public void Update(PurchaseOrder purchaseOrder)
        {
            _db.PurchaseOrders.Update(purchaseOrder);
        }

        // Check Purchase Order Existence
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _db.PurchaseOrders.AnyAsync(po => po.Id == id);

        }
    }
}
