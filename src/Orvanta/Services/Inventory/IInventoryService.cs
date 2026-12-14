
using Orvanta.ViewModels.Inventory;

namespace Orvanta.Services.Interfaces
{
    public interface IInventoryService
    {
        // Inventory Stock
        Task<InventoryStockIndexViewModel> GetStocksAsync(InventoryStockFilterViewModel filter);
        Task<InventoryStockDetailsViewModel?> GetStockDetailsAsync(int id);

        // Inventory Transactions
        Task<InventoryTransactionIndexViewModel> GetTransactionsAsync(InventoryTransactionFilterViewModel filter);
        Task<InventoryTransactionDetailsViewModel?> GetTransactionDetailsAsync(int id);
    }
}
