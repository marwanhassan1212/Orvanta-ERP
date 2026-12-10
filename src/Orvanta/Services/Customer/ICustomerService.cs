
using Orvanta.ViewModels.Customers;

namespace Orvanta.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerIndexViewModel> GetAllAsync(CustomerFilterViewModel filter);
        Task<CustomerUpdateViewModel?> GetByIdAsync(int id);
        Task<CustomerDetailsViewModel?> GetDetailsAsync(int id);
        Task<string?> CreateAsync(CustomerCreateViewModel model);
        Task<string?> UpdateAsync(CustomerUpdateViewModel model);
        Task<bool> ChangeStatusAsync(int id, bool isActive);
    }
}
