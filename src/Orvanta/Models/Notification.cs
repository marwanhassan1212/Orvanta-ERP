using Orvanta.Models.Enums;

namespace Orvanta.Models.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public string RecipientUserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public ApplicationUser RecipientUser { get; set; } = null!;
    }
}