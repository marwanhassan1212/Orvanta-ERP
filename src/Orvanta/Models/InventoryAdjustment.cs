using Orvanta.Models.Enums;

namespace Orvanta.Models
{
    public class InventoryAdjustment
    {
        public int Id { get; set; }
        public string AdjustmentNumber { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public DateTime AdjustmentDate { get; set; }
        public AdjustmentStatus Status { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string CreatedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public Warehouse Warehouse { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;
        public string? ApprovedByUserId { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public ICollection<InventoryAdjustmentItem> Items { get; set; } = new List<InventoryAdjustmentItem>();
        public ICollection<InventoryAdjustmentApprovalHistory> ApprovalHistories { get; set; } = new List<InventoryAdjustmentApprovalHistory>();
    }
}