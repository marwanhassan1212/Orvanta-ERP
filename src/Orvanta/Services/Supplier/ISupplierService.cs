
using Orvanta.ViewModels.Suppliers;

namespace Orvanta.Services.Interfaces
{
    public interface ISupplierService
    {
        Task<SupplierIndexViewModel> GetAllAsync(SupplierFilterViewModel filter);
        Task<SupplierUpdateViewModel?> GetByIdAsync(int id);
        Task<SupplierDetailsViewModel?> GetDetailsAsync(int id);
        Task<string?> CreateAsync(SupplierCreateViewModel model);
        Task<string?> UpdateAsync(SupplierUpdateViewModel model);
        Task<bool> ChangeStatusAsync(int id, bool isActive);
    }
}
