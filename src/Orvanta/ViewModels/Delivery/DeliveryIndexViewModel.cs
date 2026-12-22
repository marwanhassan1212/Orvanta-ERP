
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryIndexViewModel
    {
        public string? SearchTerm { get; set; }
        public DeliveryStatus? Status { get; set; }
        public int? WarehouseId { get; set; }
        public int? DriverId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
        public IEnumerable<DeliveryListItemViewModel> Deliveries { get; set; } = new List<DeliveryListItemViewModel>();
        public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Drivers { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Statuses { get; set; } = new List<SelectListItem>();

    }
}
