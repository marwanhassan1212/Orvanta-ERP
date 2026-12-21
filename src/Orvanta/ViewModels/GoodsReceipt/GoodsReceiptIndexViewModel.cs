using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptIndexViewModel
    {
        public string? SearchTerm { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? WarehouseId { get; set; }
        public GoodsReceiptStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
        public IEnumerable<SelectListItem> PurchaseOrders { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Warehouses { get; set; } = new List<SelectListItem>();
        public IEnumerable<GoodsReceiptListViewModel> GoodsReceipts { get; set; } = new List<GoodsReceiptListViewModel>();

    }
}