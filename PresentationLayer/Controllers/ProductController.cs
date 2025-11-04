using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PresentationLayer.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 12;
            var allProducts = await _productService.GetAllAsync();

            int totalProducts = allProducts.Count();
            int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            // Fix: if requested page is beyond available pages, redirect to last valid page
            if (page > totalPages && totalPages > 0)
            {
                return RedirectToAction(nameof(Index), new { page = totalPages });
            }

            // Fix: ensure page is at least 1
            if (page < 1)
            {
                return RedirectToAction(nameof(Index), new { page = 1 });
            }

            var products = allProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(products);
        }
        [HttpGet]
        public async Task<IActionResult> Details()
        {
            var products = await _productService.GetAllAsync();

            if (products == null || !products.Any())
            {
                ViewBag.Message = "No products available.";
                return View();
            }

            return View(products);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto productDto)
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", productDto.CategoryId);

            if (!ModelState.IsValid)
                return View(productDto);

            if (productDto.ImageFile == null || productDto.ImageFile.Length == 0)
            {
                ModelState.AddModelError("ImageFile", "Product image is required.");
                return View(productDto);
            }

            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            var fileName = Path.GetFileNameWithoutExtension(productDto.ImageFile.FileName);
            var extension = Path.GetExtension(productDto.ImageFile.FileName);
            var uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploads, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await productDto.ImageFile.CopyToAsync(stream);
            }

            productDto.Photo = $"/images/{uniqueFileName}";

            try
            {
                await _productService.AddAsync(productDto);


                System.IO.File.AppendAllText("wwwroot/debug-log.txt",
                    $"Added: {productDto.Name} | Photo: {productDto.Photo} | Time: {DateTime.UtcNow:O}{Environment.NewLine}");

                TempData["SuccessMessage"] = "✅ Product added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("wwwroot/debug-log.txt",
                    $"ERROR adding product: {productDto.Name} | Photo: {productDto.Photo} | Time: {DateTime.UtcNow:O}{Environment.NewLine}{ex}{Environment.NewLine}");

                ModelState.AddModelError(string.Empty,
                    "An unexpected error occurred while saving the product. Check the server logs.");
                return View(productDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,ProductDto productDto )
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            var categories = await _categoryService.GetAllAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", productDto.CategoryId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return View(productDto);
            }

            var existingProduct = await _productService.GetByIdAsync(productDto.Id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            if (productDto.ImageFile != null && productDto.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                Directory.CreateDirectory(uploadsFolder); 

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(productDto.ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await productDto.ImageFile.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(existingProduct.Photo))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingProduct.Photo.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                productDto.Photo = $"/images/{uniqueFileName}";
            }
            else
            {
                productDto.Photo = existingProduct.Photo;
            }

            await _productService.UpdateAsync(productDto);
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", productDto.CategoryId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteAsync(id);
                TempData["SuccessMessage"] = "Product deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to delete product.";
                System.IO.File.AppendAllText("wwwroot/debug-log.txt",
                    $"ERROR deleting product ID {id}: {ex}{Environment.NewLine}");
            }

            // Check if we came from Details page
            var referer = Request.Headers["Referer"].ToString();
            if (referer.Contains("/Product/Details"))
            {
                return RedirectToAction(nameof(Details));
            }

            // Otherwise redirect to Index
            return RedirectToAction(nameof(Index));
        }
    }
}
