
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class InventoryAdjustmentItemRepository : IInventoryAdjustmentItemRepository

    {
        private readonly AppDbContext _db;

        public InventoryAdjustmentItemRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Items By Adjustment
       public async Task<IEnumerable<InventoryAdjustmentItem>> GetByAdjustmentIdAsync(int adjustmentId)
           
        {
            return await _db.InventoryAdjustmentItems.AsNoTracking()
                .Include(x => x.Product).Where(x => x.InventoryAdjustmentId == adjustmentId)
                .OrderBy(x => x.Id).ToListAsync();
        }

        // Get Item By Id
        public async Task<InventoryAdjustmentItem?> GetByIdAsync(int id)
        {
            return await _db.InventoryAdjustmentItems.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
        }

        // Add Item
        public async Task AddAsync(InventoryAdjustmentItem item)
        {
            await _db.InventoryAdjustmentItems.AddAsync(item);
        }

        // Update Item
        public void Update(InventoryAdjustmentItem item)
        {
            _db.InventoryAdjustmentItems.Update(item);
        }

        // Remove Item
        public void Remove(InventoryAdjustmentItem item)
        {
            _db.InventoryAdjustmentItems.Remove(item);
        }

        // Check Product Exists In Adjustment
        public async Task<bool> ProductExistsInAdjustmentAsync(int adjustmentId, int productId)
        {
            return await _db.InventoryAdjustmentItems.AnyAsync(x => x.InventoryAdjustmentId == adjustmentId && x.ProductId == productId);
        }
    }
}
