using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels.Categories;
using Orvanta.ViewModels.Common;

namespace Orvanta.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Category>> GetFilteredAsync(CategoryFilterViewModel filter)

        {
            var pageNumber = Math.Max(1, filter.PageNumber);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);
            IQueryable<Category> query = _context.Categories.AsNoTracking();

            // Search
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.Trim();

                query = query.Where(c => c.Name.Contains(searchTerm) ||
                    (c.Description != null && c.Description.Contains(searchTerm)));
            }

            // Filter by activation status
            if (filter.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == filter.IsActive.Value);
            }

            // Count before pagination
            var totalCount = await query.CountAsync();

            // Sorting
            var isDescending = string.Equals(filter.SortDirection,
                "descending", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Category> orderedQuery = filter.SortBy?.Trim().ToLowerInvariant() switch
            {
                    "createdat" => isDescending
                        ? query.OrderByDescending(c => c.CreatedAt)
                        : query.OrderBy(c => c.CreatedAt),

                    "name" => isDescending
                        ? query.OrderByDescending(c => c.Name)
                        : query.OrderBy(c => c.Name),

                    _ => query.OrderBy(c => c.Name)
                };

            orderedQuery = orderedQuery.ThenBy(c => c.Id);

            // Pagination
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages > 0)
            {
                pageNumber = Math.Min(pageNumber, totalPages);
            }
            else
            {
                pageNumber = 1;
            }

            var categories = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PagedResult<Category>
            {
                Items = categories,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);


        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludedCategoryId = null)
        {
            var normalizedName = name.Trim();

            var query = _context.Categories.AsNoTracking().Where(c => c.Name == normalizedName);

            if (excludedCategoryId.HasValue)
            {
                query = query.Where(c => c.Id != excludedCategoryId.Value);
            }
            return await query.AnyAsync();
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _context.Products.AsNoTracking().AnyAsync(p => p.CategoryId == categoryId);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }
        public async Task<IEnumerable<Category>> GetAllForDropdownAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
