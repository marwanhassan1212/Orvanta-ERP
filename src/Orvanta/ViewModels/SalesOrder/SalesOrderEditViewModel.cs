
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Sales
{
    public class SalesOrderEditViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a customer.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid customer.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Order date is required.")]
        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpectedDeliveryDate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999", ErrorMessage = "Discount cannot be negative.")]

        public decimal Discount { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "At least one product is required.")]
        [MinLength(1, ErrorMessage = "Please add at least one product.")]
        public List<SalesOrderItemEditViewModel> Items { get; set; } = new();
        public IEnumerable<SelectListItem> Customers { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();

    }
}
