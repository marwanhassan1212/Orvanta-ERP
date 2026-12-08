
using Microsoft.AspNetCore.Mvc;
using Orvanta.Models.ViewModels.Products;
using Orvanta.Services.Interfaces;

namespace Orvanta.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: Product
        public async Task<IActionResult> Index(ProductFilterViewModel filter)
        {
            var model = await _productService.GetAllAsync(filter);

            return View(model);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetDetailsAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: Product/Create
        public async Task<IActionResult> Create()
        {
            var model = await _productService.GetCreateViewModelAsync();

            if (!model.Categories.Any())
            {
                TempData["Error"] = "You must create an active category first.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var createModel = await _productService.GetCreateViewModelAsync();
                model.Categories = createModel.Categories;

                return View(model);
            }

            var error = await _productService.CreateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                var createModel = await _productService.GetCreateViewModelAsync();
                model.Categories = createModel.Categories;

                return View(model);
            }

            TempData["Success"] = "Product created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Product/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var existingProduct = await _productService.GetByIdAsync(model.Id);

                if (existingProduct == null)
                    return NotFound();

                model.Categories = existingProduct.Categories;

                return View(model);
            }

            var error = await _productService.UpdateAsync(model);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                var existingProduct = await _productService.GetByIdAsync(model.Id);

                if (existingProduct == null)
                    return NotFound();

                model.Categories = existingProduct.Categories;

                return View(model);
            }

            TempData["Success"] = "Product updated successfully.";

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _productService.ChangeStatusAsync(id, true);

            if (!result)
                return NotFound();

            TempData["Success"] = "Product activated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Product/Deactivate/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _productService.ChangeStatusAsync(id, false);

            if (!result)
                return NotFound();

            TempData["Success"] = "Product deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }



    }
}
