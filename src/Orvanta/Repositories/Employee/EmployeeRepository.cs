
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Repositories.Interfaces;
using Orvanta.ViewModels;

namespace Orvanta.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        private const int MaxPageSize = 100;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeListViewModel> GetPagedAsync(string? searchTerm, bool? isActive, int page, int pageSize)
        {
            // Normalize pagination values
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

            // Base query
            var query = _context.Users.AsNoTracking();

            // Search by FullName or Email
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();
                query = query.Where(u => u.FullName.Contains(searchTerm) || (u.Email != null && u.Email.Contains(searchTerm)));
            }

            // Filter by account status
            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            // Count before pagination
            var totalEmployees = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(totalEmployees / (double)pageSize);


            // Prevent requesting a page outside the available range
            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            // Retrieve employees with their roles
            var employees = await query.OrderBy(u => u.FullName).ThenBy(u => u.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).Select(u => new EmployeeListItemViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? string.Empty,
                    PhoneNumber = u.PhoneNumber,
                    IsActive = u.IsActive,
                    Role = (
                        from userRole in _context.UserRoles
                        join role in _context.Roles
                            on userRole.RoleId equals role.Id
                        where userRole.UserId == u.Id
                        select role.Name
                    ).FirstOrDefault() ?? string.Empty
                })
                .ToListAsync();

            // Return paginated result
            return new EmployeeListViewModel
            {
                Employees = employees,
                SearchTerm = searchTerm,
                IsActive = isActive,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalEmployees = totalEmployees,
                PageSize = pageSize
            };
        }
    }
}
