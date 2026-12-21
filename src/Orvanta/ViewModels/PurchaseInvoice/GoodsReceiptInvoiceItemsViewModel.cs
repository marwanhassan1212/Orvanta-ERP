namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptInvoiceItemsViewModel
    {
        public string SupplierName { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public List<PurchaseInvoiceItemCreateViewModel> Items { get; set; } = new();
    }
}