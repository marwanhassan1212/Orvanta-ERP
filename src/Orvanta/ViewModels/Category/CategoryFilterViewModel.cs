
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Categories
{
    public class CategoryFilterViewModel
    {
        public string? SearchTerm { get; set; }
        public bool? IsActive { get; set; }

        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "name";
        public string SortDirection { get; set; } = "ascending";
    }
}
