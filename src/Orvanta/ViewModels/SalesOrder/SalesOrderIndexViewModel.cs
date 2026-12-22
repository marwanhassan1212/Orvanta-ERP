
using Orvanta.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Sales
{
    public class SalesOrderIndexViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CustomerId { get; set; }
        public SalesOrderStatus? Status { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        public List<SalesOrderListViewModel> SalesOrders { get; set; } = new();
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
