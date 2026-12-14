
using Orvanta.Models;
using Orvanta.ViewModels.Common;

namespace Orvanta.Repositories.Interfaces
{
    public interface IInventoryStockRepository
    {
        Task<PagedResult<InventoryStock>> GetFilteredAsync(string? SearchTerm , int? warehouseId, int? productId,
            int pageNumber, int pageSize);
        Task<InventoryStock?> GetByIdAsync(int id);
        Task<InventoryStock?> GetByProductAndWarehouseAsync(int productId, int warehouseId);
        Task AddAsync(InventoryStock inventoryStock);

        void Update(InventoryStock inventoryStock);
    }
}
