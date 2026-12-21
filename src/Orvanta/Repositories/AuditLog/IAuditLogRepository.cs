
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IAuditLogRepository
    {
        IQueryable<AuditLog> GetAll();
        Task<AuditLog?> GetByIdAsync(int id);
    }
}
