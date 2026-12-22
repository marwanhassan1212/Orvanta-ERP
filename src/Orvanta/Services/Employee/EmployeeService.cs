
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Repositories.Interfaces;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels;

namespace Orvanta.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        private const int PageSize = 10;

        public EmployeeService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // Get Employees
        public async Task<EmployeeListViewModel> GetAllAsync(string? searchTerm, bool? isActive, int page)
        {
            return await _unitOfWork.Employees.GetPagedAsync(searchTerm, isActive, page, PageSize);
        }

        // Get Employee For Edit
        public async Task<EditEmployeeViewModel?> GetForEditAsync(string id)
        {
            var employee = await _userManager.FindByIdAsync(id);
            if (employee == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(employee);

            return new EditEmployeeViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                PhoneNumber = employee.PhoneNumber,
                Role = roles.FirstOrDefault() ?? string.Empty
            };
        }

        // Create Employee
        public async Task<IdentityResult> CreateAsync(CreateEmployeeViewModel model)
        {
            var roleName = model.Role.Trim();

            if (!EmployeeRoles.AllowedRoles.Contains(roleName))
                return Failed("InvalidRole", "Invalid employee role.");

            if (!await _roleManager.RoleExistsAsync(roleName))
                return Failed("RoleNotFound", "Selected role does not exist.");

            var email = model.Email.Trim();

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
                return Failed("DuplicateEmail", "An employee with this email already exists.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var employee = new ApplicationUser
            {
                FullName = model.FullName.Trim(),
                UserName = email,
                Email = email,
                PhoneNumber = NormalizeOptional(model.PhoneNumber),
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(employee, model.Password);

            if (!createResult.Succeeded)
                return createResult;

            var roleResult = await _userManager.AddToRoleAsync(employee, roleName);

            if (!roleResult.Succeeded)
                return roleResult;

            // Create Driver profile automatically
            if (roleName == "Driver")
            {
                await EnsureDriverProfileAsync(employee.Id);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return IdentityResult.Success;
        }


        // Update Employee
        public async Task<IdentityResult?> UpdateAsync(
            EditEmployeeViewModel model,
            string currentUserId)
        {
            var employee = await _userManager.FindByIdAsync(model.Id);

            if (employee == null)
                return null;

            var newRole = model.Role.Trim();

            if (!EmployeeRoles.AllowedRoles.Contains(newRole))
                return Failed("InvalidRole", "Invalid employee role.");

            if (!await _roleManager.RoleExistsAsync(newRole))
                return Failed("RoleNotFound", "Selected role does not exist.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var currentRoles = await _userManager.GetRolesAsync(employee);

            // Prevent removing your own Admin role
            if (employee.Id == currentUserId &&
                currentRoles.Contains("Admin") &&
                newRole != "Admin")
            {
                return Failed("SelfDemotion", "You cannot remove your own Admin role.");
            }

            // Prevent demoting the last active Admin
            if (employee.IsActive &&
                currentRoles.Contains("Admin") &&
                newRole != "Admin")
            {
                var activeAdmins = await GetActiveAdminCountAsync();

                if (activeAdmins <= 1)
                    return Failed("LastAdmin", "The last active Admin cannot be demoted.");
            }

            var roleChanged =
                currentRoles.Count != 1 ||
                !currentRoles.Contains(newRole);

            if (roleChanged)
            {
                if (currentRoles.Count > 0)
                {
                    var removeResult =
                        await _userManager.RemoveFromRolesAsync(employee, currentRoles);

                    if (!removeResult.Succeeded)
                        return removeResult;
                }

                var addResult = await _userManager.AddToRoleAsync(employee, newRole);

                if (!addResult.Succeeded)
                    return addResult;
            }

            employee.FullName = model.FullName.Trim();
            employee.PhoneNumber = NormalizeOptional(model.PhoneNumber);

            var updateResult = await _userManager.UpdateAsync(employee);

            if (!updateResult.Succeeded)
                return updateResult;

            // Ensure Driver profile exists, even for existing Driver employees
            if (newRole == "Driver")
            {
                await EnsureDriverProfileAsync(employee.Id);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return IdentityResult.Success;
        }


        // Ensure Driver Profile Exists
        private async Task EnsureDriverProfileAsync(string userId)
        {
            var driverExists = await _context.Drivers
                .AnyAsync(d => d.UserId == userId);

            if (driverExists)
                return;

            var driver = new Driver
            {
                UserId = userId,
                LicenseNumber = null,
                LicenseExpiryDate = null
            };

            await _context.Drivers.AddAsync(driver);
        }   

        // Activate / Deactivate Employee
        public async Task<IdentityResult?> SetActiveAsync(string id, bool isActive, string currentUserId)
        {
            var employee = await _userManager.FindByIdAsync(id);
            if (employee == null)
            {
                return null;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (!isActive)
            {
                // Prevent self-deactivation
                if (employee.Id == currentUserId)
                {
                    return Failed("SelfDeactivation", "You cannot deactivate your own account.");
                }

                var roles = await _userManager.GetRolesAsync(employee);


                // Prevent deactivating the last active Admin
                if (employee.IsActive && roles.Contains("Admin"))
                {
                    var activeAdmins = await GetActiveAdminCountAsync();
                    if (activeAdmins <= 1)
                    {
                        return Failed("LastAdmin", "The last active Admin cannot be deactivated.");
                    }
                }
            }

            employee.IsActive = isActive;
            var result = await _userManager.UpdateAsync(employee);
            if (!result.Succeeded)
            {
                return result;
            }

            await transaction.CommitAsync();
            return IdentityResult.Success;
        }

        // Count Active Admins
        private async Task<int> GetActiveAdminCountAsync()
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return admins.Count(u => u.IsActive);
        }

        // Normalize Optional Fields
        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        // Create Custom Identity Error
        private static IdentityResult Failed(string code, string description)


        {
            return IdentityResult.Failed(new IdentityError
            {
                    Code = code,
                    Description = description
            });
        }
    }
}
