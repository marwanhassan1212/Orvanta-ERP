
namespace Orvanta.Services.Interfaces
{
    public interface IInventoryAdjustmentApprovalService
    {
        Task<(bool Success, string Message)> ApproveAsync(int adjustmentId, string performedByUserId);
        Task<(bool Success, string Message)> RejectAsync(int adjustmentId, string performedByUserId, string reason);
    }
}
