
namespace Orvanta.ViewModels.Inventory
{
    public class InventoryStockListItemViewModel
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal QuantityOnHand { get; set; }
        public decimal QuantityReserved { get; set; }
        public decimal AvailableQuantity => QuantityOnHand - QuantityReserved;
        public DateTime LastUpdatedAt { get; set; }
    }
}
