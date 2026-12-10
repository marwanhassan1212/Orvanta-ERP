
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(
            IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: Employee
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, bool? isActive, int page = 1)
        {
            var model = await _employeeService.GetAllAsync(searchTerm, isActive, page);
            return View(model);
        }

        // GET: Employee/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = EmployeeRoles.AllowedRoles;
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateEmployeeViewModel model)
        {
            ViewBag.Roles = EmployeeRoles.AllowedRoles;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _employeeService.CreateAsync(model);
            if (!result.Succeeded)
            {
                AddIdentityErrors(result);
                return View(model);
            }

            TempData["Success"] = "Employee created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var model = await _employeeService.GetForEditAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            ViewBag.Roles = EmployeeRoles.AllowedRoles;
            return View(model);
        }

        // POST: Employee/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditEmployeeViewModel model)
        {
            ViewBag.Roles = EmployeeRoles.AllowedRoles;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Forbid();
            }

            var result = await _employeeService.UpdateAsync(model, currentUserId);
            if (result == null)
            {
                return NotFound();
            }

            if (!result.Succeeded)
            {
                AddIdentityErrors(result);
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
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Forbid();
            }

            var result = await _employeeService.SetActiveAsync(id, isActive, currentUserId);
            if (result == null)
            {
                return NotFound();
            }

            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = isActive ? "Employee activated successfully." : "Employee deactivated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Add Identity Errors To ModelState
        private void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
}
