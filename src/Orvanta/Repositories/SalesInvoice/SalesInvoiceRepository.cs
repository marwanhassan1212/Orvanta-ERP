
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class SalesInvoiceRepository : ISalesInvoiceRepository
    {
        private readonly AppDbContext _context;

        public SalesInvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<SalesInvoice> GetAll()
        {
            return _context.SalesInvoices.AsNoTracking().Include(i => i.Customer)
                .Include(i => i.SalesOrder);
        }


        public async Task<SalesInvoice?> GetByIdAsync(int id)
        {
            return await _context.SalesInvoices.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<SalesInvoice?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.SalesInvoices.Include(i => i.Customer)
                .Include(i => i.SalesOrder).Include(i => i.CreatedByUser).Include(i => i.ApprovedByUser)
                .Include(i => i.Items).ThenInclude(item => item.Product)
                .Include(i => i.Items)
                    .ThenInclude(item => item.SalesOrderItem)
                .Include(i => i.PaymentAllocations)
                .FirstOrDefaultAsync(i => i.Id == id);

        }

        public async Task<SalesInvoice?> GetByInvoiceNumberAsync(string invoiceNumber)
        {
            return await _context.SalesInvoices.FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
        }
        public async Task<bool> ExistsForSalesOrderAsync(int salesOrderId)
        {
            return await _context.SalesInvoices.AnyAsync(i => i.SalesOrderId == salesOrderId);
        }
    }
}
