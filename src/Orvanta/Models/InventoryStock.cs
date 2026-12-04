namespace Orvanta.Models.Entities
{
    public class InventoryStock
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public decimal QuantityOnHand { get; set; }
        public decimal QuantityReserved { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}