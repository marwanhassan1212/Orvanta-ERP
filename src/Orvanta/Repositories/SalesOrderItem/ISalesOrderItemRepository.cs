
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface ISalesOrderItemRepository
    {
        Task<List<SalesOrderItem>> GetBySalesOrderIdAsync(int salesOrderId);
        Task<SalesOrderItem?> GetByIdAsync(int id);
        Task AddAsync(SalesOrderItem salesOrderItem);
        void Update(SalesOrderItem salesOrderItem);
        Task<bool> ExistsByIdAsync(int id);
    }
}
