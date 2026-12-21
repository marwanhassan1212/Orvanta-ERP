
using Orvanta.Models;
using Orvanta.Models.Enums;

namespace Orvanta.Repositories.Interfaces
{
    public interface IPurchaseInvoiceRepository
    {
        Task<(IEnumerable<PurchaseInvoice> PurchaseInvoices, int TotalCount)> GetAllAsync(string? searchTerm,
            int? supplierId, InvoiceStatus? status, DateTime? fromDate, DateTime? toDate, int pageNumber,
            int pageSize);

        Task<PurchaseInvoice?> GetByIdAsync(int id);
        Task<PurchaseInvoice?> GetByInvoiceNumberAsync(string invoiceNumber);
        Task<bool> ExistsByInvoiceNumberAsync(string invoiceNumber, int? excludePurchaseInvoiceId = null);
        Task<bool> ExistsBySupplierInvoiceNumberAsync(int supplierId, string supplierInvoiceNumber,
            int? excludePurchaseInvoiceId = null);

        Task<decimal> GetInvoicedQuantityAsync(int goodsReceiptItemId, int? excludePurchaseInvoiceId = null);
        Task AddAsync(PurchaseInvoice purchaseInvoice);
        void Update(PurchaseInvoice purchaseInvoice);
        Task<bool> ExistsByIdAsync(int id);
    }
}
