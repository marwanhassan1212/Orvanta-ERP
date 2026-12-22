
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Sales
{
    public class SalesInvoiceItemCreateViewModel
    {
        [Required]
        public int SalesOrderItemId { get; set; }

        [Required]
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.001", "999999999999999")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal UnitPrice { get; set; }

        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
