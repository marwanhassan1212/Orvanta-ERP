
namespace Orvanta.ViewModels.AuditLogs
{
    public class AuditLogItemViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public string? IpAddress { get; set; }  
        public DateTime CreatedAt { get; set; }
    }
}
