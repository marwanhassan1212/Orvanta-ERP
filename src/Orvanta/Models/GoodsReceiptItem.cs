namespace Orvanta.Models.Entities
{
    public class GoodsReceiptItem
    {
        public int Id { get; set; }
        public int GoodsReceiptId { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public int ProductId { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public string? Notes { get; set; }
        public GoodsReceipt GoodsReceipt { get; set; } = null!;
        public PurchaseOrderItem PurchaseOrderItem { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    }
}