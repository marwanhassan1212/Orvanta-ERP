
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Purchasing;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager,Accountant")]
    public class PurchaseOrderController : Controller
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public PurchaseOrderController(IPurchaseOrderService purchaseOrderService)

        {
            _purchaseOrderService = purchaseOrderService;
        }

        // GET: PurchaseOrder
        [HttpGet]
        public async Task<IActionResult> Index(PurchaseOrderIndexViewModel model)     
        {
            var result = await _purchaseOrderService.GetAllAsync(model);
            return View(result);
        }

        // GET: PurchaseOrder/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await _purchaseOrderService.GetDetailsAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // GET: PurchaseOrder/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await _purchaseOrderService.GetCreateViewModelAsync();
            return View(model);
        }

        // POST: PurchaseOrder/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrderCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var dropdownModel = await _purchaseOrderService.GetCreateViewModelAsync();
                model.Products = dropdownModel.Products;

                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);


            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var result = await _purchaseOrderService.CreateAsync(model, userId);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create the purchase order. Please check the entered data."
                );

                var dropdownModel = await _purchaseOrderService.GetCreateViewModelAsync();
                model.Products = dropdownModel.Products;

                return View(model);
            }

            TempData["SuccessMessage"] = "Purchase order created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: PurchaseOrder/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _purchaseOrderService.GetEditViewModelAsync(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: PurchaseOrder/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PurchaseOrderEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var dropdownModel = await _purchaseOrderService.GetEditViewModelAsync(model.Id);


                if (dropdownModel == null)
                    return NotFound();

                model.Products = dropdownModel.Products;
                model.Suppliers = dropdownModel.Suppliers;

                return View(model);
            }

            var result = await _purchaseOrderService.UpdateAsync(model);


            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update the purchase order. Please check the entered data."
                );

                var dropdownModel = await _purchaseOrderService.GetEditViewModelAsync(model.Id);


                if (dropdownModel == null)
                    return NotFound();

                model.Products = dropdownModel.Products;
                model.Suppliers = dropdownModel.Suppliers;

                return View(model);
            }
            TempData["SuccessMessage"] = "Purchase order updated successfully.";
            return RedirectToAction(nameof(Details), new { id = model.Id });


        }

        // GET: PurchaseOrder/SearchProducts
        [HttpGet]
        public async Task<IActionResult> SearchProducts(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<object>());

            var products = await _purchaseOrderService.SearchProductsAsync(term);

            return Json(products);
        }

        // GET: PurchaseOrder/SearchSuppliers
        [HttpGet]
        public async Task<IActionResult> SearchSuppliers(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(Array.Empty<PurchaseSupplierSearchViewModel>());

            var suppliers = await _purchaseOrderService.SearchSuppliersAsync(term);

            return Json(suppliers);
        }


        // Submit Purchase Order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var result = await _purchaseOrderService.SubmitAsync(id, userId);

            if (!result)
            {
                TempData["ErrorMessage"] = "Unable to submit this purchase order.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["SuccessMessage"] = "Purchase order submitted for approval successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Approve Purchase Order
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            // Check if current user is Admin
            var isAdmin = User.IsInRole("Admin");

            var result = await _purchaseOrderService.ApproveAsync(
                id,
                userId,
                isAdmin
            );

            if (!result)
            {
                TempData["ErrorMessage"] = "Unable to approve this purchase order. Check its status and your permissions.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["SuccessMessage"] = "Purchase order approved successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Reject Purchase Order
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["ErrorMessage"] = "Please provide a rejection reason.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var result = await _purchaseOrderService.RejectAsync(id, userId, reason
            );

            if (!result)
            {
                TempData["ErrorMessage"] = "Unable to reject this purchase order.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["SuccessMessage"] = "Purchase order rejected successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

    }
}
