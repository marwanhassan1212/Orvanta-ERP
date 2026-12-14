
namespace Orvanta.ViewModels.Inventory
{
    public class InventoryAdjustmentDetailsItemViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? SKU { get; set; }
        public decimal SystemQuantity { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal Difference { get; set; }
        public string? Notes { get; set; }
    }
}
