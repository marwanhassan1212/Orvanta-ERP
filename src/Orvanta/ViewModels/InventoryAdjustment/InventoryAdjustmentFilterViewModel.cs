
using Orvanta.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentFilterViewModel
    {
        public string? Search { get; set; }
        public int? WarehouseId { get; set; }
        public AdjustmentStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Statuses { get; set; } = new List<SelectListItem>();

    }
}
