using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class InvoiceApprovalHistory
    {
        public int Id { get; set; }
        public DocumentType DocumentType { get; set; }
        public int DocumentId { get; set; }
        public ApprovalAction Action { get; set; }
        public string PerformedByUserId { get; set; } = string.Empty;
        public string? Reason { get; set; }
        public DateTime PerformedAt { get; set; }
        public ApplicationUser PerformedByUser { get; set; } = null!;
    }
}