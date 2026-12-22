
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Sales
{
    public class SalesOrderItemCreateViewModel
    {
        [Required(ErrorMessage = "Please select a product.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid product.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(typeof(decimal), "0.001", "9999999999999999",
            ErrorMessage = "Quantity must be greater than zero.")]
        public decimal Quantity { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999",
            ErrorMessage = "Discount cannot be negative.")]
        public decimal Discount { get; set; }
    }
}
