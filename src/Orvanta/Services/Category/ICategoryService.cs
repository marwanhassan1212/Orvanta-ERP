using Microsoft.EntityFrameworkCore;
using Orvanta.ViewModels.Categories;
using Orvanta.ViewModels.Common;

namespace Orvanta.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryIndexViewModel> GetAllAsync(CategoryFilterViewModel filter);
        Task<CategoryUpdateViewModel?> GetByIdAsync(int id);
        Task<CategoryDetailsViewModel?> GetDetailsAsync(int id);
        Task<string?> CreateAsync(CategoryCreateViewModel model);
        Task<string?> UpdateAsync(CategoryUpdateViewModel model);
        Task<bool> ChangeStatusAsync(int id, bool isActive);
       
    }
}
