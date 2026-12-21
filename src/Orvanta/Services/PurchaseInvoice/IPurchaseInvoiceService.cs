using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Services.Interfaces
{
    public interface IPurchaseInvoiceService
    {
        Task<PurchaseInvoiceIndexViewModel> GetAllAsync(PurchaseInvoiceIndexViewModel model);


        Task<PurchaseInvoiceDetailsViewModel?> GetDetailsAsync(int id);
        Task<PurchaseInvoiceCreateViewModel> GetCreateViewModelAsync();
        Task<GoodsReceiptInvoiceItemsViewModel> GetGoodsReceiptItemsAsync(int goodsReceiptId);
        Task<(bool Success, string Message)> CreateAsync(PurchaseInvoiceCreateViewModel model, string userId);
        Task<(bool Success, string Message)> SubmitAsync(int id, string userId);
        Task<(bool Success, string Message)> ApproveAsync(int id, string userId, bool isAdmin);
        Task<(bool Success, string Message)> RejectAsync(PurchaseInvoiceRejectViewModel model, string userId, bool isAdmin);
        Task<(bool Success, string Message)> PostAsync(int id, string userId, bool isAdmin);
        Task<(bool Success, string Message)> CancelAsync(int id, string userId, bool isAdmin);

    }
}