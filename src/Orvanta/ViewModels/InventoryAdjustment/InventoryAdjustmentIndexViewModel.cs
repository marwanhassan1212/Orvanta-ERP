
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentIndexViewModel
    {
        public PagedResult<InventoryAdjustmentListItemViewModel> Adjustments {get; set; } = new ();
        public InventoryAdjustmentFilterViewModel Filters { get; set; } = new();

}
}
