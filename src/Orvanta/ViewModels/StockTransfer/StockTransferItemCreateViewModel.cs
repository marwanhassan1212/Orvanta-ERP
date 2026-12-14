
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Inventory
{
    public class StockTransferItemCreateViewModel
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a product.")]
        public int ProductId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.001", "999999999999999.999",
            ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }
    }
}
