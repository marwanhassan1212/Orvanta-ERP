using Orvanta.Models.Enums;

namespace Orvanta.Models
{
    public class GoodsReceipt
    {
        public int Id { get; set; }
        public int PurchaseOrderId { get; set; }
        public int WarehouseId { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string? Notes { get; set; }
        public string ReceivedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public GoodsReceiptStatus Status { get; set; }
        public string? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? RejectionReason { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public ApplicationUser ReceivedByUser { get; set; } = null!;
        public ICollection<GoodsReceiptItem> Items { get; set; } = new List<GoodsReceiptItem>();


    }
}