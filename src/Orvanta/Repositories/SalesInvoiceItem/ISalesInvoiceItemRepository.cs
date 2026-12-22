
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface ISalesInvoiceItemRepository
    {
        IQueryable<SalesInvoiceItem> GetAll();
        Task<List<SalesInvoiceItem>> GetByInvoiceIdAsync(int salesInvoiceId);
    }
}
