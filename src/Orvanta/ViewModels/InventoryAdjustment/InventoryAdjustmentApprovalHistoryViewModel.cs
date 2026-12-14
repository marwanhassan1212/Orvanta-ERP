using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentApprovalHistoryViewModel
    {
        public int Id { get; set; }
        public AdjustmentApprovalAction Action { get; set; }
        public string PerformedByName { get; set; } = string.Empty;
        public DateTime PerformedAt { get; set; }
        public string? Reason { get; set; }
    }
}