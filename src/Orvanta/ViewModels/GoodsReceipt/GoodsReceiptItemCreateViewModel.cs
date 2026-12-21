using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptItemCreateViewModel
    {
        [Required]
        public int PurchaseOrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal OrderedQuantity { get; set; }
        public decimal PreviouslyReceivedQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }

        [Required]
        [Range(typeof(decimal), "0.001", "999999999")]
        public decimal ReceivedQuantity { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}