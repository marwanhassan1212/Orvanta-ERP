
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
        public async Task<(IEnumerable<Product> Products, int TotalCount)> GetAllAsync(string? searchTerm,
            int? categoryId, bool? isActive, int pageNumber, int pageSize)

        {
            var query = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

            // Search By Name Or SKU
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm) || p.SKU.Contains(searchTerm));
            }

            // Filter By Category
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Filter By Active Status
            if (isActive.HasValue)
            {
                query = query.Where(p => p.IsActive == isActive.Value);
            }

            // Get Total Count Before Pagination
            var totalCount = await query.CountAsync();

            // Apply Pagination
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var products = await query.OrderBy(p => p.Name).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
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
    }
}
