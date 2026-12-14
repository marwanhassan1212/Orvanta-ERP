using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentDetailsViewModel
    {
        public int Id { get; set; }

        public string AdjustmentNumber { get; set; } = string.Empty;

        public string WarehouseName { get; set; } = string.Empty;

        public DateTime AdjustmentDate { get; set; }

        public AdjustmentStatus Status { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string CreatedById { get; set; } = string.Empty;

        public string CreatedByName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public string? ApprovedByName { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public decimal TotalSystemQuantity { get; set; }

        public decimal TotalActualQuantity { get; set; }

        public decimal TotalDifference { get; set; }

        public IEnumerable<InventoryAdjustmentDetailsItemViewModel> Items { get; set; }
            = new List<InventoryAdjustmentDetailsItemViewModel>();

        public IEnumerable<InventoryAdjustmentApprovalHistoryViewModel> ApprovalHistories { get; set; }
            = new List<InventoryAdjustmentApprovalHistoryViewModel>();

    }
}