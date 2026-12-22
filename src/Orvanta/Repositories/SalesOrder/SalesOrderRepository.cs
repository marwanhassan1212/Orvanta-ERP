
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class SalesOrderRepository : ISalesOrderRepository
    {
        private readonly AppDbContext _db;

        public SalesOrderRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Sales Orders With Filtering And Pagination
        public async Task<(IEnumerable<SalesOrder> SalesOrders, int TotalCount)> GetAllAsync(string? searchTerm,
            int? customerId, SalesOrderStatus? status, DateTime? fromDate, DateTime? toDate,
            int pageNumber, int pageSize)
        {
            var query = _db.SalesOrders.AsNoTracking().Include(so => so.Customer).AsQueryable();

            // Search By Order Number Or Customer Name
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();
                query = query.Where(so => so.OrderNumber.Contains(searchTerm) || so.Customer.Name.Contains(searchTerm));
            }

            // Filter By Customer
            if (customerId.HasValue)
            {
                query = query.Where(so => so.CustomerId == customerId.Value);
            }

            // Filter By Status
            if (status.HasValue)
            {
                query = query.Where(so => so.Status == status.Value);
            }

            // Filter By From Date
            if (fromDate.HasValue)
            {
                query = query.Where(so => so.OrderDate >= fromDate.Value);
            }

            // Filter By To Date
            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(so => so.OrderDate < endDate);
            }

            // Get Total Count After Filtering
            var totalCount = await query.CountAsync();

            // Apply Pagination
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var salesOrders = await query.OrderByDescending(so => so.OrderDate).ThenByDescending(so => so.Id)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (salesOrders, totalCount);
        }

        // Get Sales Order By Id
        public async Task<SalesOrder?> GetByIdAsync(int id)
        {
            return await _db.SalesOrders.Include(so => so.Customer)
                .Include(so => so.CreatedByUser).Include(so => so.ApprovedByUser)
                .Include(so => so.Items)
                    .ThenInclude(item => item.Product)
                .FirstOrDefaultAsync(so => so.Id == id);


        }

        // Get Sales Order By Order Number
        public async Task<SalesOrder?> GetByOrderNumberAsync(string orderNumber)
        {
            return await _db.SalesOrders.AsNoTracking()
                .Include(so => so.Customer).FirstOrDefaultAsync(so => so.OrderNumber == orderNumber);
        }

        // Check Order Number Existence
        public async Task<bool> ExistsByOrderNumberAsync(string orderNumber, int? excludeSalesOrderId = null)
        {
            var query = _db.SalesOrders.AsQueryable();
            if (excludeSalesOrderId.HasValue)
            {
                query = query.Where(so => so.Id != excludeSalesOrderId.Value);

            }
            return await query.AnyAsync(so => so.OrderNumber == orderNumber);
        }

        // Add Sales Order
        public async Task AddAsync(SalesOrder salesOrder)
        {
            await _db.SalesOrders.AddAsync(salesOrder);
        }

        // Update Sales Order
        public void Update(SalesOrder salesOrder)
        {
            _db.SalesOrders.Update(salesOrder);
        }

        // Check Sales Order Existence
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _db.SalesOrders.AnyAsync(so => so.Id == id);

        }
    }
}
