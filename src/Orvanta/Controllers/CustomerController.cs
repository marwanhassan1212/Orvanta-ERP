
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Customers;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager,SalesEmployee")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: Customers
        public async Task<IActionResult> Index(CustomerFilterViewModel filter)
        {
            var model = await _customerService.GetAllAsync(filter);
            return View(model);
        }

        // GET: Customers/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CustomerCreateViewModel());
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await _customerService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.TaxNumber), error);
                return View(model);
            }

            TempData["Success"] = "Customer created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Customers/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _customerService.GetByIdAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: Customers/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CustomerUpdateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await _customerService.UpdateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.TaxNumber), error);
                return View(model);
            }

            TempData["Success"] = "Customer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Customers/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await _customerService.GetDetailsAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: Customers/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _customerService.ChangeStatusAsync(id, true);

            if (!result)
                return NotFound();

            TempData["Success"] = "Customer activated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Customers/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _customerService.ChangeStatusAsync(id, false);

            if (!result)
                return NotFound();

            TempData["Success"] = "Customer deactivated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
