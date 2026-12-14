
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentUpdateViewModel
    {
        public int Id { get; set; }

        public string AdjustmentNumber { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a warehouse.")]
        public int WarehouseId { get; set; }

        [Required]
        public DateTime AdjustmentDate { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public List<InventoryAdjustmentItemUpdateViewModel> Items
        { get; set; } = new();

        public IEnumerable<SelectListItem> Warehouses { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Products { get; set; }
            = new List<SelectListItem>();
    }
}
