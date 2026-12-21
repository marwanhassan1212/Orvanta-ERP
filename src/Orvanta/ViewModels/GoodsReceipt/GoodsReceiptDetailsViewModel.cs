using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptDetailsViewModel
    {
        public int Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public string PurchaseOrderNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string ReceivedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public GoodsReceiptStatus Status { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? RejectionReason { get; set; }
        public string? Notes { get; set; }
        public decimal TotalReceivedQuantity { get; set; }
        public List<GoodsReceiptItemDetailsViewModel> Items { get; set; } = new();

    }
}