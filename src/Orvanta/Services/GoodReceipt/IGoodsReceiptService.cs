
using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Services.Interfaces
{
    public interface IGoodsReceiptService
    {
        Task<GoodsReceiptIndexViewModel> GetAllAsync(GoodsReceiptIndexViewModel model);
        Task<GoodsReceiptDetailsViewModel?> GetDetailsAsync(int id);
        Task<GoodsReceiptCreateViewModel> GetCreateViewModelAsync();
        Task<List<GoodsReceiptItemCreateViewModel>> GetPurchaseOrderItemsAsync(int purchaseOrderId);
        Task<(bool Success, string Message)> CreateAsync(GoodsReceiptCreateViewModel model, string userId);
        Task<(bool Success, string Message)> ApproveAsync(int id, string userId, bool isAdmin);
        Task<(bool Success, string Message)> RejectAsync(GoodsReceiptRejectViewModel model, string userId, bool isAdmin);




    }
}
