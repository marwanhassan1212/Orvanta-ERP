using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class StockTransfer
    {
        public int Id { get; set; }
        public string TransferNumber { get; set; } = string.Empty;
        public int SourceWarehouseId { get; set; }
        public int DestinationWarehouseId { get; set; }
        public DateTime TransferDate { get; set; }
        public StockTransferStatus Status { get; set; }
        public string? Notes { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public Warehouse SourceWarehouse { get; set; } = null!;
        public Warehouse DestinationWarehouse { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;

        public string? ApprovedByUserId { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
        public DateTime? ApprovedAt { get; set; }

        public ICollection<StockTransferItem> Items { get; set; } = new List<StockTransferItem>();
           
    }
}