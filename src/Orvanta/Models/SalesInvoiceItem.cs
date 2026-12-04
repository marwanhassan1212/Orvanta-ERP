namespace Orvanta.Models.Entities
{
    public class SalesInvoiceItem
    {
        public int Id { get; set; }
        public int SalesInvoiceId { get; set; }
        public int SalesOrderItemId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
        public SalesInvoice SalesInvoice { get; set; } = null!;
        public SalesOrderItem SalesOrderItem { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}