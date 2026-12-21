using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Suppliers;


namespace Orvanta.Repositories.Implementations
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly AppDbContext _context;

        public SupplierRepository(AppDbContext context)
        {
            _context = context;
        }

        // Get Filtered Suppliers
        public async Task<PagedResult<Supplier>> GetFilteredAsync(SupplierFilterViewModel filter)
        {
            var query = _context.Suppliers.AsNoTracking().AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var search = filter.SearchTerm.Trim();

                query = query.Where(s => s.Name.Contains(search) || (s.Email != null && s.Email.Contains(search)) ||
                    (s.Phone != null && s.Phone.Contains(search)) || (s.TaxNumber != null && s.TaxNumber.Contains(search)));
            }

            // Status Filter
            if (filter.IsActive.HasValue)
            {
                query = query.Where(s => s.IsActive == filter.IsActive.Value);
            }

            // Total Count Before Pagination
            var totalCount = await query.CountAsync();

            // Pagination Safety
            var pageNumber = Math.Max(filter.PageNumber, 1);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);

            // Sorting + Pagination
            var items = await query.OrderBy(s => s.Name).ThenBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResult<Supplier>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        // Get Supplier By Id
        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        }

        // Check Duplicate Tax Number
        public async Task<bool> ExistsByTaxNumberAsync(string taxNumber, int? excludedSupplierId = null)
        {
            var normalizedTaxNumber = taxNumber.Trim();
            var query = _context.Suppliers.AsNoTracking().Where(s => s.TaxNumber == normalizedTaxNumber);

            if (excludedSupplierId.HasValue)
            {
                query = query.Where(s => s.Id != excludedSupplierId.Value);
            }
            return await query.AnyAsync();
        }

        // Add Supplier
        public async Task AddAsync(Supplier supplier)
        {
            await _context.Suppliers.AddAsync(supplier);
        }

        // Update Supplier
        public void Update(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
        }


        public async Task<SupplierDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _context.Suppliers.AsNoTracking().Where(s => s.Id == id).Select(s => new SupplierDetailsViewModel
            {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Phone = s.Phone,
                    Address = s.Address,
                    TaxNumber = s.TaxNumber,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    TotalPurchaseOrders = s.PurchaseOrders.Count(),
                    TotalPurchaseInvoices = s.PurchaseInvoices.Count(),
                    TotalPayments = s.SupplierPayments.Count()
                }).FirstOrDefaultAsync();
        }

        // Search Active Suppliers For Purchase Order
        public async Task<List<Supplier>> SearchForPurchaseAsync(string term)
        {
            term = term.Trim();

            return await _context.Suppliers
                .AsNoTracking()
                .Where(s =>
                    s.IsActive &&
                    (
                        s.Name.Contains(term) ||
                        (s.Email != null && s.Email.Contains(term)) ||
                        (s.Phone != null && s.Phone.Contains(term)) ||
                        (s.TaxNumber != null && s.TaxNumber.Contains(term))
                    )).OrderBy(s => s.Name)
                .ThenBy(s => s.Id).Take(20).ToListAsync();
        }

        public async Task<IEnumerable<Supplier>> GetAllForDropdownAsync()
        {
            return await _context.Suppliers
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

    }
}
