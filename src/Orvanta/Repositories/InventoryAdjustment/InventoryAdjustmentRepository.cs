
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class InventoryAdjustmentRepository : IInventoryAdjustmentRepository
    {
        private readonly AppDbContext _db;

        public InventoryAdjustmentRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Adjustments with Filtering and Pagination
        public async Task<(IEnumerable<InventoryAdjustment> Items, int TotalCount)> GetAllAsync(string? search,
            int? warehouseId, AdjustmentStatus? status, DateTime? fromDate, DateTime? toDate,
            int page, int pageSize)
        {
            var query = _db.InventoryAdjustments.AsNoTracking()
                .Include(x => x.Warehouse).Include(x => x.CreatedByUser).Include(x => x.ApprovedByUser)
                .Include(x => x.Items).AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.AdjustmentNumber.Contains(search) || x.Reason.Contains(search));
            }

            // Warehouse Filter
            if (warehouseId.HasValue)
            {
                query = query.Where(x => x.WarehouseId == warehouseId.Value);
            }

            // Status Filter
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            // Date Filters
            if (fromDate.HasValue)
            {
                query = query.Where(x => x.AdjustmentDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(x => x.AdjustmentDate < endDate);
            }

            // Count Before Pagination
            var totalCount = await query.CountAsync();

            // Pagination
            var items = await query.OrderByDescending(x => x.AdjustmentDate)
                .ThenByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }

        // Get Adjustment Details
        public async Task<InventoryAdjustment?> GetByIdAsync(int id)
        {
            return await _db.InventoryAdjustments.Include(x => x.Warehouse)
                .Include(x => x.CreatedByUser).Include(x => x.ApprovedByUser)
                .Include(x => x.Items)
                    .ThenInclude(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
        }

        // Get Adjustment By Number
        public async Task<InventoryAdjustment?> GetByAdjustmentNumberAsync(string adjustmentNumber)
        {
            return await _db.InventoryAdjustments.AsNoTracking()
                .FirstOrDefaultAsync(x => x.AdjustmentNumber == adjustmentNumber);
        }

        // Add New Adjustment
        public async Task AddAsync(InventoryAdjustment adjustment)
        {
            await _db.InventoryAdjustments.AddAsync(adjustment);
        }

        // Check Adjustment Number
        public async Task<bool> AdjustmentNumberExistsAsync(string adjustmentNumber)
        {
            return await _db.InventoryAdjustments.AnyAsync(x => x.AdjustmentNumber == adjustmentNumber);
        }
    }
}
