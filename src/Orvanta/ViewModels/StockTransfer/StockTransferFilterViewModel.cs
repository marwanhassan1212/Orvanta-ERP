
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Inventory
{
    public class StockTransferFilterViewModel
    {
        public string? Search { get; set; }
        public string? SourceWarehouseName { get; set; }
        public string? DestinationWarehouseName { get; set; }
        public StockTransferStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
