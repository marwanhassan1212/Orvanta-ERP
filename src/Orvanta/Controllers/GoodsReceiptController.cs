
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Purchasing;
using System.Security.Claims;

namespace Orvanta.Controllers
{
    [Authorize]
    public class GoodsReceiptController : Controller
    {
        private readonly IGoodsReceiptService _goodsReceiptService;

        public GoodsReceiptController(
            IGoodsReceiptService goodsReceiptService)
        {
            _goodsReceiptService = goodsReceiptService;
        }

        // Goods Receipts List
        [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
        public async Task<IActionResult> Index(
            GoodsReceiptIndexViewModel model)
        {
            var result = await _goodsReceiptService.GetAllAsync(model);

            return View(result);
        }

        // Goods Receipt Details
        [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
        public async Task<IActionResult> Details(int id)
        {
            var result = await _goodsReceiptService.GetDetailsAsync(id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // Create Goods Receipt - GET
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Create()
        {
            var model = await _goodsReceiptService.GetCreateViewModelAsync();

            return View(model);
        }

        // Get Purchase Order Items
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> GetPurchaseOrderItems(
            int purchaseOrderId)
        {
            if (purchaseOrderId <= 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid Purchase Order."
                });
            }

            var items = await _goodsReceiptService
                .GetPurchaseOrderItemsAsync(purchaseOrderId);

            return Json(items);
        }

        // Create Goods Receipt - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Create(
            GoodsReceiptCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model = await ReloadCreateDropdownsAsync(model);

                return View(model);
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var result = await _goodsReceiptService.CreateAsync(
                model,
                userId);

            if (!result.Success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.Message);

                model = await ReloadCreateDropdownsAsync(model);

                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // Approve Goods Receipt
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            if (id <= 0)
                return BadRequest();

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var isAdmin = User.IsInRole("Admin");

            var result = await _goodsReceiptService.ApproveAsync(
                id,
                userId,
                isAdmin);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // Reject Goods Receipt
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Reject(
            GoodsReceiptRejectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Please provide a valid rejection reason.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.GoodsReceiptId });
            }

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var isAdmin = User.IsInRole("Admin");

            var result = await _goodsReceiptService.RejectAsync(
                model,
                userId,
                isAdmin);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.GoodsReceiptId });
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(
                nameof(Details),
                new { id = model.GoodsReceiptId });
        }

        // Reload dropdowns when validation fails
        private async Task<GoodsReceiptCreateViewModel>
            ReloadCreateDropdownsAsync(
                GoodsReceiptCreateViewModel model)
        {
            var dropdowns =
                await _goodsReceiptService.GetCreateViewModelAsync();

            model.PurchaseOrders = dropdowns.PurchaseOrders;
            model.Warehouses = dropdowns.Warehouses;

            return model;
        }
    }
}
