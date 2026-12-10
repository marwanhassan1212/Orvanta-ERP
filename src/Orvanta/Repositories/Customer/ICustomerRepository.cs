using Orvanta.Models;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Customers;

namespace Orvanta.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<PagedResult<Customer>> GetFilteredAsync(CustomerFilterViewModel filter);
        Task<Customer?> GetByIdAsync(int id);
        Task<bool> ExistsByTaxNumberAsync(string taxNumber, int? excludedCustomerId = null);
        Task<CustomerDetailsViewModel?> GetDetailsAsync(int id);
        Task AddAsync(Customer customer);
        void Update(Customer customer);
    }
}
