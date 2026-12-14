
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Inventory;

namespace Orvanta.Services.Implementations
{
    public class StockTransferService : IStockTransferService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _db;

        public StockTransferService(IUnitOfWork unitOfWork, AppDbContext db)
        {
            _unitOfWork = unitOfWork;
            _db = db;
        }


        public async Task<StockTransferIndexViewModel> GetTransfersAsync(
            StockTransferFilterViewModel filter)
        {
            filter.PageNumber = Math.Max(1, filter.PageNumber);
            filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

            int? sourceWarehouseId = null;
            int? destinationWarehouseId = null;

            var warehouses = await _unitOfWork.Warehouses
                .GetAllForDropdownAsync();

            if (!string.IsNullOrWhiteSpace(filter.SourceWarehouseName))
            {
                var source = warehouses.FirstOrDefault(w =>
                    w.Name.Equals(
                        filter.SourceWarehouseName.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (source == null)
                    return CreateEmptyIndex(filter);

                sourceWarehouseId = source.Id;
            }

            if (!string.IsNullOrWhiteSpace(filter.DestinationWarehouseName))
            {
                var destination = warehouses.FirstOrDefault(w =>
                    w.Name.Equals(
                        filter.DestinationWarehouseName.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (destination == null)
                    return CreateEmptyIndex(filter);

                destinationWarehouseId = destination.Id;
            }

            var result = await _unitOfWork.StockTransfers.GetAllAsync(
                filter.Search,
                sourceWarehouseId,
                destinationWarehouseId,
                filter.Status?.ToString(),
                filter.FromDate,
                filter.ToDate,
                filter.PageNumber,
                filter.PageSize);

            var items = result.Transfers.Select(x =>
                new StockTransferListItemViewModel
                {
                    Id = x.Id,
                    TransferNumber = x.TransferNumber,
                    SourceWarehouseName = x.SourceWarehouse.Name,
                    DestinationWarehouseName = x.DestinationWarehouse.Name,
                    TransferDate = x.TransferDate,
                    Status = x.Status,
                    CreatedByName = x.CreatedByUser.FullName,
                    CreatedAt = x.CreatedAt
                }).ToList();

            return new StockTransferIndexViewModel
            {
                Filters = filter,
                Transfers = new PagedResult<StockTransferListItemViewModel>
                {
                    Items = items,
                    TotalCount = result.TotalCount,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                }
            };
        }

        public async Task<StockTransferDetailsViewModel?> GetDetailsAsync(int id)

        {
            var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(id);

            if (transfer == null)
                return null;

            return new StockTransferDetailsViewModel
            {
                Id = transfer.Id,
                TransferNumber = transfer.TransferNumber,

                SourceWarehouseName = transfer.SourceWarehouse.Name,
                DestinationWarehouseName = transfer.DestinationWarehouse.Name,

                TransferDate = transfer.TransferDate,
                Status = transfer.Status,
                Notes = transfer.Notes,

                CreatedByName = transfer.CreatedByUser.FullName,
                CreatedAt = transfer.CreatedAt,

                ApprovedByName = transfer.ApprovedByUser?.FullName,
                ApprovedAt = transfer.ApprovedAt,

                Items = transfer.Items.Select(x =>
                    new StockTransferDetailsItemViewModel
                    {
                        ProductName = x.Product.Name,
                        SKU = x.Product.SKU,
                        Quantity = x.Quantity
                    }).ToList()
            };
        }

        public async Task<int> CreateAsync(
            StockTransferCreateViewModel model,
            string createdByUserId)
        {
            ValidateCreateModel(model);

            var sourceWarehouse = await _db.Warehouses
                .AnyAsync(w => w.Id == model.SourceWarehouseId);

            var destinationWarehouse = await _db.Warehouses
                .AnyAsync(w => w.Id == model.DestinationWarehouseId);

            if (!sourceWarehouse || !destinationWarehouse)
                throw new InvalidOperationException(
                    "One or more selected warehouses do not exist.");

            if (model.SourceWarehouseId == model.DestinationWarehouseId)
                throw new InvalidOperationException(
                    "Source and destination warehouses must be different.");

            var productIds = model.Items
                .Select(x => x.ProductId)
                .ToList();

            var products = await _db.Products
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .ToDictionaryAsync(p => p.Id);

            if (products.Count != productIds.Distinct().Count())
                throw new InvalidOperationException(
                    "One or more products are invalid, inactive or duplicated.");

            if (!await _db.Users.AnyAsync(u => u.Id == createdByUserId))
                throw new InvalidOperationException(
                    "The current user does not exist.");

            var transfer = new StockTransfer
            {
                TransferNumber = GenerateTransferNumber(),
                SourceWarehouseId = model.SourceWarehouseId,
                DestinationWarehouseId = model.DestinationWarehouseId,
                TransferDate = model.TransferDate,
                Status = StockTransferStatus.Draft,
                Notes = model.Notes?.Trim(),
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.UtcNow,

                Items = model.Items.Select(item =>
                    new StockTransferItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    }).ToList()
            };

            await _unitOfWork.StockTransfers.AddAsync(transfer);

            await _unitOfWork.SaveChangesAsync();

            return transfer.Id;
        }
        public async Task<bool> SubmitAsync(int id)
        {
            var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(id);

            if (transfer == null ||
                transfer.Status != StockTransferStatus.Draft ||
                !transfer.Items.Any())
                return false;

            transfer.Status = StockTransferStatus.Pending;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ApproveAsync(
            int id,
            string approvedByUserId)
        {
            var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(id);

            if (transfer == null ||
                transfer.Status != StockTransferStatus.Pending)
                return false;

            // Creator Cannot Approve Own Transfer
            if (transfer.CreatedByUserId == approvedByUserId)
                return false;

            if (!await _db.Users.AnyAsync(u => u.Id == approvedByUserId))
                return false;

            transfer.Status = StockTransferStatus.Approved;
            transfer.ApprovedByUserId = approvedByUserId;
            transfer.ApprovedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> StartTransferAsync(
            int id,
            string userId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(id);

                if (transfer == null ||
                    transfer.Status != StockTransferStatus.Approved)
                    return false;

                if (!await _db.Users.AnyAsync(u => u.Id == userId))
                    return false;

                foreach (var item in transfer.Items)
                {
                    var stock = await _unitOfWork.InventoryStocks
                        .GetByProductAndWarehouseAsync(
                            item.ProductId,
                            transfer.SourceWarehouseId);

                    if (stock == null)
                        throw new InvalidOperationException(
                            $"No stock record found for product {item.Product.Name}.");

                    var availableQuantity =
                        stock.QuantityOnHand - stock.QuantityReserved;

                    if (availableQuantity < item.Quantity)
                        throw new InvalidOperationException(
                            $"Insufficient available stock for {item.Product.Name}.");

                    stock.QuantityOnHand -= item.Quantity;
                    stock.LastUpdatedAt = DateTime.UtcNow;

                    _unitOfWork.InventoryStocks.Update(stock);

                    await _unitOfWork.InventoryTransactions.AddAsync(
                        new InventoryTransaction
                        {
                            WarehouseId = transfer.SourceWarehouseId,
                            ProductId = item.ProductId,
                            TransactionType = InventoryTransactionType.TransferOut,
                            Quantity = item.Quantity,
                            UnitCost = item.Product.CostPrice,
                            ReferenceType = "StockTransfer",
                            ReferenceId = transfer.Id,
                            Notes = $"Transfer {transfer.TransferNumber} - Outgoing",
                            CreatedByUserId = userId,
                            CreatedAt = DateTime.UtcNow
                        });
                }

                transfer.Status = StockTransferStatus.InTransit;

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CompleteTransferAsync(
            int id,
            string userId)
        {
            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            try
            {
                var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(id);

                if (transfer == null ||
                    transfer.Status != StockTransferStatus.InTransit)
                    return false;

                if (!await _db.Users.AnyAsync(u => u.Id == userId))
                    return false;

                foreach (var item in transfer.Items)
                {
                    var stock = await _unitOfWork.InventoryStocks
                        .GetByProductAndWarehouseAsync(
                            item.ProductId,
                            transfer.DestinationWarehouseId);

                    if (stock == null)
                    {
                        stock = new InventoryStock
                        {
                            WarehouseId = transfer.DestinationWarehouseId,
                            ProductId = item.ProductId,
                            QuantityOnHand = 0,
                            QuantityReserved = 0,
                            LastUpdatedAt = DateTime.UtcNow
                        };

                        await _unitOfWork.InventoryStocks.AddAsync(stock);
                    }

                    stock.QuantityOnHand += item.Quantity;
                    stock.LastUpdatedAt = DateTime.UtcNow;

                    if (stock.Id != 0)
                        _unitOfWork.InventoryStocks.Update(stock);

                    await _unitOfWork.InventoryTransactions.AddAsync(
                        new InventoryTransaction
                        {
                            WarehouseId = transfer.DestinationWarehouseId,
                            ProductId = item.ProductId,
                            TransactionType = InventoryTransactionType.TransferIn,
                            Quantity = item.Quantity,
                            UnitCost = item.Product.CostPrice,
                            ReferenceType = "StockTransfer",
                            ReferenceId = transfer.Id,
                            Notes = $"Transfer {transfer.TransferNumber} - Incoming",
                            CreatedByUserId = userId,
                            CreatedAt = DateTime.UtcNow
                        });
                }

                transfer.Status = StockTransferStatus.Completed;

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CancelAsync(int id)
        {
            var transfer = await _unitOfWork.StockTransfers.GetByIdAsync(id);

            if (transfer == null)
                return false;

            // Cannot Cancel After Stock Has Left The Source
            if (transfer.Status != StockTransferStatus.Draft &&
                transfer.Status != StockTransferStatus.Pending &&
                transfer.Status != StockTransferStatus.Approved)
                return false;

            transfer.Status = StockTransferStatus.Cancelled;

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static void ValidateCreateModel(
            StockTransferCreateViewModel model)
        {
            if (model.Items == null || !model.Items.Any())
                throw new InvalidOperationException(
                    "At least one product is required.");

            if (model.Items.Any(x =>
                x.ProductId <= 0 || x.Quantity <= 0))
                throw new InvalidOperationException(
                    "All products must have valid quantities.");

            if (model.Items.GroupBy(x => x.ProductId)
                .Any(g => g.Count() > 1))
                throw new InvalidOperationException(
                    "Duplicate products are not allowed in the same transfer.");

            if (model.SourceWarehouseId <= 0 ||
                model.DestinationWarehouseId <= 0)
                throw new InvalidOperationException(
                    "Please select valid warehouses.");

            if (model.SourceWarehouseId == model.DestinationWarehouseId)
                throw new InvalidOperationException(
                    "Source and destination warehouses must be different.");
        }


        private static string GenerateTransferNumber()
        {
            var uniquePart = Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
            return $"TRF-{DateTime.UtcNow:yyyyMMdd}-{uniquePart}";
        }


        private static StockTransferIndexViewModel CreateEmptyIndex(
            StockTransferFilterViewModel filter)
        {
            return new StockTransferIndexViewModel
            {
                Filters = filter,
                Transfers = new PagedResult<StockTransferListItemViewModel>
                {
                    Items = new List<StockTransferListItemViewModel>(),
                    TotalCount = 0,
                    PageNumber = filter.PageNumber,
                    PageSize = filter.PageSize
                }
            };
        }

        // Get Create Form Data
        public async Task<StockTransferCreateViewModel> GetCreateFormAsync()
        {
            var warehouses = await _unitOfWork.Warehouses
                .GetAllForDropdownAsync();

            var products = await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Name} ({p.SKU})"
                })
                .ToListAsync();

            return new StockTransferCreateViewModel
            {
                TransferDate = DateTime.Today,

                Warehouses = warehouses
                    .OrderBy(w => w.Name)
                    .Select(w => new SelectListItem
                    {
                        Value = w.Id.ToString(),
                        Text = w.Name
                    })
                    .ToList(),

                Products = products
            };
        }
    }
}
