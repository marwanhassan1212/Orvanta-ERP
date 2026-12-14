
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels.Common;

namespace Orvanta.Repositories.Implementations
{
    public class InventoryTransactionRepository : IInventoryTransactionRepository
    {
        private readonly AppDbContext _context;

        public InventoryTransactionRepository(AppDbContext context)
        {
            _context = context;
        }


        // Get inventory transactions with filtering and pagination
         public async Task<PagedResult<InventoryTransaction>> GetFilteredAsync(string? warehouseSearch, string? productSearch,
         InventoryTransactionType? transactionType, DateTime? dateFrom, DateTime? dateTo,
         int pageNumber, int pageSize)

        {
            var query = _context.InventoryTransactions
                .AsNoTracking()
                .Include(t => t.Product)
                .Include(t => t.Warehouse)
                .Include(t => t.CreatedByUser)
                .AsQueryable();

            // Search by Warehouse Name or Code
            if (!string.IsNullOrWhiteSpace(warehouseSearch))
            {
                warehouseSearch = warehouseSearch.Trim();

                query = query.Where(t =>
                    t.Warehouse.Name.Contains(warehouseSearch) ||
                    t.Warehouse.Code.Contains(warehouseSearch));
            }

            // Search by Product Name or SKU
            if (!string.IsNullOrWhiteSpace(productSearch))
            {
                productSearch = productSearch.Trim();

                query = query.Where(t =>
                    t.Product.Name.Contains(productSearch) ||
                    t.Product.SKU.Contains(productSearch));
            }

            // Filter by Transaction Type
            if (transactionType.HasValue)
            {
                query = query.Where(t =>
                    t.TransactionType == transactionType.Value);
            }

            // Filter by Start Date
            if (dateFrom.HasValue)
            {
                query = query.Where(t => t.CreatedAt >= dateFrom.Value);
            }

            // Filter by End Date
            if (dateTo.HasValue)
            {
                query = query.Where(t => t.CreatedAt <= dateTo.Value);
            }

            // Count before pagination
            var totalCount = await query.CountAsync();

            // Validate pagination values
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = pageSize <= 0 ? 10 : Math.Min(pageSize, 100);

            // Apply pagination in database
            var items = await query
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<InventoryTransaction>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }


        // Get inventory transaction by ID
        public async Task<InventoryTransaction?> GetByIdAsync(int id)
        {
            return await _context.InventoryTransactions.AsNoTracking().Include(t => t.Product)
                .Include(t => t.Warehouse).Include(t => t.CreatedByUser)
                .FirstOrDefaultAsync(t => t.Id == id);

        }

        // Add inventory transaction
        public async Task AddAsync(InventoryTransaction transaction)
        {
            await _context.InventoryTransactions.AddAsync(transaction);
        }
    }
}
