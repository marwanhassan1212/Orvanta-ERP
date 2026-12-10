
using Orvanta.ViewModels.Warehouses;

namespace Orvanta.Services.Interfaces
{
    public interface IWarehouseService
    {
        Task<WarehouseIndexViewModel> GetAllAsync(WarehouseFilterViewModel filter);
        Task<WarehouseUpdateViewModel?> GetByIdAsync(int id);
        Task<WarehouseDetailsViewModel?> GetDetailsAsync(int id);
        Task<string?> CreateAsync(WarehouseCreateViewModel model);
        Task<string?> UpdateAsync(WarehouseUpdateViewModel model);
        Task<bool> ChangeStatusAsync(int id, bool isActive);
    }
}
