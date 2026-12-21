
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<(IEnumerable<Product> Products, int TotalCount)> GetAllAsync(string? searchTerm,
         int? categoryId, bool? isActive, decimal? minCostPrice, decimal? maxCostPrice,
         decimal? minSellingPrice, decimal? maxSellingPrice, int pageNumber, int pageSize);

        Task<Models.Product?> GetByIdAsync(int id);
        Task<Models.Product?> GetBySKUAsync(string sku);
        Task<bool> ExistsBySKUAsync(string sku, int? excludeProductId = null);
        Task<List<Product>> GetAllForDropdownAsync();
        Task<List<Product>> SearchForPurchaseAsync(string term);
        Task AddAsync(Models.Product product);
        void Update(Models.Product product);
        Task<bool> ExistsByIdAsync(int id);
    }
}
