
using Microsoft.EntityFrameworkCore;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Categories;
using Orvanta.ViewModels.Common;

namespace Orvanta.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CategoryIndexViewModel> GetAllAsync(
            CategoryFilterViewModel filter)
        {
            var result = await _unitOfWork.Categories.GetFilteredAsync(filter);

            var model = new CategoryIndexViewModel
            {
                Filter = filter,

                Categories = new PagedResult<CategoryListItemViewModel>
                {
                    Items = result.Items.Select(c => new CategoryListItemViewModel
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Description = c.Description,
                        IsActive = c.IsActive,
                        CreatedAt = c.CreatedAt
                    }).ToList(),

                    PageNumber = result.PageNumber,
                    PageSize = result.PageSize,
                    TotalCount = result.TotalCount
                }
            };

            return model;
        }

        public async Task<CategoryUpdateViewModel?> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return null;

            return new CategoryUpdateViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }

        public async Task<string?> CreateAsync(CategoryCreateViewModel model)
        {
            if (await _unitOfWork.Categories.ExistsByNameAsync(model.Name))
                return "Category name already exists.";

            var category = new Category
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Categories.AddAsync(category);

            await _unitOfWork.SaveChangesAsync();

            return null;
        }

        public async Task<string?> UpdateAsync(CategoryUpdateViewModel model)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(model.Id);

            if (category == null)
                return "Category not found.";

            if (await _unitOfWork.Categories.ExistsByNameAsync(model.Name, model.Id))
                return "Category name already exists.";

            category.Name = model.Name.Trim();
            category.Description = model.Description?.Trim();
            category.IsActive = model.IsActive;

            _unitOfWork.Categories.Update(category);

            await _unitOfWork.SaveChangesAsync();

            return null;
        }

        public async Task<bool> ChangeStatusAsync(int id, bool isActive)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return false;

            category.IsActive = isActive;

            _unitOfWork.Categories.Update(category);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<CategoryDetailsViewModel?> GetDetailsAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return null;

            return new CategoryDetailsViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt,
                TotalProducts = category.Products.Count,
                ActiveProducts = category.Products.Count(p => p.IsActive),
                InactiveProducts = category.Products.Count(p => !p.IsActive)
            };
        }
    }
}
