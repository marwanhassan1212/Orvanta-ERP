
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Purchasing
{
    public class PurchaseInvoiceCreateViewModel
    {
        [Required]
        public int GoodsReceiptId { get; set; }

        [StringLength(50)]
        public string? SupplierInvoiceNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal Discount { get; set; }

        public List<PurchaseInvoiceItemCreateViewModel> Items { get; set; } = new();
        public IEnumerable<SelectListItem> GoodsReceipts { get; set; } = new List<SelectListItem>();
        public string SupplierName { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
