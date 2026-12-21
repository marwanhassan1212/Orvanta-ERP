
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant")]
    public class PurchaseInvoiceController : Controller
    {
        private readonly IPurchaseInvoiceService _purchaseInvoiceService;
        public PurchaseInvoiceController(IPurchaseInvoiceService purchaseInvoiceService)
        {
            _purchaseInvoiceService = purchaseInvoiceService;
        }

        // =========================================
        // INDEX
        // =========================================

        public async Task<IActionResult> Index(PurchaseInvoiceIndexViewModel model)
        {
            var result = await _purchaseInvoiceService.GetAllAsync(model);

            return View(result);
        }

        // =========================================
        // DETAILS
        // =========================================

        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _purchaseInvoiceService.GetDetailsAsync(id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        // =========================================
        // CREATE - GET
        // =========================================

        [Authorize(Roles = "Admin,Manager,Accountant")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await _purchaseInvoiceService.GetCreateViewModelAsync();
            return View(model);
        }

        // =========================================
        // CREATE - POST
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseInvoiceCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.GoodsReceipts = (await _purchaseInvoiceService.GetCreateViewModelAsync()).GoodsReceipts;
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _purchaseInvoiceService.CreateAsync(model, userId);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);

                model.GoodsReceipts = (await _purchaseInvoiceService.GetCreateViewModelAsync())
                    .GoodsReceipts;

                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // GET GOODS RECEIPT ITEMS - AJAX
        // =========================================

        [HttpGet]
        public async Task<IActionResult> GetGoodsReceiptItems(int goodsReceiptId)
        {
            if (goodsReceiptId <= 0)
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid goods receipt."
                });

            var items = await _purchaseInvoiceService.GetGoodsReceiptItemsAsync(goodsReceiptId);
            return Json(items);
        }

        // =========================================
        // SUBMIT
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var result = await _purchaseInvoiceService.SubmitAsync(id, userId);

            if (result.Success)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        // =========================================
        // APPROVE
        // =========================================

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var result = await _purchaseInvoiceService.ApproveAsync(id, userId, isAdmin);

            if (result.Success)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        // =========================================
        // REJECT
        // =========================================

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(PurchaseInvoiceRejectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide a valid rejection reason.";
                return RedirectToAction(
                    nameof(Details),
                    new { id = model.PurchaseInvoiceId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var result = await _purchaseInvoiceService.RejectAsync(model, userId, isAdmin);

            if (result.Success)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id = model.PurchaseInvoiceId });
        }

        // =========================================
        // POST INVOICE
        // =========================================

        [Authorize(Roles = "Admin,Accountant")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Post(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var result = await _purchaseInvoiceService.PostAsync(id, userId, isAdmin);

            if (result.Success)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        // =========================================
        // CANCEL
        // =========================================

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            var result = await _purchaseInvoiceService.CancelAsync(id, userId, isAdmin);

            if (result.Success)
                TempData["SuccessMessage"] = result.Message;
            else
                TempData["ErrorMessage"] = result.Message;

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Print(int id)
        {
            var invoice = await _purchaseInvoiceService.GetDetailsAsync(id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }
    }
}
