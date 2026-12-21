
using Orvanta.Models.Enums;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseInvoiceDetailsViewModel
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;
        public string? SupplierInvoiceNumber { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? ApprovedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public InvoiceStatus Status { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<PurchaseInvoiceItemDetailsViewModel> Items { get; set; } = new();
        public decimal TotalPaid { get; set; }
        public decimal OutstandingBalance { get; set; }
    }
}
