using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryTransactionIndexViewModel
    {
        public InventoryTransactionFilterViewModel Filter { get; set; } = new();
        public PagedResult<InventoryTransactionListItemViewModel> Transactions { get; set; } = new();
    }
}
