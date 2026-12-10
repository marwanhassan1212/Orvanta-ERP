
using Orvanta.ViewModels.Common;

namespace Orvanta.ViewModels.Suppliers
{
    public class SupplierIndexViewModel
    {
        public SupplierFilterViewModel Filter { get; set; } = new();
        public PagedResult<SupplierListItemViewModel> Suppliers { get; set; } = new();
    }
}
