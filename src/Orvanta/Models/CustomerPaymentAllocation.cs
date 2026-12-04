namespace Orvanta.Models.Entities
{
    public class CustomerPaymentAllocation
    {
        public int Id { get; set; }
        public int CustomerCollectionId { get; set; }
        public int SalesInvoiceId { get; set; }
        public decimal AllocatedAmount { get; set; }
        public DateTime AllocationDate { get; set; }
        public CustomerCollection CustomerCollection { get; set; } = null!;
        public SalesInvoice SalesInvoice { get; set; } = null!;
    }
}