
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseOrderListViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public PurchaseOrderStatus Status { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
