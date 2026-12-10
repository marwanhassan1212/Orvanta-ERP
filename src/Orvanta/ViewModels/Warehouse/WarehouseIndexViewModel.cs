
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Warehouses
{
    public class WarehouseIndexViewModel
    {
        public WarehouseFilterViewModel Filter { get; set; } = new();
        public PagedResult<WarehouseListItemViewModel> Warehouses { get; set; } = new();
    }
}
