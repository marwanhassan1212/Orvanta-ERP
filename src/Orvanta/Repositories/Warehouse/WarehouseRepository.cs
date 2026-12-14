using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Warehouses;

namespace Orvanta.Repositories.Implementations
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly AppDbContext _context;

        public WarehouseRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get warehouses with filtering and pagination
        public async Task<PagedResult<Warehouse>> GetFilteredAsync(WarehouseFilterViewModel filter)
        {
            var query = _context.Warehouses.AsNoTracking().AsQueryable();

            // Search by Name, Code, and Location
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var search = filter.SearchTerm.Trim();

                query = query.Where(w => w.Name.Contains(search) ||
                    w.Code.Contains(search) || (w.Location != null && w.Location.Contains(search)));
            }

            // Filter by status
            if (filter.IsActive.HasValue)
            {
                query = query.Where(w => w.IsActive == filter.IsActive.Value);
            }

            // Count before pagination
            var totalCount = await query.CountAsync();

            // Validate pagination values
            var pageNumber = Math.Max(filter.PageNumber, 1);
            var pageSize = filter.PageSize <= 0 ? 10 : Math.Min(filter.PageSize, 100);

            // Apply pagination in database
            var items = await query.OrderBy(w => w.Name)
                .ThenBy(w => w.Id).Skip((pageNumber - 1) * pageSize)
                .Take(pageSize).ToListAsync();
               

            return new PagedResult<Warehouse>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        // Get warehouse by ID
        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            return await _context.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id);
        }

        // Check duplicate warehouse code
        public async Task<bool> ExistsByCodeAsync(string code, int? excludedWarehouseId = null)
        {
            var normalizedCode = code.Trim();

            var query = _context.Warehouses.AsNoTracking().Where(w => w.Code == normalizedCode);

            if (excludedWarehouseId.HasValue)
            {
                query = query.Where(w => w.Id != excludedWarehouseId.Value);
            }
            return await query.AnyAsync();
        }

        // Add warehouse
        public async Task AddAsync(Warehouse warehouse)
        {
            await _context.Warehouses.AddAsync(warehouse);
        }

        // Update warehouse
        public void Update(Warehouse warehouse)
        {
            _context.Warehouses.Update(warehouse);
        }


        public async Task<WarehouseDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _context.Warehouses.AsNoTracking()
                .Where(w => w.Id == id).Select(w => new WarehouseDetailsViewModel
                {
                    Id = w.Id,
                    Name = w.Name,
                    Code = w.Code,
                    Location = w.Location,
                    IsActive = w.IsActive,
                    CreatedAt = w.CreatedAt,
                    TotalGoodsReceipts = w.GoodsReceipts.Count(),
                    TotalInventoryStocks = w.InventoryStocks.Count(),
                    TotalInventoryTransactions = w.InventoryTransactions.Count(),
                    TotalSourceTransfers = w.SourceTransfers.Count(),
                    TotalDestinationTransfers = w.DestinationTransfers.Count(),
                    TotalInventoryAdjustments = w.InventoryAdjustments.Count(),
                    TotalDeliveries = w.Deliveries.Count()
                })
                .FirstOrDefaultAsync();
        }

        // Get All Warehouses For Dropdown
        public async Task<List<Warehouse>> GetAllForDropdownAsync()
        {
            return await _context.Warehouses.AsNoTracking().OrderBy(w => w.Name).ToListAsync();
        }

    }
}
