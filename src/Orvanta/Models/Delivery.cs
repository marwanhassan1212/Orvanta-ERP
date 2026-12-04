using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class Delivery
    {
        public int Id { get; set; }
        public int SalesOrderId { get; set; }
        public int WarehouseId { get; set; }
        public int DriverId { get; set; }
        public string DeliveryNumber { get; set; } = string.Empty;
        public DateTime DeliveryDate { get; set; }
        public DeliveryStatus Status { get; set; }
        public string? Notes { get; set; }
        public string DeliveredByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public SalesOrder SalesOrder { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
        public ApplicationUser DeliveredByUser { get; set; } = null!;
        public Driver Driver { get; set; } = null!;

        public ICollection<DeliveryItem> Items { get; set; } = new List<DeliveryItem>();
      
    }
}