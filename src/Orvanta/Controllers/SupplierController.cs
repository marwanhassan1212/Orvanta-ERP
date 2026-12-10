
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Suppliers;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class SupplierController : Controller
    {
        private readonly ISupplierService _supplierService;
        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // GET: Supplier
        public async Task<IActionResult> Index(SupplierFilterViewModel filter)
        {
            var result = await _supplierService.GetAllAsync(filter);
            return View(result);
        }

        // GET: Supplier/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest();

            var supplier = await _supplierService.GetDetailsAsync(id);

            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        // GET: Supplier/Create
        public IActionResult Create()
        {
            return View(new SupplierCreateViewModel());
        }

        // POST: Supplier/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await _supplierService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.TaxNumber), error);
                return View(model);
            }

            TempData["Success"] = "Supplier created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Supplier/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest();

            var supplier = await _supplierService.GetByIdAsync(id);

            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        // POST: Supplier/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, SupplierUpdateViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var error = await _supplierService.UpdateAsync(model);

            if (error == "Supplier not found.")
                return NotFound();

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.TaxNumber), error);
                return View(model);
            }

            TempData["Success"] = "Supplier updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Supplier/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _supplierService.ChangeStatusAsync(id, true);

            if (!result)
                return NotFound();

            TempData["Success"] = "Supplier activated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Supplier/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _supplierService.ChangeStatusAsync(id, false);

            if (!result)
                return NotFound();

            TempData["Success"] = "Supplier deactivated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
