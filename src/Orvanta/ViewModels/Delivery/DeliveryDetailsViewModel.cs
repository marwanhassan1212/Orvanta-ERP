
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryDetailsViewModel
    {
        public int Id { get; set; }
        public string DeliveryNumber { get; set; } = string.Empty;
        public int SalesOrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public int DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;
        public DateTime DeliveryDate { get; set; }
        public DeliveryStatus Status { get; set; }
        public string? Notes { get; set; }
        public string DeliveredByUserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal TotalQuantity { get; set; }
        public int ItemsCount { get; set; }

        public List<DeliveryDetailsItemViewModel> Items { get; set; } = new();
        public bool CanEdit { get; set; }
        public bool CanAssign { get; set; }
        public bool CanPickup { get; set; }
        public bool CanStartTransit { get; set; }
        public bool CanMarkDelivered { get; set; }
        public bool CanMarkFailed { get; set; }
        public bool CanCancel { get; set; }
        public bool CanCreateInvoice { get; set; }
        public int? SalesInvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Drivers { get; set; } = new();

    }
}
