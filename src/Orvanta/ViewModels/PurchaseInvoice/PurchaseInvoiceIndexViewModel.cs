
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseInvoiceIndexViewModel
    {
        public string? SearchTerm { get; set; }
        public int? SupplierId { get; set; }
        public InvoiceStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int CurrentPage { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
        public List<PurchaseInvoiceListViewModel> PurchaseInvoices { get; set; } = new();
        public IEnumerable<SelectListItem> Suppliers { get; set; } = new List<SelectListItem>();

    }
}
