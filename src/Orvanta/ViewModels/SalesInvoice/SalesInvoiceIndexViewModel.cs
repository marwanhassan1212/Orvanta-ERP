using Orvanta.Models.Enums;
using Orvanta.ViewModels.Sales;
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.SalesInvoice
{
    public class SalesInvoiceIndexViewModel
    {
        public string? SearchTerm { get; set; }
        public InvoiceStatus? Status { get; set; }
        public int? CustomerId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        public List<SalesInvoiceListItemViewModel> Invoices { get; set; } = new();
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
