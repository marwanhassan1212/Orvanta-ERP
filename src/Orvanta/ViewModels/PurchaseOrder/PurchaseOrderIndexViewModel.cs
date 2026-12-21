
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseOrderIndexViewModel
    {
        public string? SearchTerm { get; set; }
        public int? SupplierId { get; set; }
        public PurchaseOrderStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public List<SelectListItem> Suppliers { get; set; } = new();
        public IEnumerable<SelectListItem> Statuses { get; set; } = new List<SelectListItem>();
        public IEnumerable<PurchaseOrderListViewModel> PurchaseOrders { get; set; } = new List<PurchaseOrderListViewModel>();
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
