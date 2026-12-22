
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Sales;
using Orvanta.ViewModels.SalesInvoice;

namespace Orvanta.Controllers
{
    [Authorize]
    public class SalesInvoiceController : Controller
    {
        private readonly ISalesInvoiceService _salesInvoiceService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISalesOrderService _salesOrderService;

        public SalesInvoiceController(
            ISalesInvoiceService salesInvoiceService,
            UserManager<ApplicationUser> userManager,
            ISalesOrderService salesOrderService)
        {
            _salesInvoiceService = salesInvoiceService;
            _userManager = userManager;
            _salesOrderService = salesOrderService;
        }

        // =====================================================
        // INDEX
        // =====================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Index(
            SalesInvoiceIndexViewModel model)
        {
            try
            {
                var result =
                    await _salesInvoiceService.GetAllAsync(model);

                return View(result);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return View(model);
            }
        }

        // =====================================================
        // DETAILS
        // =====================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var invoice =
                    await _salesInvoiceService.GetByIdAsync(id);

                if (invoice == null)
                {
                    TempData["Error"] = "Sales invoice not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(invoice);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================
        // GET SALES ORDER DETAILS FOR INVOICE
        // =====================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> GetSalesOrderDetails(
            int salesOrderId)
        {
            if (salesOrderId <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid sales order."
                });
            }

            var order =
                await _salesOrderService.GetByIdAsync(salesOrderId);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Sales order not found."
                });
            }

            var hasInvoiceableDelivery =
                await _salesInvoiceService
                    .HasInvoiceableDeliveryAsync(salesOrderId);

            if (!hasInvoiceableDelivery)
            {
                return BadRequest(new
                {
                    message =
                        "The sales order must have at least one picked-up delivery before invoicing."
                });
            }

            return Json(new
            {
                orderNumber = order.OrderNumber,
                customerName = order.CustomerName,

                subTotal = order.SubTotal,
                discount = order.Discount,
                taxAmount = order.TaxAmount,
                totalAmount = order.TotalAmount,

                items = order.Items.Select(item => new
                {
                    salesOrderItemId = item.Id,
                    productId = item.ProductId,
                    productName = item.ProductName,
                    sku = item.SKU,
                    quantity = item.Quantity,
                    unitPrice = item.UnitPrice,
                    discount = item.Discount,
                    lineTotal = item.LineTotal
                })
            });
        }

        // =====================================================
        // CREATE - GET
        // =====================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Create()
        {
            var model = new SalesInvoiceCreateViewModel
            {
                InvoiceDate = DateTime.Today
            };

            await LoadInvoiceableSalesOrdersAsync();

            return View(model);
        }

        // =====================================================
        // CREATE - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Create(
            SalesInvoiceCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadInvoiceableSalesOrdersAsync(
                    model.SalesOrderId);

                return View(model);
            }

            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                var invoiceId =
                    await _salesInvoiceService.CreateAsync(
                        model,
                        userId);

                TempData["Success"] =
                    "Sales invoice created successfully.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = invoiceId });
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                await LoadInvoiceableSalesOrdersAsync(
                    model.SalesOrderId);

                return View(model);
            }
        }

        // =====================================================
        // LOAD INVOICEABLE SALES ORDERS
        // =====================================================

        private async Task LoadInvoiceableSalesOrdersAsync(
         int? selectedId = null)
        {
            var eligibleOrders = new List<SalesOrderListViewModel>();

            const int pageSize = 100;
            var pageNumber = 1;

            while (true)
            {
                var model = new SalesOrderIndexViewModel
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                var result = await _salesOrderService.GetAllAsync(model);

                var orders = result.SalesOrders ?? new List<SalesOrderListViewModel>();

                foreach (var order in orders)
                {
                    var hasInvoiceableDelivery =
                        await _salesInvoiceService.HasInvoiceableDeliveryAsync(
                            order.Id);

                    if (hasInvoiceableDelivery)
                    {
                        eligibleOrders.Add(order);
                    }
                }

                if (orders.Count < pageSize)
                    break;

                pageNumber++;
            }

            ViewBag.InvoiceableSalesOrders = new SelectList(
                eligibleOrders,
                "Id",
                "OrderNumber",
                selectedId);
        }

        // =====================================================
        // EDIT - GET
        // =====================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var invoice =
                    await _salesInvoiceService.GetByIdAsync(id);

                if (invoice == null)
                {
                    TempData["Error"] = "Sales invoice not found.";
                    return RedirectToAction(nameof(Index));
                }

                if (invoice.Status != InvoiceStatus.Draft)
                {
                    TempData["Error"] =
                        "Only draft invoices can be modified.";

                    return RedirectToAction(
                        nameof(Details),
                        new { id });
                }

                var model = new SalesInvoiceEditViewModel
                {
                    Id = invoice.Id,
                    InvoiceNumber = invoice.InvoiceNumber,
                    OrderNumber = invoice.OrderNumber,
                    CustomerName = invoice.CustomerName,

                    InvoiceDate = invoice.InvoiceDate,
                    DueDate = invoice.DueDate,

                    Discount = invoice.Discount,
                    SubTotal = invoice.SubTotal,
                    TaxAmount = invoice.TaxAmount,
                    TotalAmount = invoice.TotalAmount,

                    Items = invoice.Items.Select(item =>
                        new SalesInvoiceItemEditViewModel
                        {
                            Id = item.Id,
                            SalesOrderItemId = item.SalesOrderItemId,
                            ProductId = item.ProductId,
                            ProductName = item.ProductName,
                            SKU = item.SKU,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice,
                            Discount = item.Discount,
                            TaxAmount = item.TaxAmount,
                            LineTotal = item.LineTotal
                        }).ToList()
                };

                return View(model);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // =====================================================
        // EDIT - POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Edit(
            SalesInvoiceEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                await _salesInvoiceService.UpdateAsync(
                    model,
                    userId);

                TempData["Success"] =
                    "Sales invoice updated successfully.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                return View(model);
            }
        }

        // =====================================================
        // SUBMIT
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Submit(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                await _salesInvoiceService.SubmitAsync(
                    id,
                    userId);

                TempData["Success"] =
                    "Sales invoice submitted for approval successfully.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================================
        // APPROVE
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Accountant")]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                await _salesInvoiceService.ApproveAsync(
                    id,
                    userId);

                TempData["Success"] =
                    "Sales invoice approved successfully.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================================
        // REJECT
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Accountant")]
        public async Task<IActionResult> Reject(
            int id,
            string reason)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                await _salesInvoiceService.RejectAsync(
                    id,
                    userId,
                    reason);

                TempData["Success"] =
                    "Sales invoice rejected successfully.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================================
        // POST
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Accountant")]
        public async Task<IActionResult> Post(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                await _salesInvoiceService.PostAsync(
                    id,
                    userId);

                TempData["Success"] =
                    "Sales invoice posted successfully.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================================
        // CANCEL
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Cancel(
            int id,
            string reason)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(userId))
                    return Challenge();

                await _salesInvoiceService.CancelAsync(
                    id,
                    userId,
                    reason);

                TempData["Success"] =
                    "Sales invoice cancelled successfully.";
            }
            catch (UnauthorizedAccessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // =====================================================
        // PRINT
        // =====================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,SalesEmployee")]
        public async Task<IActionResult> Print(int id)
        {
            var invoice =
                await _salesInvoiceService.GetByIdAsync(id);

            if (invoice == null)
            {
                TempData["Error"] = "Sales invoice not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(invoice);
        }
    }
}
