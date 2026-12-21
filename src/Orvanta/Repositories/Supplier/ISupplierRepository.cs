using Orvanta.Models;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Suppliers;

namespace Orvanta.Repositories.Interfaces
{
    public interface ISupplierRepository
    {
        Task<PagedResult<Supplier>> GetFilteredAsync(SupplierFilterViewModel filter);
        Task<Supplier?> GetByIdAsync(int id);
        Task<bool> ExistsByTaxNumberAsync(string taxNumber, int? excludedSupplierId = null);
        Task<List<Supplier>> SearchForPurchaseAsync(string term);
        Task<IEnumerable<Supplier>> GetAllForDropdownAsync();
        Task<SupplierDetailsViewModel?> GetDetailsAsync(int id);
        Task AddAsync(Supplier supplier);
        void Update(Supplier supplier);
    }
}
