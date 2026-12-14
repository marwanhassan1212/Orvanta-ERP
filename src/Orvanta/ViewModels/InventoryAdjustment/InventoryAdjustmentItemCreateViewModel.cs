
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentItemCreateViewModel
    {
        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a product.")]
        public int ProductId { get; set; }

        [Range(typeof(decimal), "0.001", "999999999999",
            ErrorMessage = "Actual quantity must be greater than zero.")]
        public decimal ActualQuantity { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
