
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AppDbContext _context;

        public AuditLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<AuditLog> GetAll()
        {
            return _context.AuditLogs.AsNoTracking().Include(a => a.User);
        }

        public async Task<AuditLog?> GetByIdAsync(int id)
        {
            return await _context.AuditLogs.AsNoTracking().Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
