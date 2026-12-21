namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseProductSearchViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
    }
}