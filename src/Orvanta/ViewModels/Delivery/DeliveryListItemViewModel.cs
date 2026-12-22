
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryListItemViewModel
    {
        public int Id { get; set; }
        public string DeliveryNumber { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public DateTime DeliveryDate { get; set; }
        public DeliveryStatus Status { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalQuantity { get; set; }
    }
}
