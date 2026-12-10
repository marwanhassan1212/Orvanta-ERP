
namespace Orvanta.ViewModels.Warehouses
{
    public class WarehouseDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Location { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalGoodsReceipts { get; set; }
        public int TotalInventoryStocks { get; set; }
        public int TotalInventoryTransactions { get; set; }
        public int TotalSourceTransfers { get; set; }
        public int TotalDestinationTransfers { get; set; }
        public int TotalInventoryAdjustments { get; set; }
        public int TotalDeliveries { get; set; }
    }
}
