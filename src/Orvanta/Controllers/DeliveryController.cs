
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Orvanta.Data;
using Orvanta.Models;
using Orvanta.Models.Enums;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Deliveries;

namespace Orvanta.Controllers
{
    [Authorize]
    public class DeliveryController : Controller
    {
        private readonly IDeliveryService _deliveryService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public DeliveryController(
            IDeliveryService deliveryService,
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _deliveryService = deliveryService;
            _userManager = userManager;
            _context = context;
        }

        // ==============================
        // Index
        // ==============================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee")]
        public async Task<IActionResult> Index(DeliveryIndexViewModel model)
        {
            var result = await _deliveryService.GetAllAsync(model);

            return View(result);
        }

        // ==============================
        // Details
        // ==============================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Accountant,WarehouseEmployee,Driver")]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                var delivery = await _deliveryService.GetByIdAsync(id, userId);

                if (delivery == null)
                {
                    TempData["Error"] = "Delivery was not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(delivery);
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to view this delivery.";

                return RedirectToAction(nameof(Index));
            }
        }

        // ==============================
        // Create - GET
        // ==============================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Create(int? salesOrderId)
        {
            var model = new DeliveryCreateViewModel
            {
                SalesOrderId = salesOrderId ?? 0,
                DeliveryDate = DateTime.Today
            };

            var orders = await _context.SalesOrders
                    .AsNoTracking()
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderNumber,
                        o.Status
                    })
                    .ToListAsync();

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"Order: {order.OrderNumber} | Status: {order.Status} | Numeric: {(int)order.Status}"
                );
            }

            await LoadCreateDropdownsAsync(model);

            if (salesOrderId.HasValue)
            {
                var order = await _context.SalesOrders
                    .AsNoTracking()
                    .Include(o => o.Customer)
                    .FirstOrDefaultAsync(o => o.Id == salesOrderId.Value);

                if (order != null)
                {
                    model.OrderNumber = order.OrderNumber;
                    model.CustomerName = order.Customer.Name;
                }
            }

            return View(model);
        }

        // ==============================
        // Create - POST
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Create(DeliveryCreateViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                await LoadCreateDropdownsAsync(model);
                return View(model);
            }

            try
            {
                var deliveryId = await _deliveryService.CreateAsync(
                    model,
                    userId);

                TempData["Success"] =
                    "Delivery created successfully.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = deliveryId });
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to create a delivery.";
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            await LoadCreateDropdownsAsync(model);

            return View(model);
        }

        // ==============================
        // Edit - GET
        // ==============================

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                var delivery = await _deliveryService.GetByIdAsync(
                    id,
                    userId);

                if (delivery == null)
                {
                    TempData["Error"] = "Delivery was not found.";
                    return RedirectToAction(nameof(Index));
                }

                if (!delivery.CanEdit)
                {
                    TempData["Error"] =
                        "This delivery can no longer be edited.";

                    return RedirectToAction(
                        nameof(Details),
                        new { id });
                }

                var model = new DeliveryEditViewModel
                {
                    Id = delivery.Id,
                    WarehouseId = delivery.WarehouseId,
                    DriverId = delivery.DriverId,
                    DeliveryDate = delivery.DeliveryDate,
                    Notes = delivery.Notes,
                    DeliveryNumber = delivery.DeliveryNumber,
                    OrderNumber = delivery.OrderNumber,
                    CustomerName = delivery.CustomerName,

                    Items = delivery.Items.Select(item =>
                        new DeliveryItemEditViewModel
                        {
                            Id = item.Id,
                            SalesOrderItemId = item.SalesOrderItemId,
                            ProductId = item.ProductId,
                            ProductName = item.ProductName,
                            SKU = item.SKU,
                            OrderedQuantity = item.OrderedQuantity,
                            PreviouslyAllocatedQuantity =
                                item.PreviouslyAllocatedQuantity,
                            RemainingQuantity =
                                item.OrderedQuantity -
                                item.PreviouslyAllocatedQuantity,
                            Quantity = item.Quantity
                        }).ToList()
                };

                await LoadEditDropdownsAsync(model);

                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to edit this delivery.";

                return RedirectToAction(nameof(Index));
            }
        }

        // ==============================
        // Edit - POST
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Edit(DeliveryEditViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                await LoadEditDropdownsAsync(model);
                return View(model);
            }

            try
            {
                var updated = await _deliveryService.UpdateAsync(
                    model,
                    userId);

                if (!updated)
                {
                    TempData["Error"] =
                        "Delivery could not be updated.";

                    return RedirectToAction(
                        nameof(Details),
                        new { id = model.Id });
                }

                TempData["Success"] =
                    "Delivery updated successfully.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = model.Id });
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to edit this delivery.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }

            await LoadEditDropdownsAsync(model);

            return View(model);
        }

        // ==============================
        // Assign Driver
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Assign(int id, int driverId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                var result = await _deliveryService.AssignAsync(
                    id,
                    driverId,
                    userId);

                TempData[result ? "Success" : "Error"] = result
                    ? "Driver assigned successfully."
                    : "Driver could not be assigned.";
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to assign a driver.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==============================
        // Pickup
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee,Driver")]
        public async Task<IActionResult> Pickup(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                var result = await _deliveryService.PickupAsync(
                    id,
                    userId);

                TempData[result ? "Success" : "Error"] = result
                    ? "Delivery picked up successfully."
                    : "Delivery pickup failed.";
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to perform this action.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==============================
        // Start Transit
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee,Driver")]
        public async Task<IActionResult> StartTransit(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                var result = await _deliveryService.StartTransitAsync(
                    id,
                    userId);

                TempData[result ? "Success" : "Error"] = result
                    ? "Delivery is now in transit."
                    : "Could not start delivery transit.";
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to perform this action.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==============================
        // Mark Delivered
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee,Driver")]
        public async Task<IActionResult> MarkDelivered(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            try
            {
                var result = await _deliveryService.MarkDeliveredAsync(
                    id,
                    userId);

                TempData[result ? "Success" : "Error"] = result
                    ? "Delivery marked as delivered successfully."
                    : "Could not complete this delivery.";
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to perform this action.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==============================
        // Mark Failed
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee,Driver")]
        public async Task<IActionResult> MarkFailed(int id, string reason)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["Error"] =
                    "Please provide a reason for the failed delivery.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            try
            {
                var result = await _deliveryService.MarkFailedAsync(
                    id,
                    userId,
                    reason);

                TempData[result ? "Success" : "Error"] = result
                    ? "Delivery marked as failed."
                    : "Could not mark this delivery as failed.";
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to perform this action.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==============================
        // Cancel
        // ==============================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> Cancel(int id, string reason)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["Error"] =
                    "Please provide a cancellation reason.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            try
            {
                var result = await _deliveryService.CancelAsync(
                    id,
                    userId,
                    reason);

                TempData[result ? "Success" : "Error"] = result
                    ? "Delivery cancelled successfully."
                    : "Delivery could not be cancelled.";
            }
            catch (UnauthorizedAccessException)
            {
                TempData["Error"] =
                    "You are not authorized to cancel this delivery.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==============================
        // Dropdown Helpers
        // ==============================

        private async Task<List<SelectListItem>> GetDriverOptionsAsync(
            int? selectedDriverId = null)
        {
            var today = DateTime.UtcNow.Date;

            return await _context.Drivers
                .AsNoTracking()
                .Where(d =>
                    d.User != null &&
                    d.User.IsActive &&
                    (!d.LicenseExpiryDate.HasValue ||
                     d.LicenseExpiryDate.Value >= today))
                .OrderBy(d => d.User.FullName)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.User.FullName,
                    Selected = d.Id == selectedDriverId
                })
                .ToListAsync();
        }

        private async Task LoadCreateDropdownsAsync(
            DeliveryCreateViewModel model)
        {
            model.Warehouses = new SelectList(
                await _context.Warehouses
                    .AsNoTracking()
                    .Where(w => w.IsActive)
                    .OrderBy(w => w.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                model.WarehouseId);

            model.Drivers = await GetDriverOptionsAsync(
                model.DriverId);

            model.SalesOrders = new SelectList(
                await _context.SalesOrders
                    .AsNoTracking()
                    .Include(o => o.Customer)
                    .Where(o =>
                        o.Status == SalesOrderStatus.Approved ||
                        o.Status == SalesOrderStatus.Processing ||
                        o.Status == SalesOrderStatus.PartiallyDelivered)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToListAsync(),
                "Id",
                "OrderNumber",
                model.SalesOrderId);
        }

        private async Task LoadEditDropdownsAsync(
            DeliveryEditViewModel model)
        {
            model.Warehouses = new SelectList(
                await _context.Warehouses
                    .AsNoTracking()
                    .Where(w => w.IsActive)
                    .OrderBy(w => w.Name)
                    .ToListAsync(),
                "Id",
                "Name",
                model.WarehouseId);

            model.Drivers = await GetDriverOptionsAsync(
                model.DriverId);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,WarehouseEmployee")]
        public async Task<IActionResult> GetSalesOrderItems(int salesOrderId, int warehouseId)
        {
            if (salesOrderId <= 0 || warehouseId <= 0)
                return BadRequest("Invalid sales order or warehouse.");

            var order = await _context.SalesOrders
                 .AsNoTracking()
                 .Include(o => o.Customer)
                 .Include(o => o.Items)
                     .ThenInclude(i => i.Product)
                 .FirstOrDefaultAsync(o => o.Id == salesOrderId);

            if (order == null)
                return NotFound("Sales order not found.");

            if (order.Status != SalesOrderStatus.Approved &&
                order.Status != SalesOrderStatus.Processing &&
                order.Status != SalesOrderStatus.PartiallyDelivered)
            {
                return BadRequest("This sales order cannot be delivered.");
            }

            var warehouseExists = await _context.Warehouses
                .AnyAsync(w => w.Id == warehouseId && w.IsActive);

            if (!warehouseExists)
                return BadRequest("Invalid warehouse.");

            var itemIds = order.Items.Select(i => i.Id).ToList();

            var allocated = await _context.DeliveryItems
                .AsNoTracking()
                .Where(i =>
                    itemIds.Contains(i.SalesOrderItemId) &&
                    i.Delivery.Status != DeliveryStatus.Cancelled &&
                    i.Delivery.Status != DeliveryStatus.Failed)
                .GroupBy(i => i.SalesOrderItemId)
                .Select(g => new
                {
                    ItemId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToDictionaryAsync(x => x.ItemId, x => x.Quantity);

            var reservations = await _context.SalesOrderReservations
                .AsNoTracking()
                .Where(r =>
                    itemIds.Contains(r.SalesOrderItemId) &&
                    r.InventoryStock.WarehouseId == warehouseId)
                .GroupBy(r => r.SalesOrderItemId)
                .Select(g => new
                {
                    ItemId = g.Key,
                    Quantity = g.Sum(r =>
                        r.QuantityReserved -
                        r.QuantityReleased -
                        r.QuantityDispatched)
                })
                .ToDictionaryAsync(x => x.ItemId, x => x.Quantity);

            var items = order.Items
                .Where(i => i.Product.IsActive)
                .Select(i =>
                {
                    var previouslyAllocated =
                        allocated.GetValueOrDefault(i.Id, 0m);

                    var remaining = Math.Max(
                        0m,
                        i.Quantity - previouslyAllocated);

                    var availableReserved =
                        Math.Max(0m, reservations.GetValueOrDefault(i.Id, 0m));

                    return new
                    {
                        salesOrderItemId = i.Id,
                        productId = i.ProductId,
                        productName = i.Product.Name,
                        sku = i.Product.SKU,
                        unit = i.Product.Unit.ToString(),
                        orderedQuantity = i.Quantity,
                        previouslyAllocatedQuantity = previouslyAllocated,
                        remainingQuantity = remaining,
                        availableReservedQuantity = availableReserved,
                        suggestedQuantity = Math.Min(
                            remaining,
                            availableReserved)
                    };
                })
                .Where(i => i.remainingQuantity > 0)
                .ToList();

            return Json(new
            {
                orderNumber = order.OrderNumber,
                customerName = order.Customer.Name,
                items
            });
        }
    }
}
