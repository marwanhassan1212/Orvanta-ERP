
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Orvanta.ViewModels.AuditLogs
{
    public class AuditLogIndexViewModel
    {
        public List<AuditLogItemViewModel> AuditLogs { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? Action { get; set; }
        public string? EntityType { get; set; }
        public string? UserId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public List<SelectListItem> Users { get; set; } = new();
        public List<SelectListItem> Actions { get; set; } = new();
        public List<SelectListItem> EntityTypes { get; set; } = new();
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);

    }
}
