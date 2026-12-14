
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class StockTransferListItemViewModel
    {
        public int Id { get; set; }
        public string TransferNumber { get; set; } = string.Empty;
        public string SourceWarehouseName { get; set; } = string.Empty;
        public string DestinationWarehouseName { get; set; } = string.Empty;
        public DateTime TransferDate { get; set; }
        public StockTransferStatus Status { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
