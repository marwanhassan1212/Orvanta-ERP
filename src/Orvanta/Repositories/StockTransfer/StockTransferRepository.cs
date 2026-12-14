
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class StockTransferRepository : IStockTransferRepository
    {
        private readonly AppDbContext _db;

        public StockTransferRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get Stock Transfers With Filtering And Pagination
        public async Task<(IEnumerable<StockTransfer> Transfers, int TotalCount)> GetAllAsync(string? search, int? sourceWarehouseId, int? destinationWarehouseId,
                string? status, DateTime? fromDate, DateTime? toDate, int page, int pageSize)

        {
            var query = _db.StockTransfers
                .AsNoTracking()
                .Include(x => x.SourceWarehouse)
                .Include(x => x.DestinationWarehouse)
                .Include(x => x.CreatedByUser)
                .AsQueryable();

            // Search By Transfer Number
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.TransferNumber.Contains(search));
            }

            // Filter By Source Warehouse
            if (sourceWarehouseId.HasValue)
            {
                query = query.Where(x => x.SourceWarehouseId == sourceWarehouseId.Value);

            }

            // Filter By Destination Warehouse
            if (destinationWarehouseId.HasValue)
            {
                query = query.Where(x => x.DestinationWarehouseId == destinationWarehouseId.Value);

            }

            // Filter By Status
            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<Orvanta.Models.Enums.StockTransferStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(x => x.Status == parsedStatus);
            }

            // Filter By Date Range
            if (fromDate.HasValue)
            {
                query = query.Where(x => x.TransferDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(x => x.TransferDate < toDate.Value.AddDays(1));
            }

            // Total Count Before Pagination
            var totalCount = await query.CountAsync();

            // Pagination
            var transfers = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (transfers, totalCount);
        }

        // Get Stock Transfer By Id
        public async Task<StockTransfer?> GetByIdAsync(int id)
        {
            return await _db.StockTransfers
                .Include(x => x.SourceWarehouse)
                .Include(x => x.DestinationWarehouse)
                .Include(x => x.CreatedByUser)
                .Include(x => x.ApprovedByUser)
                .Include(x => x.Items)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Get Stock Transfer By Transfer Number
        public async Task<StockTransfer?> GetByTransferNumberAsync(string transferNumber)

        {
            return await _db.StockTransfers.FirstOrDefaultAsync(x => x.TransferNumber == transferNumber);
        }

        // Add Stock Transfer
        public async Task AddAsync(StockTransfer transfer)
        {
            await _db.StockTransfers.AddAsync(transfer);
        }

        // Check If Transfer Number Exists
        public async Task<bool> TransferNumberExistsAsync(string transferNumber)
        {
            return await _db.StockTransfers.AnyAsync(x => x.TransferNumber == transferNumber);

        }
    }
}
