using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels.Common;
using Orvanta.ViewModels.Customers;

namespace Orvanta.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Customer>> GetFilteredAsync(CustomerFilterViewModel filter)

        {
            var pageNumber = Math.Max(1, filter.PageNumber);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);

            IQueryable<Customer> query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var search = filter.SearchTerm.Trim();

                query = query.Where(c => c.Name.Contains(search) || (c.Phone != null && c.Phone.Contains(search)) ||
                    (c.Email != null && c.Email.Contains(search)));
            }

            if (filter.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == filter.IsActive.Value);
            }

            var totalCount = await query.CountAsync();
            var descending = string.Equals(filter.SortDirection, "descending", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Customer> orderedQuery = filter.SortBy?.ToLowerInvariant() switch
            {
                "createdat" => descending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
                "name" => descending ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
                _ => query.OrderBy(c => c.Name)
            };

            orderedQuery = orderedQuery.ThenBy(c => c.Id);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);


            pageNumber = totalPages == 0 ? 1 : Math.Min(pageNumber, totalPages);
            var customers = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ToListAsync();
            return new PagedResult<Customer>
            {
                Items = customers,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);


        }

        public async Task<bool> ExistsByTaxNumberAsync(string taxNumber, int? excludedCustomerId = null)
        {
            var query = _context.Customers.AsNoTracking().Where(c => c.TaxNumber == taxNumber.Trim());
            if (excludedCustomerId.HasValue)
            {
                query = query.Where(c => c.Id != excludedCustomerId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        public void Update(Customer customer)
        {
            _context.Customers.Update(customer);
        }

        public async Task<CustomerDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _context.Customers.AsNoTracking().Where(c => c.Id == id)
                .Select(c => new CustomerDetailsViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    Address = c.Address,
                    TaxNumber = c.TaxNumber,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    TotalSalesOrders = c.SalesOrders.Count(),
                    TotalSalesInvoices = c.SalesInvoices.Count(),
                    TotalCollections = c.CustomerCollections.Count()
                }).FirstOrDefaultAsync();

        }
    }
}
