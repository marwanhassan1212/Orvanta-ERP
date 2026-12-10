
namespace Orvanta.ViewModels.Suppliers
{
    public class SupplierDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? TaxNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalPurchaseOrders { get; set; }
        public int TotalPurchaseInvoices { get; set; }
        public int TotalPayments { get; set; }
    }
}
