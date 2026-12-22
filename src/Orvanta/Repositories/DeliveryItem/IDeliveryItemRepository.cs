
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IDeliveryItemRepository
    {
        IQueryable<DeliveryItem> GetAll();
        Task<DeliveryItem?> GetByIdAsync(int id);
        Task<IEnumerable<DeliveryItem>> GetByDeliveryIdAsync(int deliveryId);
        Task<decimal> GetDeliveredQuantityAsync(int salesOrderItemId);
        Task<bool> ExistsAsync(int deliveryId, int salesOrderItemId);
    }
}
