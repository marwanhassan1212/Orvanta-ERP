namespace Orvanta.Models.Entities
{
    public class Expense
    {
        public int Id { get; set; }
        public string ExpenseCategory { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public ApplicationUser CreatedByUser { get; set; } = null!;
        public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;
        public string? ApprovedByUserId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public ApplicationUser? ApprovedByUser { get; set; }
    }
}