
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryCreateViewModel
    {
        [Required]
        [Display(Name = "Sales Order")]
        public int SalesOrderId { get; set; }

        [Required]
        [Display(Name = "Warehouse")]
        public int WarehouseId { get; set; }

        [Required]
        [Display(Name = "Driver")]
        public int DriverId { get; set; }

        [Required]
        [Display(Name = "Delivery Date")]
        public DateTime DeliveryDate { get; set; } = DateTime.Today;

        [StringLength(1000)]
        public string? Notes { get; set; }

        public List<DeliveryItemCreateViewModel> Items { get; set; } = new();
        public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Drivers { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> SalesOrders { get; set; } = new List<SelectListItem>();
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
    }
}
