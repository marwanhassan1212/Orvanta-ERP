
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseOrderEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [MinLength(1)]
        public List<PurchaseOrderItemInputViewModel> Items { get; set; } = new();

        public List<SelectListItem> Suppliers { get; set; } = new();

        public List<SelectListItem> Products { get; set; } = new();
    }
}
