using Orvanta.Models.Enums;
using Orvanta.ViewModels.Sales;

namespace Orvanta.Services.Interfaces
{
    public interface ISalesOrderService
    {
        Task<SalesOrderIndexViewModel> GetAllAsync(SalesOrderIndexViewModel model);
        Task<SalesOrderDetailsViewModel?> GetByIdAsync(int id);
        Task<int> CreateAsync(SalesOrderCreateViewModel model, string userId);
        Task<bool> UpdateAsync(SalesOrderEditViewModel model, string userId);
        Task<bool> SubmitAsync(int id, string userId);
        Task<bool> ApproveAsync(int id, string userId);
        Task<bool> RejectAsync(int id, string userId, string reason);
        Task<bool> CancelAsync(int id, string userId, string reason);
    }
}