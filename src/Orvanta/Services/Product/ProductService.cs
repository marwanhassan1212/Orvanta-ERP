
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.Models.ViewModels.Products;

namespace Orvanta.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get All Products
        public async Task<ProductListViewModel> GetAllAsync(ProductFilterViewModel filter)

        {
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            var result = await _unitOfWork.Products.GetAllAsync(
                filter.SearchTerm,
                filter.CategoryId,
                filter.IsActive,
                filter.MinCostPrice,
                filter.MaxCostPrice,
                filter.MinSellingPrice,
                filter.MaxSellingPrice,
                filter.PageNumber,
                filter.PageSize);

            var categories = await _unitOfWork.Categories.GetAllForDropdownAsync();


            var model = new ProductListViewModel
            {
                Filter = filter,
                Products = result.Products.Select(p => new ProductItemViewModel
                {
                        Id = p.Id,
                        Name = p.Name,
                        SKU = p.SKU,
                        CategoryName = p.Category.Name,
                        Unit = p.Unit,
                        CostPrice = p.CostPrice,
                        SellingPrice = p.SellingPrice,
                        MinimumStockLevel = p.MinimumStockLevel,
                        IsActive = p.IsActive
                    }).ToList(),

                Categories = categories.Select(c => new SelectListItem
                {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList(),
                TotalCount = result.TotalCount,
                TotalPages = (int)Math.Ceiling(result.TotalCount / (double)filter.PageSize),
                CurrentPage = filter.PageNumber
            };

            return model;
        }

        // Get Product Details
        public async Task<ProductDetailsViewModel?> GetDetailsAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                CategoryName = product.Category.Name,
                Unit = product.Unit,
                Description = product.Description,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                MinimumStockLevel = product.MinimumStockLevel,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };
        }

        // Get Create ViewModel
        public async Task<CreateProductViewModel> GetCreateViewModelAsync()
        {
            var categories =
                await _unitOfWork.Categories.GetAllForDropdownAsync();

            return new CreateProductViewModel
            {
                Categories = categories.Select(c =>
                    new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList()
            };
        }

        // Get Product For Update
        public async Task<UpdateProductViewModel?> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return null;

            var categories = await _unitOfWork.Categories.GetAllForDropdownAsync();
            return new UpdateProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                SKU = product.SKU,
                CategoryId = product.CategoryId,
                Unit = product.Unit,
                Description = product.Description,
                CostPrice = product.CostPrice,
                SellingPrice = product.SellingPrice,
                MinimumStockLevel = product.MinimumStockLevel,
                IsActive = product.IsActive,

                Categories = categories.Select(c =>
                    new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name,
                        Selected = c.Id == product.CategoryId
                    }).ToList()
            };
        }

        // Create Product
        public async Task<string?> CreateAsync(CreateProductViewModel model)
        {
            var sku = model.SKU.Trim();

            if (await _unitOfWork.Products.ExistsBySKUAsync(sku))
                return "Product SKU already exists.";

            var category =
                await _unitOfWork.Categories.GetByIdAsync(model.CategoryId);

            if (category == null || !category.IsActive)
                return "Invalid or inactive category.";

            var product = new Product
            {
                Name = model.Name.Trim(),
                SKU = sku,
                CategoryId = model.CategoryId,
                Unit = model.Unit.Trim(),
                Description = model.Description?.Trim(),
                CostPrice = model.CostPrice,
                SellingPrice = model.SellingPrice,
                MinimumStockLevel = model.MinimumStockLevel,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Products.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();

            return null;
        }

        // Update Product
        public async Task<string?> UpdateAsync(UpdateProductViewModel model)
        {
            var product =
                await _unitOfWork.Products.GetByIdAsync(model.Id);

            if (product == null)
                return "Product not found.";

            var sku = model.SKU.Trim();

            if (await _unitOfWork.Products.ExistsBySKUAsync(sku, model.Id))
                return "Product SKU already exists.";

            var category =
                await _unitOfWork.Categories.GetByIdAsync(model.CategoryId);

            if (category == null || !category.IsActive)
                return "Invalid or inactive category.";

            product.Name = model.Name.Trim();
            product.SKU = sku;
            product.CategoryId = model.CategoryId;
            product.Unit = model.Unit.Trim();
            product.Description = model.Description?.Trim();
            product.CostPrice = model.CostPrice;
            product.SellingPrice = model.SellingPrice;
            product.MinimumStockLevel = model.MinimumStockLevel;
            product.IsActive = model.IsActive;

            _unitOfWork.Products.Update(product);

            await _unitOfWork.SaveChangesAsync();

            return null;
        }

        // Change Product Status
        public async Task<bool> ChangeStatusAsync(int id, bool isActive)
        {
            var product =
                await _unitOfWork.Products.GetByIdAsync(id);

            if (product == null)
                return false;
                
            product.IsActive = isActive;

            _unitOfWork.Products.Update(product);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
