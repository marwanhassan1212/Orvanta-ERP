
using Orvanta.Models;
using Orvanta.Models.Enums;

namespace Orvanta.Repositories.Interfaces
{
    public interface ISalesOrderRepository
    {
        Task<(IEnumerable<SalesOrder> SalesOrders, int TotalCount)> GetAllAsync(string? searchTerm,
            int? customerId, SalesOrderStatus? status, DateTime? fromDate, DateTime? toDate,
            int pageNumber, int pageSize);

        Task<SalesOrder?> GetByIdAsync(int id);
        Task<SalesOrder?> GetByOrderNumberAsync(string orderNumber);
        Task<bool> ExistsByOrderNumberAsync(string orderNumber, int? excludeSalesOrderId = null);
        Task AddAsync(SalesOrder salesOrder);
        void Update(SalesOrder salesOrder);
        Task<bool> ExistsByIdAsync(int id);
    }
}
