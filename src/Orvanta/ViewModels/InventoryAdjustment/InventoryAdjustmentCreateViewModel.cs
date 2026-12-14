
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentCreateViewModel
    {
        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a warehouse.")]
        public int WarehouseId { get; set; }

        [Required]
        public DateTime AdjustmentDate { get; set; } = DateTime.Today;

        [Required]
        [StringLength(500,
            ErrorMessage = "Reason cannot exceed 500 characters.")]
        public string Reason { get; set; } = string.Empty;

        public List<InventoryAdjustmentItemCreateViewModel> Items
        { get; set; } = new();

        public IEnumerable<SelectListItem> Warehouses { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Products { get; set; }
            = new List<SelectListItem>();
    }
}
