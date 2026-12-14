
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.ViewModels.Common;

namespace Orvanta.Repositories.Interfaces
{
    public interface IInventoryTransactionRepository
    {
        Task<PagedResult<InventoryTransaction>> GetFilteredAsync(string? warehouseSearch, string? productSearch,
        InventoryTransactionType? transactionType, DateTime? dateFrom,
        DateTime? dateTo, int pageNumber, int pageSize);
        Task<InventoryTransaction?> GetByIdAsync(int id);
        Task AddAsync(InventoryTransaction transaction);
    }
}
