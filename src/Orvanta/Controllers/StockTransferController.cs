
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Inventory;
using System.Security.Claims;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
    public class StockTransferController : Controller
    {
        private readonly IStockTransferService _stockTransferService;

        public StockTransferController(IStockTransferService stockTransferService)
        {
            _stockTransferService = stockTransferService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(StockTransferFilterViewModel filter)
        {
            var result = await _stockTransferService.GetTransfersAsync(filter);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest();

            var transfer = await _stockTransferService.GetDetailsAsync(id);

            if (transfer == null)
                return NotFound();

            return View(transfer);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Create()
        {
            var model = await _stockTransferService.GetCreateFormAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Create(StockTransferCreateViewModel model)

        {
            if (!ModelState.IsValid)
            {
                await PopulateCreateViewModelAsync(model);
                return View(model);
            }

            var userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var transferId = await _stockTransferService.CreateAsync(model, userId);
                TempData["Success"] = "Stock transfer created successfully.";
                return RedirectToAction(nameof(Details), new { id = transferId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateCreateViewModelAsync(model);
                return View(model);
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "The data was modified by another user. Please try again.");
                await PopulateCreateViewModelAsync(model);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Submit(int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                var result = await _stockTransferService.SubmitAsync(id);

                if (!result)
                {
                    TempData["Error"] = "Unable to submit this transfer. Please check its current status.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                TempData["Success"] = "Stock transfer submitted for approval successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            if (id <= 0)
                return BadRequest();

            var userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var result = await _stockTransferService.ApproveAsync(id, userId);
                if (!result)
                {
                    TempData["Error"] = "Unable to approve this transfer. You may not be authorized to approve it.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["Success"] = "Stock transfer approved successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> StartTransfer(int id)
        {
            if (id <= 0)
                return BadRequest();

            var userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var result = await _stockTransferService.StartTransferAsync(id, userId);
                if (!result)
                {
                    TempData["Error"] = "Unable to start this transfer. Please check its current status.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["Success"] = "Stock transfer started successfully. Source warehouse stock has been updated.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Error"] = "Stock was modified by another operation. Please try again.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> CompleteTransfer(int id)
        {
            if (id <= 0)
                return BadRequest();

            var userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            try
            {
                var result = await _stockTransferService.CompleteTransferAsync(id, userId);
                if (!result)
                {
                    TempData["Error"] = "Unable to complete this transfer. Please check its current status.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["Success"] = "Stock transfer completed successfully. Destination warehouse stock has been updated.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Error"] = "Stock was modified by another operation. Please try again.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Cancel(int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                var result = await _stockTransferService.CancelAsync(id);

                if (!result)
                {
                    TempData["Error"] = "Unable to cancel this transfer. It may have already started or completed.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["Success"] = "Stock transfer cancelled successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private async Task PopulateCreateViewModelAsync(StockTransferCreateViewModel model)

        {
            var form = await _stockTransferService.GetCreateFormAsync();
            model.Warehouses = form.Warehouses;
            model.Products = form.Products;
        }
    }
}
