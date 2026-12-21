
using Orvanta.Models.Enums;

namespace Orvanta.Models
{
    public class PurchaseOrder
    {
        public int Id { get; set; }

        public int SupplierId { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        public PurchaseOrderStatus Status { get; set; }

        public string? Notes { get; set; }

        public string CreatedByUserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // Approval Information
        public string? ApprovedByUserId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        // Rejection Information
        public string? RejectedByUserId { get; set; }

        public DateTime? RejectedAt { get; set; }

        public string? RejectionReason { get; set; }

        // Navigation Properties
        public Supplier Supplier { get; set; } = null!;

        public ApplicationUser CreatedByUser { get; set; } = null!;

        public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();


        public ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();

    }
}
