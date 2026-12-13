
using System.ComponentModel.DataAnnotations;

namespace Orvanta.Models.ViewModels.Products
{
    public class ProductFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public bool? IsActive { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinCostPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxCostPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinSellingPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxSellingPrice { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
