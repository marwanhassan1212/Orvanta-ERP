
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Inventory
{
    public class StockTransferIndexViewModel
    {
        public PagedResult<StockTransferListItemViewModel> Transfers { get; set; } = new();
        public StockTransferFilterViewModel Filters { get; set; } = new();

    }
}
