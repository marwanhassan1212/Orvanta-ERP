
namespace Orvanta.ViewModels.Deliveries
{
    public class DeliveryDetailsItemViewModel
    {
        public int Id { get; set; }
        public int SalesOrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal OrderedQuantity { get; set; }
        public decimal PreviouslyAllocatedQuantity { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
