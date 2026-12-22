
namespace Orvanta.ViewModels.Sales
{
    public class SalesInvoiceDetailsItemViewModel
    {
        public int Id { get; set; }
        public int SalesOrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
