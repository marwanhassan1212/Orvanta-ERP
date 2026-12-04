using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class SupplierPayment
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string PaymentNumber { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public Supplier Supplier { get; set; } = null!;
        public ApplicationUser CreatedByUser { get; set; } = null!;
        public ICollection<SupplierPaymentAllocation> PaymentAllocations { get; set; } = new List<SupplierPaymentAllocation>();


    }
}