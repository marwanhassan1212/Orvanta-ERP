
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class PurchaseOrderItemRepository : IPurchaseOrderItemRepository
    {
        private readonly AppDbContext _db;

        public PurchaseOrderItemRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Items By Purchase Order Id
        public async Task<List<PurchaseOrderItem>> GetByPurchaseOrderIdAsync(int purchaseOrderId)
        {
            return await _db.PurchaseOrderItems.AsNoTracking()
                .Include(poi => poi.Product).Where(poi => poi.PurchaseOrderId == purchaseOrderId)
                .OrderBy(poi => poi.Id).ToListAsync();
        }

        // Get Purchase Order Item By Id
        public async Task<PurchaseOrderItem?> GetByIdAsync(int id)
        {
            return await _db.PurchaseOrderItems.AsNoTracking()
                .Include(poi => poi.Product).FirstOrDefaultAsync(poi => poi.Id == id);
        }

        // Add Purchase Order Item
        public async Task AddAsync(PurchaseOrderItem purchaseOrderItem)
        {
            await _db.PurchaseOrderItems.AddAsync(purchaseOrderItem);
        }

        // Update Purchase Order Item
        public void Update(PurchaseOrderItem purchaseOrderItem)
        {
            _db.PurchaseOrderItems.Update(purchaseOrderItem);
        }

        // Check Purchase Order Item Existence
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _db.PurchaseOrderItems.AnyAsync(poi => poi.Id == id);
        }
    }
}