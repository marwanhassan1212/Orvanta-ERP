
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Inventory
{
    public class StockTransferCreateViewModel
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a source warehouse.")]
        public int SourceWarehouseId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a destination warehouse.")]
        public int DestinationWarehouseId { get; set; }

        [Required]
        public DateTime TransferDate { get; set; } = DateTime.Today;

        [StringLength(1000)]
        public string? Notes { get; set; }
        public List<StockTransferItemCreateViewModel> Items { get; set; } = new List<StockTransferItemCreateViewModel>();
        public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Products { get; set; } = new List<SelectListItem>();

    }
}
