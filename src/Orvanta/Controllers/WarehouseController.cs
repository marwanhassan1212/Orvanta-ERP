
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Warehouses;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class WarehouseController : Controller
    {
        private readonly IWarehouseService _warehouseService;
        public WarehouseController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        // GET: Warehouse
        public async Task<IActionResult> Index(WarehouseFilterViewModel filter)
        {
            var result = await _warehouseService.GetAllAsync(filter);

            return View(result);
        }

        // GET: Warehouse/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest();

            var warehouse = await _warehouseService.GetDetailsAsync(id);

            if (warehouse == null)
                return NotFound();

            return View(warehouse);
        }

        // GET: Warehouse/Create
        public IActionResult Create()
        {
            return View(new WarehouseCreateViewModel());
        }

        // POST: Warehouse/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WarehouseCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await _warehouseService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Code), error);
                return View(model);
            }

            TempData["Success"] = "Warehouse created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Warehouse/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest();

            var warehouse = await _warehouseService.GetByIdAsync(id);

            if (warehouse == null)
                return NotFound();

            return View(warehouse);
        }

        // POST: Warehouse/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, WarehouseUpdateViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var error = await _warehouseService.UpdateAsync(model);

            if (error == "Warehouse not found.")
                return NotFound();

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Code), error);
                return View(model);
            }

            TempData["Success"] = "Warehouse updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Warehouse/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _warehouseService.ChangeStatusAsync(id, true);

            if (!result)
                return NotFound();

            TempData["Success"] = "Warehouse activated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Warehouse/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _warehouseService.ChangeStatusAsync(id, false);

            if (!result)
                return NotFound();

            TempData["Success"] = "Warehouse deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
