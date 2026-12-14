
using Orvanta.Models.Enums;

namespace Orvanta.Models
{
    public class InventoryAdjustmentApprovalHistory
    {
        public int Id { get; set; }
        public int InventoryAdjustmentId { get; set; }
        public AdjustmentApprovalAction Action { get; set; }
        public string PerformedByUserId { get; set; } = string.Empty;
        public DateTime PerformedAt { get; set; }
        public string? Reason { get; set; }
        public InventoryAdjustment InventoryAdjustment { get; set; } = null!;
        public ApplicationUser PerformedByUser { get; set; } = null!;
    }
}
