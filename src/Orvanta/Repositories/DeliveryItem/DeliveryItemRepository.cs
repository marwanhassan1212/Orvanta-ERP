
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class DeliveryItemRepository : IDeliveryItemRepository
    {
        private readonly AppDbContext _context;

        public DeliveryItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<DeliveryItem> GetAll()
        {
            return _context.DeliveryItems.AsNoTracking().Include(di => di.Delivery)
                .Include(di => di.Product).Include(di => di.SalesOrderItem);
        }

        public async Task<DeliveryItem?> GetByIdAsync(int id)
        {
            return await _context.DeliveryItems.FirstOrDefaultAsync(di => di.Id == id);

        }

        public async Task<IEnumerable<DeliveryItem>> GetByDeliveryIdAsync(int deliveryId)
        {
            return await _context.DeliveryItems.AsNoTracking().Include(di => di.Product)
                .Include(di => di.SalesOrderItem).Where(di => di.DeliveryId == deliveryId).ToListAsync();

        }

        public async Task<decimal> GetDeliveredQuantityAsync(int salesOrderItemId)
        {
            return await _context.DeliveryItems.Where(di => di.SalesOrderItemId == salesOrderItemId &&
                    di.Delivery.Status != Models.Enums.DeliveryStatus.Cancelled).SumAsync(di => (decimal?)di.Quantity) ?? 0m;
        }

        public async Task<bool> ExistsAsync(int deliveryId, int salesOrderItemId)
        {
            return await _context.DeliveryItems.AnyAsync(di => di.DeliveryId == deliveryId && di.SalesOrderItemId == salesOrderItemId);

        }
    }
}
