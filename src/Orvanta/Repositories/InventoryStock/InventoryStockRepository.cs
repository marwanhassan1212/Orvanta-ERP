
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels.Common;

namespace Orvanta.Repositories.Implementations
{
    public class InventoryStockRepository : IInventoryStockRepository
    {
        private readonly AppDbContext _context;

        public InventoryStockRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get inventory stocks with filtering and pagination
        public async Task<PagedResult<InventoryStock>> GetFilteredAsync(
            string? searchTerm,
            int? warehouseId,
            int? productId,
            int pageNumber,
            int pageSize)
        {
            var query = _context.InventoryStocks.AsNoTracking()
                .Include(s => s.Product).Include(s => s.Warehouse).AsQueryable();

            // Search by Product or Warehouse name
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(s => s.Product.Name.Contains(searchTerm) || s.Warehouse.Name.Contains(searchTerm));
            }

            // Filter by Warehouse
            if (warehouseId.HasValue)
            {
                query = query.Where(s => s.WarehouseId == warehouseId.Value);
            }

            // Filter by Product
            if (productId.HasValue)
            {
                query = query.Where(s => s.ProductId == productId.Value);
            }

            // Validate pagination values
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100);

            // Count before pagination
            var totalCount = await query.CountAsync();

            // Apply pagination in database
            var items = await query
                .OrderBy(s => s.WarehouseId)
                .ThenBy(s => s.ProductId)
                .ThenBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<InventoryStock>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }


        // Get inventory stock by ID
        public async Task<InventoryStock?> GetByIdAsync(int id)
        {
            return await _context.InventoryStocks.Include(s => s.Warehouse).Include(s => s.Product)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // Get inventory stock by Product and Warehouse
        public async Task<InventoryStock?> GetByProductAndWarehouseAsync(int productId, int warehouseId)
        {
            return await _context.InventoryStocks.FirstOrDefaultAsync(s => s.ProductId == productId && s.WarehouseId == warehouseId);
        }

        // Add inventory stock
        public async Task AddAsync(InventoryStock inventoryStock)
        {
            await _context.InventoryStocks.AddAsync(inventoryStock);
        }

        // Update inventory stock
        public void Update(InventoryStock inventoryStock)
        {
            _context.InventoryStocks.Update(inventoryStock);
        }

        public async Task<List<InventoryStock>> GetAvailableStocksByProductAsync(int productId)
        {
            return await _context.InventoryStocks.Where(s => s.ProductId == productId && s.QuantityOnHand > s.QuantityReserved)
                .OrderByDescending(s => s.QuantityOnHand - s.QuantityReserved).ThenBy(s => s.WarehouseId)
                .ToListAsync();
        }
    }
}
