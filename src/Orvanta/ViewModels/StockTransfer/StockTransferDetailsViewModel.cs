
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class StockTransferDetailsViewModel
    {
        public int Id { get; set; }
        public string TransferNumber { get; set; } = string.Empty;
        public string SourceWarehouseName { get; set; } = string.Empty;
        public string DestinationWarehouseName { get; set; } = string.Empty;
        public DateTime TransferDate { get; set; }
        public StockTransferStatus Status { get; set; }
        public string? Notes { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public IEnumerable<StockTransferDetailsItemViewModel> Items { get; set; } = new List<StockTransferDetailsItemViewModel>();

    }
}
