
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryStockIndexViewModel
    {
        public InventoryStockFilterViewModel Filter { get; set; } = new();
        public PagedResult<InventoryStockListItemViewModel> Stocks { get; set; } = new();

    }
}
