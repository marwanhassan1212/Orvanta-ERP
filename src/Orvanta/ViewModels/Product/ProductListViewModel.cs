
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.Models.ViewModels.Products
{
    public class ProductListViewModel
    {
        public IEnumerable<ProductItemViewModel> Products { get; set; } = new List<ProductItemViewModel>();
        public ProductFilterViewModel Filter { get; set; } = new();
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

    }
}
