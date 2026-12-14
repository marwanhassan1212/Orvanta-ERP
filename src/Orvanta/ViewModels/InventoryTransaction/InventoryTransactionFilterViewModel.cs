
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class InventoryTransactionFilterViewModel
    {
        public string? WarehouseSearch { get; set; }
        public string? ProductSearch { get; set; }
        public InventoryTransactionType? TransactionType { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
