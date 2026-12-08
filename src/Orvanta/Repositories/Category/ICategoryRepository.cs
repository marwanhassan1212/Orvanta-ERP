using Orvanta.Models;
using Orvanta.ViewModels.Categories;
using Orvanta.ViewModels.Common;

namespace Orvanta.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<PagedResult<Models.Category>> GetFilteredAsync(CategoryFilterViewModel filter);
        Task<Models.Category?> GetByIdAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int? excludedCategoryId = null);
        Task<IEnumerable<Category>> GetAllForDropdownAsync();
        Task<bool> HasProductsAsync(int categoryId);
        Task AddAsync(Models.Category category);
        void Update(Models.Category category);
    }
}