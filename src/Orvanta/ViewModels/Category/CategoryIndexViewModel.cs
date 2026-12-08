
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Categories
{
    public class CategoryIndexViewModel
    {
        public CategoryFilterViewModel Filter { get; set; } = new();
        public PagedResult<CategoryListItemViewModel> Categories { get; set; } = new();
    }
}
