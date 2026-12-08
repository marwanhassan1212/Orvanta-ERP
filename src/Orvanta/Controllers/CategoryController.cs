
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.Categories;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: Categories
        public async Task<IActionResult> Index(CategoryFilterViewModel filter)
        {
            var model = await _categoryService.GetAllAsync(filter);
            return View(model);
        }

        // GET: Categories/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await _categoryService.GetDetailsAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // GET: Categories/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoryCreateViewModel());
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await _categoryService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Name), error);
                return View(model);
            }

            TempData["Success"] = "Category created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Categories/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _categoryService.GetByIdAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: Categories/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryUpdateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var error = await _categoryService.UpdateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Name), error);
                return View(model);
            }

            TempData["Success"] = "Category updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Categories/Activate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _categoryService.ChangeStatusAsync(id, true);

            if (!result)
                return NotFound();

            TempData["Success"] = "Category activated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Categories/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _categoryService.ChangeStatusAsync(id, false);

            if (!result)
                return NotFound();

            TempData["Success"] = "Category deactivated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
