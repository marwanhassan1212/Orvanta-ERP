
using Orvanta.Models;
using Orvanta.Models.Enums;

namespace Orvanta.Repositories.Interfaces
{
    public interface IInventoryAdjustmentRepository
    {
        Task<(IEnumerable<Models.InventoryAdjustment> Items, int TotalCount)> GetAllAsync(string? search,
            int? warehouseId, AdjustmentStatus? status, DateTime? fromDate,
            DateTime? toDate, int page, int pageSize);
        Task<Models.InventoryAdjustment?> GetByIdAsync(int id);
        Task<Models.InventoryAdjustment?> GetByAdjustmentNumberAsync(string adjustmentNumber);
        Task AddAsync(Models.InventoryAdjustment adjustment);
        Task<bool> AdjustmentNumberExistsAsync(string adjustmentNumber);
    }
}
