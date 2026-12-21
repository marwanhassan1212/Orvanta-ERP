
using Orvanta.Models;
using Orvanta.Models.Enums;

namespace Orvanta.Repositories.Interfaces
{
    public interface IPurchaseOrderRepository
    {
        Task<(IEnumerable<Models.PurchaseOrder> PurchaseOrders, int TotalCount)> GetAllAsync(string? searchTerm,
            int? supplierId, PurchaseOrderStatus? status, DateTime? fromDate,
            DateTime? toDate, int pageNumber, int pageSize);
        Task<Models.PurchaseOrder?> GetByIdAsync(int id);

        Task<Models.PurchaseOrder?> GetByOrderNumberAsync(string orderNumber);

        Task<bool> ExistsByOrderNumberAsync(string orderNumber, int? excludePurchaseOrderId = null);
        Task AddAsync(Models.PurchaseOrder purchaseOrder);
        void Update(Models.PurchaseOrder purchaseOrder);
        Task<bool> ExistsByIdAsync(int id);
    }
}
