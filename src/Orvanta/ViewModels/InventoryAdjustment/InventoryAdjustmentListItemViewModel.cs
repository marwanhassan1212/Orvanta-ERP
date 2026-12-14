
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentListItemViewModel
    {
        public int Id { get; set; }
        public string AdjustmentNumber { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public DateTime AdjustmentDate { get; set; }
        public AdjustmentStatus Status { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public int ItemsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
