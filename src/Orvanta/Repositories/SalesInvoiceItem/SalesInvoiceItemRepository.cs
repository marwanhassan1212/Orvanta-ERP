
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class SalesInvoiceItemRepository :ISalesInvoiceItemRepository
    {
        private readonly AppDbContext _context;

        public SalesInvoiceItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<SalesInvoiceItem> GetAll()
        {
            return _context.SalesInvoiceItems.AsNoTracking().Include(i => i.Product);
        }

        public async Task<List<SalesInvoiceItem>> GetByInvoiceIdAsync(int salesInvoiceId)
        {
            return await _context.SalesInvoiceItems.AsNoTracking()
                .Include(i => i.Product).Include(i => i.SalesOrderItem)
                .Where(i => i.SalesInvoiceId == salesInvoiceId).ToListAsync();
        }
    }
}
