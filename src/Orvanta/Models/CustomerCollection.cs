using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class CustomerCollection
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CollectionNumber { get; set; } = string.Empty;
        public DateTime CollectionDate { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public Customer Customer { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;
        public ICollection<CustomerPaymentAllocation> PaymentAllocations { get; set; } = new List<CustomerPaymentAllocation>();
   

    }
}