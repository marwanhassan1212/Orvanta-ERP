
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;

namespace Orvanta.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db)
        {
            _db = db;
        }

        // Get All Products With Filtering And Pagination

        // Get All Products With Filtering And Pagination
        public async Task<(IEnumerable<Product> Products, int TotalCount)> GetAllAsync(
            string? searchTerm,
            int? categoryId,
            bool? isActive,
            decimal? minCostPrice,
            decimal? maxCostPrice,
            decimal? minSellingPrice,
            decimal? maxSellingPrice,
            int pageNumber,
            int pageSize)
        {
            var query = _db.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            // Search By Name Or SKU
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(p =>
                    p.Name.Contains(searchTerm) ||
                    p.SKU.Contains(searchTerm));
            }

            // Filter By Category
            if (categoryId.HasValue)
            {
                query = query.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            // Filter By Active Status
            if (isActive.HasValue)
            {
                query = query.Where(p =>
                    p.IsActive == isActive.Value);
            }

            // Filter By Minimum Cost Price
            if (minCostPrice.HasValue)
            {
                query = query.Where(p =>
                    p.CostPrice >= minCostPrice.Value);
            }

            // Filter By Maximum Cost Price
            if (maxCostPrice.HasValue)
            {
                query = query.Where(p =>
                    p.CostPrice <= maxCostPrice.Value);
            }

            // Filter By Minimum Selling Price
            if (minSellingPrice.HasValue)
            {
                query = query.Where(p =>
                    p.SellingPrice >= minSellingPrice.Value);
            }

            // Filter By Maximum Selling Price
            if (maxSellingPrice.HasValue)
            {
                query = query.Where(p =>
                    p.SellingPrice <= maxSellingPrice.Value);
            }

            // Get Total Count After All Filters
            var totalCount = await query.CountAsync();

            // Apply Pagination
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var products = await query
                .OrderBy(p => p.Name)
                .ThenBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (products, totalCount);
        }


        // Get Product By Id
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _db.Products.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        // Get Product By SKU
        public async Task<Product?> GetBySKUAsync(string sku)
        {
            return await _db.Products.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.SKU == sku);
        }

        // Check SKU Existence
        public async Task<bool> ExistsBySKUAsync(string sku, int? excludeProductId = null)
        {
            var query = _db.Products.AsQueryable();
            if (excludeProductId.HasValue)
            {
                query = query.Where(p => p.Id != excludeProductId.Value);
            }

            return await query.AnyAsync(p => p.SKU == sku);
        }

        // Add Product
        public async Task AddAsync(Product product)
        {
            await _db.Products.AddAsync(product);
        }

        // Update Product
        public void Update(Product product)
        {
            _db.Products.Update(product);
        }

        // Check Product Existence
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _db.Products.AnyAsync(p => p.Id == id);
        }

        // Get All Products For Dropdown
        public async Task<List<Product>> GetAllForDropdownAsync()
        {
            return await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        }
        // Search Active Products For Purchase Order
        public async Task<List<Product>> SearchForPurchaseAsync(string term)
        {
            term = term.Trim();

            return await _db.Products.AsNoTracking()
                .Where(p => p.IsActive && (p.Name.Contains(term) || p.SKU.Contains(term)))
                .OrderBy(p => p.Name).ThenBy(p => p.Id).ToListAsync();

        }
    }
}
