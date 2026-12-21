    namespace Orvanta.Models
    {
        public class PurchaseInvoiceItem
        {
            public int Id { get; set; }
            public int PurchaseInvoiceId { get; set; }
            public int GoodsReceiptItemId { get; set; }
            public int ProductId { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Discount { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal LineTotal { get; set; }
            public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
            public GoodsReceiptItem GoodsReceiptItem { get; set; } = null!;
            public Product Product { get; set; } = null!;
        }
    }