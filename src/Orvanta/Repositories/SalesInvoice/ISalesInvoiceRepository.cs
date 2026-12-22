
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface ISalesInvoiceRepository
    {
        IQueryable<SalesInvoice> GetAll();
        Task<SalesInvoice?> GetByIdAsync(int id);
        Task<SalesInvoice?> GetByIdWithDetailsAsync(int id);
        Task<SalesInvoice?> GetByInvoiceNumberAsync(string invoiceNumber);
        Task<bool> ExistsForSalesOrderAsync(int salesOrderId);
    }
}
