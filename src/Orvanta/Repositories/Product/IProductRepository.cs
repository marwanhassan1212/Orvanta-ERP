
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<(IEnumerable<Models.Product> Products, int TotalCount)> GetAllAsync(string? searchTerm, int? categoryId,
            bool? isActive, int pageNumber, int pageSize);

        Task<Models.Product?> GetByIdAsync(int id);
        Task<Models.Product?> GetBySKUAsync(string sku);
        Task<bool> ExistsBySKUAsync(string sku, int? excludeProductId = null);
        Task<List<Product>> GetAllForDropdownAsync();
        Task AddAsync(Models.Product product);
        void Update(Models.Product product);
        Task<bool> ExistsByIdAsync(int id);
    }
}
