
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class SalesOrderItemRepository : ISalesOrderItemRepository
    {
        private readonly AppDbContext _db;

        public SalesOrderItemRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Items By Sales Order Id
        public async Task<List<SalesOrderItem>> GetBySalesOrderIdAsync(int salesOrderId)

        {
            return await _db.SalesOrderItems.AsNoTracking()
                .Include(soi => soi.Product).Where(soi => soi.SalesOrderId == salesOrderId)
                .OrderBy(soi => soi.Id).ToListAsync();
        }

        // Get Sales Order Item By Id
        public async Task<SalesOrderItem?> GetByIdAsync(int id)
        {
            return await _db.SalesOrderItems.AsNoTracking()
                .Include(soi => soi.Product).FirstOrDefaultAsync(soi => soi.Id == id);
        }

        // Add Sales Order Item
        public async Task AddAsync(SalesOrderItem salesOrderItem)
        {
            await _db.SalesOrderItems.AddAsync(salesOrderItem);
        }

        // Update Sales Order Item
        public void Update(SalesOrderItem salesOrderItem)
        {
            _db.SalesOrderItems.Update(salesOrderItem);
        }

        // Check Sales Order Item Existence
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _db.SalesOrderItems.AnyAsync(soi => soi.Id == id);
        }
    }
}
