
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orvanta.Models;
using Orvanta.ViewModels;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        private static readonly string[] AllowedRoles =
        {
            "Admin",
            "Manager",
            "Accountant",
            "SalesEmployee",
            "WarehouseEmployee",
            "Driver"
        };

        private const int PageSize = 10;
        public EmployeeController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Employee
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, bool? isActive, int page = 1)
        {
            page = Math.Max(1, page);

            var query = _userManager.Users.AsNoTracking();

            // Search by name or email
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();
                query = query.Where(u => u.FullName.Contains(searchTerm) || u.Email!.Contains(searchTerm));
            }

            // Filter by account status
            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            // Count before pagination
            var totalEmployees = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(totalEmployees / (double)PageSize);

            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            var users = await query
                .OrderBy(u => u.FullName)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var employees = new List<EmployeeListItemViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                employees.Add(new EmployeeListItemViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? string.Empty,
                    PhoneNumber = user.PhoneNumber,
                    IsActive = user.IsActive
                });
            }

            var model = new EmployeeListViewModel
            {
                Employees = employees,
                SearchTerm = searchTerm,
                IsActive = isActive,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalEmployees = totalEmployees,
                PageSize = PageSize
            };

            return View(model);
        }

        // GET: Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = AllowedRoles;
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateEmployeeViewModel model)
        {
            ViewBag.Roles = AllowedRoles;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!AllowedRoles.Contains(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Invalid employee role.");
                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Selected role does not exist.");
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(model.Email), "An employee with this email already exists.");
                return View(model);
            }

            var employee = new ApplicationUser
            {
                FullName = model.FullName.Trim(),
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim(),
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(employee, model.Password);
            if (!createResult.Succeeded)
            {
                AddIdentityErrors(createResult);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(employee, model.Role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(employee);
                AddIdentityErrors(roleResult);
                return View(model);
            }

            TempData["Success"] = "Employee created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var employee = await _userManager.FindByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(employee);

            var model = new EditEmployeeViewModel
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Role = roles.FirstOrDefault() ?? string.Empty,
                PhoneNumber = employee.PhoneNumber,
            };

            ViewBag.Roles = AllowedRoles;

            return View(model);
        }

        // POST: Employee/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditEmployeeViewModel model)
        {
            ViewBag.Roles = AllowedRoles;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!AllowedRoles.Contains(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Invalid employee role.");
                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Selected role does not exist.");
                return View(model);
            }

            var employee = await _userManager.FindByIdAsync(model.Id);

            if (employee == null)
            {
                return NotFound();
            }

            var currentRoles = await _userManager.GetRolesAsync(employee);

            // Prevent an Admin from demoting their own account
            var currentUserId = _userManager.GetUserId(User);

            if (employee.Id == currentUserId && currentRoles.Contains("Admin") && model.Role != "Admin")
            {
                ModelState.AddModelError(string.Empty, "You cannot remove your own Admin role.");
                return View(model);
            }

            // Prevent removing the last active Admin
            if (currentRoles.Contains("Admin") &&
                model.Role != "Admin")
            {
                var activeAdmins = await GetActiveAdminCountAsync();

                if (activeAdmins <= 1)
                {
                    ModelState.AddModelError(string.Empty, "The last active Admin cannot be demoted.");
                    return View(model);
                }
            }

            var roleChanged = currentRoles.Count != 1 || !currentRoles.Contains(model.Role);
            if (roleChanged)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(employee, currentRoles);
                if (!removeResult.Succeeded)
                {
                    AddIdentityErrors(removeResult);
                    return View(model);
                }

                var addResult = await _userManager.AddToRoleAsync(employee, model.Role);



                if (!addResult.Succeeded)
                {
                    var restoreResult = await _userManager.AddToRolesAsync(employee, currentRoles);
                    AddIdentityErrors(addResult);

                    if (!restoreResult.Succeeded)
                    {
                        ModelState.AddModelError(string.Empty, "Role restoration failed. Please check this employee's roles.");
                        AddIdentityErrors(restoreResult);
                    }

                    return View(model);
                }
            }

            employee.FullName = model.FullName.Trim();
            employee.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();




            var updateResult = await _userManager.UpdateAsync(employee);

            if (!updateResult.Succeeded)
            {
                if (roleChanged)
                {
                    await _userManager.RemoveFromRoleAsync(employee, model.Role);
                    await _userManager.AddToRolesAsync(employee, currentRoles);
                }
                AddIdentityErrors(updateResult);
                return View(model);
            }

            TempData["Success"] = "Employee updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Employee/SetActive
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(string id, bool isActive)


        {
            var employee = await _userManager.FindByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            if (!isActive)
            {
                var currentUserId = _userManager.GetUserId(User);

                // Prevent self-deactivation
                if (employee.Id == currentUserId)
                {
                    TempData["Error"] = "You cannot deactivate your own account.";
                    return RedirectToAction(nameof(Index));
                }

                var roles = await _userManager.GetRolesAsync(employee);

                // Prevent deactivating the last active Admin
                if (roles.Contains("Admin"))
                {
                    var activeAdmins = await GetActiveAdminCountAsync();

                    if (activeAdmins <= 1)
                    {
                        TempData["Error"] = "The last active Admin cannot be deactivated.";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            employee.IsActive = isActive;

            var result = await _userManager.UpdateAsync(employee);

            if (!result.Succeeded)
            {
                AddIdentityErrors(result);
                TempData["Error"] = "Failed to update employee status.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = isActive ? "Employee activated successfully." : "Employee deactivated successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<int> GetActiveAdminCountAsync()
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return admins.Count(u => u.IsActive);
        }

        private void AddIdentityErrors(
            IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
}
