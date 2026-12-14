
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IInventoryAdjustmentItemRepository
    {
        Task<IEnumerable<InventoryAdjustmentItem>> GetByAdjustmentIdAsync(int adjustmentId);
        Task<InventoryAdjustmentItem?> GetByIdAsync(int id);
        Task AddAsync(InventoryAdjustmentItem item);
        void Update(InventoryAdjustmentItem item);
        void Remove(InventoryAdjustmentItem item);
        Task<bool> ProductExistsInAdjustmentAsync(int adjustmentId, int productId);
    }
}
