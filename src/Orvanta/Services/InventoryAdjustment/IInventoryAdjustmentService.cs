
using Orvanta.ViewModels.Inventory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Orvanta.Services.Interfaces
{
    public interface IInventoryAdjustmentService
    {
        Task<InventoryAdjustmentIndexViewModel> GetAdjustmentsAsync(InventoryAdjustmentFilterViewModel filter);
        Task<InventoryAdjustmentDetailsViewModel?> GetDetailsAsync(int id);
        Task<InventoryAdjustmentCreateViewModel> GetCreateFormAsync();
        Task<InventoryAdjustmentUpdateViewModel?> GetUpdateFormAsync(int id);
        Task<int> CreateAsync(InventoryAdjustmentCreateViewModel model, string createdByUserId);
        Task<bool> UpdateAsync(int id, InventoryAdjustmentUpdateViewModel model);
        Task<bool> SubmitAsync(int id);
        Task<bool> ApproveAsync(int id, string approvedByUserId);
        Task<bool> RejectAsync(int id, string rejectedByUserId, string rejectionReason);
        Task<bool> PostAsync(int id, string postedByUserId);
    }
}
