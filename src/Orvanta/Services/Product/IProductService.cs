
using Orvanta.Models.ViewModels.Products;

namespace Orvanta.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductListViewModel> GetAllAsync(ProductFilterViewModel filter);
        Task<ProductDetailsViewModel?> GetDetailsAsync(int id);
        Task<CreateProductViewModel> GetCreateViewModelAsync();
        Task<UpdateProductViewModel?> GetByIdAsync(int id);
        Task<string?> CreateAsync(CreateProductViewModel model);
        Task<string?> UpdateAsync(UpdateProductViewModel model);
        Task<bool> ChangeStatusAsync(int id, bool isActive);
    }
}
