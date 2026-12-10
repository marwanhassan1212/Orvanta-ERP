
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Customers
{
    public class CustomerIndexViewModel
    {
        public CustomerFilterViewModel Filter { get; set; } = new();
        public PagedResult<CustomerListItemViewModel> Customers { get; set; } = new();
    }
}
