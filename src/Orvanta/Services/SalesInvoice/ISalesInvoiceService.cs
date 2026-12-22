
using Orvanta.ViewModels.Sales;
using Orvanta.ViewModels.SalesInvoice;

namespace Orvanta.Services.Interfaces
{
    public interface ISalesInvoiceService
    {
        Task<SalesInvoiceIndexViewModel> GetAllAsync(SalesInvoiceIndexViewModel model);
        Task<SalesInvoiceDetailsViewModel?> GetByIdAsync(int id);
        Task<int> CreateAsync(SalesInvoiceCreateViewModel model, string userId);
        Task<bool> UpdateAsync(SalesInvoiceEditViewModel model, string userId);
        Task<bool> SubmitAsync(int id, string userId);
        Task<bool> ApproveAsync(int id, string userId);
        Task<bool> RejectAsync(int id, string userId, string reason);
        Task<bool> PostAsync(int id, string userId);
        Task<bool> CancelAsync(int id, string userId, string reason);
        Task<bool> HasInvoiceableDeliveryAsync(int salesOrderId);

    }
}
