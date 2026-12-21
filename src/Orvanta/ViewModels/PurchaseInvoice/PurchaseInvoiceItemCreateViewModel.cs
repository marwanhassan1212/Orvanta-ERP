
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseInvoiceItemCreateViewModel
    {
        public int GoodsReceiptItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal ReceivedQuantity { get; set; }
        public decimal PreviouslyInvoicedQuantity { get; set; }
        public decimal AvailableQuantity { get; set; }
        public bool IsSelected { get; set; }

        [Range(typeof(decimal), "0.001", "9999999999999999", ErrorMessage = "Quantity must be greater than zero.")]

        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999", ErrorMessage = "Unit price cannot be negative.")]

        public decimal UnitPrice { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999", ErrorMessage = "Discount cannot be negative.")]
        public decimal Discount { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999", ErrorMessage = "Tax amount cannot be negative.")]
        public decimal TaxAmount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
