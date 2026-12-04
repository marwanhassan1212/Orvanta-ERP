namespace Orvanta.Models.Entities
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
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public ApplicationUser ReceivedByUser { get; set; } = null!;
        public ICollection<GoodsReceiptItem> Items { get; set; } = new List<GoodsReceiptItem>();


    }
}