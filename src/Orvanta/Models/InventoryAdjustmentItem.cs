namespace Orvanta.Models.Entities
{
    public class InventoryAdjustmentItem
    {
        public int Id { get; set; }
        public int InventoryAdjustmentId { get; set; }
        public int ProductId { get; set; }
        public decimal SystemQuantity { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal Difference { get; set; }
        public string? Notes { get; set; }
        public InventoryAdjustment InventoryAdjustment { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}