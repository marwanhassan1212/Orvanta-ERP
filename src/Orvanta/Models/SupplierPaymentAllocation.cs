namespace Orvanta.Models.Entities
{
    public class SupplierPaymentAllocation
    {
        public int Id { get; set; }
        public int SupplierPaymentId { get; set; }
        public int PurchaseInvoiceId { get; set; }
        public decimal AllocatedAmount { get; set; }
        public DateTime AllocationDate { get; set; }
        public SupplierPayment SupplierPayment { get; set; } = null!;
        public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
    }
}