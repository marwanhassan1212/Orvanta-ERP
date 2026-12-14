
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Inventory;

namespace Orvanta.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get inventory stocks with filtering and pagination
        public async Task<InventoryStockIndexViewModel> GetStocksAsync(InventoryStockFilterViewModel filter)
        {
            var result = await _unitOfWork.InventoryStocks.GetFilteredAsync(filter.SearchTerm,
                filter.WarehouseId, filter.ProductId, filter.PageNumber, filter.PageSize);

            var stocks = new PagedResult<InventoryStockListItemViewModel>
            {
                Items = result.Items.Select(s => new InventoryStockListItemViewModel
                {
                    Id = s.Id,
                    WarehouseId = s.WarehouseId,
                    WarehouseName = s.Warehouse.Name,
                    ProductId = s.ProductId,
                    ProductName = s.Product.Name,
                    QuantityOnHand = s.QuantityOnHand,
                    QuantityReserved = s.QuantityReserved,
                    LastUpdatedAt = s.LastUpdatedAt
                }).ToList(),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };

            return new InventoryStockIndexViewModel
            {
                Filter = filter,
                Stocks = stocks
            };
        }

        // Get stock details
        public async Task<InventoryStockDetailsViewModel?> GetStockDetailsAsync(int id)
        {
            var stock = await _unitOfWork.InventoryStocks.GetByIdAsync(id);

            if (stock == null)
                return null;

            return new InventoryStockDetailsViewModel
            {
                Id = stock.Id,
                WarehouseId = stock.WarehouseId,
                WarehouseName = stock.Warehouse.Name,
                ProductId = stock.ProductId,
                ProductName = stock.Product.Name,
                QuantityOnHand = stock.QuantityOnHand,
                QuantityReserved = stock.QuantityReserved,
                LastUpdatedAt = stock.LastUpdatedAt
            };
        }

        // Get inventory transactions with filtering and pagination

        // Get inventory transactions with filtering and pagination
        public async Task<InventoryTransactionIndexViewModel> GetTransactionsAsync(
            InventoryTransactionFilterViewModel filter)
        {
            var result = await _unitOfWork.InventoryTransactions.GetFilteredAsync(filter.WarehouseSearch,
                filter.ProductSearch, filter.TransactionType, filter.DateTo, filter.DateFrom, filter.PageNumber,
                filter.PageSize);

            var transactions = new PagedResult<InventoryTransactionListItemViewModel>
            {
                Items = result.Items.Select(t => new InventoryTransactionListItemViewModel
                {
                    Id = t.Id,
                    WarehouseName = t.Warehouse.Name,
                    ProductName = t.Product.Name,
                    TransactionType = t.TransactionType,
                    Quantity = t.Quantity,
                    UnitCost = t.UnitCost,
                    ReferenceType = t.ReferenceType,
                    ReferenceId = t.ReferenceId,
                    Notes = t.Notes,
                    CreatedByUserName = t.CreatedByUser.UserName ?? string.Empty,
                    CreatedAt = t.CreatedAt
                }).ToList(),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };

            return new InventoryTransactionIndexViewModel
            {
                Filter = filter,
                Transactions = transactions
            };
        }


        // Get transaction details
        public async Task<InventoryTransactionDetailsViewModel?> GetTransactionDetailsAsync(int id)
        {
            var transaction = await _unitOfWork.InventoryTransactions.GetByIdAsync(id);

            if (transaction == null)
                return null;

            return new InventoryTransactionDetailsViewModel
            {
                Id = transaction.Id,
                WarehouseId = transaction.WarehouseId,
                WarehouseName = transaction.Warehouse.Name,
                ProductId = transaction.ProductId,
                ProductName = transaction.Product.Name,
                TransactionType = transaction.TransactionType,
                Quantity = transaction.Quantity,
                UnitCost = transaction.UnitCost,
                ReferenceType = transaction.ReferenceType,
                ReferenceId = transaction.ReferenceId,
                Notes = transaction.Notes,
                CreatedByUserId = transaction.CreatedByUserId,
                CreatedByUserName = transaction.CreatedByUser.UserName ?? string.Empty,
                CreatedAt = transaction.CreatedAt
            };
        }
    }
}
