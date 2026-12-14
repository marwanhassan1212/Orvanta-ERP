
using Orvanta.ViewModels.Inventory;

namespace Orvanta.Services.Interfaces
{
    public interface IStockTransferService
    {
       
        Task<StockTransferIndexViewModel> GetTransfersAsync(StockTransferFilterViewModel filter);       
        Task<StockTransferDetailsViewModel?> GetDetailsAsync(int id);  
        Task<int> CreateAsync(StockTransferCreateViewModel model, string createdByUserId);
        Task<bool> SubmitAsync(int id);
        Task<bool> ApproveAsync(int id, string approvedByUserId);
        Task<bool> StartTransferAsync(int id, string userId);       
        Task<bool> CompleteTransferAsync(int id, string userId);
        Task<bool> CancelAsync(int id);
        Task<StockTransferCreateViewModel> GetCreateFormAsync();
    }
}
