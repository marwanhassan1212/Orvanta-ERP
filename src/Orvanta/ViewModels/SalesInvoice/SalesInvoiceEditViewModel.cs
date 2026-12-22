
using System.ComponentModel.DataAnnotations;

namespace Orvanta.ViewModels.Sales
{
    public class SalesInvoiceEditViewModel
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Discount { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<SalesInvoiceItemEditViewModel> Items { get; set; } = new();
    }
}
