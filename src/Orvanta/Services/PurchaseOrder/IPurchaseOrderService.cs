
using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Services.Interfaces
{
    public interface IPurchaseOrderService
    {
        Task<PurchaseOrderIndexViewModel> GetAllAsync(PurchaseOrderIndexViewModel model);
        Task<PurchaseOrderDetailsViewModel?> GetDetailsAsync(int id);
        Task<IEnumerable<PurchaseProductSearchViewModel>> SearchProductsAsync(string term);
        Task<PurchaseOrderCreateViewModel> GetCreateViewModelAsync();
        Task<bool> CreateAsync(PurchaseOrderCreateViewModel model, string createdByUserId);
        Task<PurchaseOrderEditViewModel?> GetEditViewModelAsync(int id);
        Task<IEnumerable<PurchaseSupplierSearchViewModel>> SearchSuppliersAsync(string term);
        Task<bool> UpdateAsync(PurchaseOrderEditViewModel model);
        Task<bool> SubmitAsync(int id, string userId);
        Task<bool> ApproveAsync(int id, string approverUserId);
        Task<bool> RejectAsync(int id, string approverUserId, string reason);
        Task<bool> ApproveAsync(int id, string approverUserId, bool isAdmin);
    }
}
