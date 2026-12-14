
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IStockTransferItemRepository
    {
        Task<IEnumerable<StockTransferItem>> GetByTransferIdAsync(int transferId);
        Task<StockTransferItem?> GetByIdAsync(int id);
        Task AddAsync(StockTransferItem item); 
        Task AddRangeAsync(IEnumerable<StockTransferItem> items);
    }
}
