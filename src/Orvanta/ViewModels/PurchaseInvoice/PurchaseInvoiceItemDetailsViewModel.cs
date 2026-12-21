
namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseInvoiceItemDetailsViewModel
    {
        public int Id { get; set; }
        public int GoodsReceiptItemId { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
