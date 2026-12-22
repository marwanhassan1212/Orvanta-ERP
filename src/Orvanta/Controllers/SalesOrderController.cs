using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Sales;
using System.Security.Claims;

namespace Orvanta.Controllers
{
    [Authorize]
    public class SalesOrderController : Controller
    {
        private readonly ISalesOrderService _salesOrderService;
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SalesOrderController(ISalesOrderService salesOrderService, AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _salesOrderService = salesOrderService;
            _context = context;
            _userManager = userManager;
        }


        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Index(SalesOrderIndexViewModel model)
        {
            var result = await _salesOrderService.GetAllAsync(model);

            ViewBag.Customers = await _context.Customers.Where(c => c.IsActive).OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            return View(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _salesOrderService.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            return View(order);
        }


        [HttpGet]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> Create()
        {
            var model = new SalesOrderCreateViewModel
            {
                OrderDate = DateTime.Today
            };

            await LoadCreateDropdownsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> Create(SalesOrderCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateDropdownsAsync(model);
                return View(model);
            }

            try
            {
                var userId = GetCurrentUserId();
                var orderId = await _salesOrderService.CreateAsync(model, userId);
                TempData["Success"] = "Sales order created successfully.";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadCreateDropdownsAsync(model);
                return View(model);
            }
        }


        [HttpGet]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _salesOrderService.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            if (order.Status != SalesOrderStatus.Draft)
                return BadRequest("Only draft orders can be edited.");

            var userId = GetCurrentUserId();
            var user = await _userManager.FindByIdAsync(userId);
            var isAdmin = user != null && await _userManager.IsInRoleAsync(user, "Admin");
            var isManager = user != null && await _userManager.IsInRoleAsync(user, "Manager");
            if (order.CreatedByName != user?.UserName && !isAdmin && !isManager)
            {
                return Forbid();
            }

            var model = new SalesOrderEditViewModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                Notes = order.Notes,

                // Service stores item discounts + order discount
                // separately in the original calculation.
                Discount = Math.Max(0, order.Discount - order.Items.Sum(i => i.Discount)),
                Items = order.Items.Select(item => new SalesOrderItemEditViewModel
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    SKU = item.SKU,
                    SellingPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Discount = item.Discount
                }).ToList()
            };

            await LoadEditDropdownsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> Edit(SalesOrderEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadEditDropdownsAsync(model);
                return View(model);
            }

            try
            {
                var userId = GetCurrentUserId();

                var result = await _salesOrderService.UpdateAsync(model, userId);
                if (!result)
                    return NotFound();

                TempData["Success"] = "Sales order updated successfully.";

                return RedirectToAction(nameof(Details), new { id = model.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadEditDropdownsAsync(model);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> Submit(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _salesOrderService.SubmitAsync(id, userId);
                TempData["Success"] = "Sales order submitted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _salesOrderService.ApproveAsync(id, userId);
                TempData["Success"] = "Sales order approved and stock reserved successfully.";

            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _salesOrderService.RejectAsync(id, userId, reason);
                TempData["Success"] = "Sales order rejected successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> Cancel(int id, string reason)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _salesOrderService.CancelAsync(id, userId, reason);
                TempData["Success"] = "Sales order cancelled successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }
        private async Task LoadCreateDropdownsAsync(SalesOrderCreateViewModel model)

        {
            model.Customers = await _context.Customers.Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            model.Products = await _context.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name + " - " + p.SKU
                })
                .ToListAsync();
        }

        private async Task LoadEditDropdownsAsync(
            SalesOrderEditViewModel model)
        {
            model.Customers = await _context.Customers
                .Where(c => c.IsActive || c.Id == model.CustomerId)
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            model.Products = await _context.Products
                .Where(p => p.IsActive ||
                    model.Items.Select(i => i.ProductId).Contains(p.Id))
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name + " - " + p.SKU
                })
                .ToListAsync();
        }

        private string GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException("User is not authenticated.");

            return userId;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> SearchCustomers(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
                return Json(Array.Empty<object>());

            term = term.Trim();

            var customers = await _context.Customers
                .AsNoTracking()
                .Where(c => c.IsActive &&
                    (c.Name.Contains(term) ||
                     (c.Email != null && c.Email.Contains(term)) ||
                     (c.Phone != null && c.Phone.Contains(term))))
                .OrderBy(c => c.Name)
                .Take(10)
                .Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    email = c.Email,
                    phone = c.Phone
                })
                .ToListAsync();

            return Json(customers);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,SalesEmployee")]
        public async Task<IActionResult> SearchProducts(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
                return Json(Array.Empty<object>());

            term = term.Trim();

            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive &&
                    (p.Name.Contains(term) || p.SKU.Contains(term)))
                .OrderBy(p => p.Name)
                .Take(10)
                .Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    sku = p.SKU,
                    sellingPrice = p.SellingPrice
                })
                .ToListAsync();

            return Json(products);
        }
    }
}
