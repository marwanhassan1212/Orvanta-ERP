namespace Orvanta.Models.Entities
{
    public class DeliveryItem
    {
        public int Id { get; set; }
        public int DeliveryId { get; set; }
        public int SalesOrderItemId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public Delivery Delivery { get; set; } = null!;
        public SalesOrderItem SalesOrderItem { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}