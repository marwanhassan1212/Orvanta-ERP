
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Inventory;
using System.Security.Claims;

namespace Orvanta.Controllers
{
    [Authorize]
    public class InventoryAdjustmentController : Controller
    {
        private readonly IInventoryAdjustmentService _adjustmentService;
        private readonly IInventoryAdjustmentApprovalService _approvalService;

        public InventoryAdjustmentController(
            IInventoryAdjustmentService adjustmentService,
            IInventoryAdjustmentApprovalService approvalService)
        {
            _adjustmentService = adjustmentService;
            _approvalService = approvalService;
        }


        [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
        [HttpGet]
        public async Task<IActionResult> Index(
            [FromQuery] InventoryAdjustmentFilterViewModel filter)
        {
            var model = await _adjustmentService.GetAdjustmentsAsync(filter);

            return View(model);
        }

        [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await _adjustmentService.GetDetailsAsync(id);

            if (model == null)
            {
                TempData["Error"] = "Inventory adjustment was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }


        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await _adjustmentService.GetCreateFormAsync();

            return View(model);
        }


        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            InventoryAdjustmentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var form = await _adjustmentService.GetCreateFormAsync();

                model.Warehouses = form.Warehouses;
                model.Products = form.Products;

                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var adjustmentId = await _adjustmentService.CreateAsync(
                model,
                userId);

            if (adjustmentId <= 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create inventory adjustment. Please check the entered data.");

                var form = await _adjustmentService.GetCreateFormAsync();

                model.Warehouses = form.Warehouses;
                model.Products = form.Products;

                return View(model);
            }

            TempData["Success"] = "Inventory adjustment created successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = adjustmentId });
        }

        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _adjustmentService.GetUpdateFormAsync(id);

            if (model == null)
            {
                TempData["Error"] =
                    "Adjustment was not found or cannot be edited.";

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            InventoryAdjustmentUpdateViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                var form = await _adjustmentService.GetUpdateFormAsync(id);

                if (form == null)
                {
                    TempData["Error"] =
                        "Adjustment was not found or cannot be edited.";

                    return RedirectToAction(nameof(Index));
                }

                model.Warehouses = form.Warehouses;
                model.Products = form.Products;

                return View(model);
            }

            var result = await _adjustmentService.UpdateAsync(id, model);

            if (!result)
            {
                TempData["Error"] =
                    "Unable to update adjustment. It may no longer be editable.";

                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] = "Inventory adjustment updated successfully.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id)
        {
            var result = await _adjustmentService.SubmitAsync(id);

            if (!result)
            {
                TempData["Error"] =
                    "Unable to submit adjustment. Check its current status and items.";

                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] =
                "Inventory adjustment submitted for approval.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Approvals([FromQuery] InventoryAdjustmentFilterViewModel filter)
        {
            var model = await _adjustmentService.GetAdjustmentsAsync(filter);

            return View(model);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var result = await _approvalService.ApproveAsync(id, userId);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(
            int id,
            string rejectionReason)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var result = await _approvalService.RejectAsync(
                id,
                userId,
                rejectionReason);

            if (!result.Success)
            {
                TempData["Error"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }



        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Post(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var result = await _adjustmentService.PostAsync(id, userId);

            if (!result)
            {
                TempData["Error"] =
                    "Unable to post adjustment. Stock may have changed since the physical count.";

                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] =
                "Inventory adjustment posted successfully. Stock quantities have been updated.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
