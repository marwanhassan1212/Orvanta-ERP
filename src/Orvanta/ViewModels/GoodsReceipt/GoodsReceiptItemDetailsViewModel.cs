namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptItemDetailsViewModel
    {
        public int PurchaseOrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal OrderedQuantity { get; set; }
        public decimal PreviouslyReceivedQuantity { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
        public string? Notes { get; set; }
    }
}