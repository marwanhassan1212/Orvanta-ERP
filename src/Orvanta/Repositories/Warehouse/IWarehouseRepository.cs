using Orvanta.Models;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Warehouses;


namespace Orvanta.Repositories.Interfaces
{
    public interface IWarehouseRepository
    {
        Task<PagedResult<Models.Warehouse>> GetFilteredAsync(WarehouseFilterViewModel filter);
        Task<Models.Warehouse?> GetByIdAsync(int id);
        Task<bool> ExistsByCodeAsync(string code, int? excludedWarehouseId = null);
        Task<WarehouseDetailsViewModel?> GetDetailsAsync(int id);
        Task<List<Warehouse>> GetAllForDropdownAsync();
        Task AddAsync(Models.Warehouse warehouse);
        void Update(Models.Warehouse warehouse);
    }
}
