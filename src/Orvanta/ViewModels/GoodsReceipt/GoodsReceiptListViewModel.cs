using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Purchasing
{
    public class GoodsReceiptListViewModel
    {
        public int Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public string PurchaseOrderNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string WarehouseName { get; set; } = string.Empty;
        public DateTime ReceiptDate { get; set; }
        public string ReceivedByName { get; set; } = string.Empty;
        public GoodsReceiptStatus Status { get; set; }
        public int ItemsCount { get; set; }
        public decimal TotalReceivedQuantity { get; set; }
    }
}