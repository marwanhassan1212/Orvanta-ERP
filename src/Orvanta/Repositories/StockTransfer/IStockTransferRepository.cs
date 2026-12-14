
using Orvanta.Models;

namespace Orvanta.Repositories.Interfaces
{
    public interface IStockTransferRepository
    {
       
        Task<(IEnumerable<StockTransfer> Transfers, int TotalCount)> GetAllAsync(string? search, int? sourceWarehouseId, int? destinationWarehouseId, string? status, DateTime? fromDate,
                DateTime? toDate, int page, int pageSize);
       
        Task<StockTransfer?> GetByIdAsync(int id);       
        Task<StockTransfer?> GetByTransferNumberAsync(string transferNumber);     
        Task AddAsync(StockTransfer transfer);        
        Task<bool> TransferNumberExistsAsync(string transferNumber);
    }
}
