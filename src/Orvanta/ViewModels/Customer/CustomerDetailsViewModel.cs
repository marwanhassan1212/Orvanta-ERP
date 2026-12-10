
namespace Orvanta.ViewModels.Customers
{
    public class CustomerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? TaxNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalSalesOrders { get; set; }
        public int TotalSalesInvoices { get; set; }
        public int TotalCollections { get; set; }
    }
}
