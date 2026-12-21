
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseOrderItemInputViewModel
    {
        public int? Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.001", "999999999")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal UnitPrice { get; set; }

        [Range(typeof(decimal), "0", "999999999")]
        public decimal Discount { get; set; }
    }
}
