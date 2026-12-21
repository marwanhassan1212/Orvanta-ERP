
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseOrderCreateViewModel
    {
        [Required]
        public int SupplierId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Today;

        public DateTime? ExpectedDeliveryDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Add at least one product.")]
        public List<PurchaseOrderItemInputViewModel> Items { get; set; } = new();
        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();

    }
}
