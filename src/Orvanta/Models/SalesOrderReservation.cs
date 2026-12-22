namespace Orvanta.Models
{
    public class SalesOrderReservation
    {
        public int Id { get; set; }
        public int SalesOrderId { get; set; }
        public int SalesOrderItemId { get; set; }
        public int InventoryStockId { get; set; }
        public decimal QuantityReserved { get; set; }
        public decimal QuantityReleased { get; set; }
        public decimal QuantityDispatched { get; set; }
        public DateTime CreatedAt { get; set; }
        public SalesOrder SalesOrder { get; set; } = null!;
        public SalesOrderItem SalesOrderItem { get; set; } = null!;
        public InventoryStock InventoryStock { get; set; } = null!;
    }
}