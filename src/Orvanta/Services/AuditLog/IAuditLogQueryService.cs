
using Orvanta.ViewModels.AuditLogs;

namespace Orvanta.Services.Interfaces
{
    public interface IAuditLogQueryService
    {
        Task<AuditLogIndexViewModel> GetAllAsync(AuditLogIndexViewModel model);
        Task<AuditLogDetailsViewModel?> GetDetailsAsync(int id);



}
}
