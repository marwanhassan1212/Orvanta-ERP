
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IDeliveryRepository
    {
        IQueryable<Delivery> GetAll();
        Task<Delivery?> GetByIdAsync(int id);
        Task<Delivery?> GetByIdWithDetailsAsync(int id);
        Task<Delivery?> GetByDeliveryNumberAsync(string deliveryNumber);
        Task<bool> ExistsForSalesOrderAsync(int salesOrderId);
    }
}
