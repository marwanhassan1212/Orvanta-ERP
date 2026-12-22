
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Sales
{
    public class SalesInvoiceCreateViewModel
    {
        [Required]
        public int SalesOrderId { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.Today;
        public DateTime? DueDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Discount { get; set; }

        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<SalesInvoiceItemCreateViewModel> Items { get; set; } = new();
    }
}
