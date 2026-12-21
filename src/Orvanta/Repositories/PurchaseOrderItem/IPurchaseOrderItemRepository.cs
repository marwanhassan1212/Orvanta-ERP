
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IPurchaseOrderItemRepository
    {
        Task<List<PurchaseOrderItem>> GetByPurchaseOrderIdAsync(int purchaseOrderId);
        Task<PurchaseOrderItem?> GetByIdAsync(int id);
        Task AddAsync(PurchaseOrderItem purchaseOrderItem);
        void Update(PurchaseOrderItem purchaseOrderItem);
        Task<bool> ExistsByIdAsync(int id);
    }
}