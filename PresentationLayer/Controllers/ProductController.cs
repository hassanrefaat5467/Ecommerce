using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }
        
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 12;
            var allProducts = await _productService.GetAllAsync();

            // ✅ Apply search filter if search term is provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                allProducts = allProducts.Where(p => 
                    p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (p.CategoryName != null && p.CategoryName.Contains(search, StringComparison.OrdinalIgnoreCase))
                ).ToList();
                
                ViewData["CurrentFilter"] = search;
            }

            int totalProducts = allProducts.Count();
            int totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            // Fix: if requested page is beyond available pages, redirect to last valid page
            if (page > totalPages && totalPages > 0)
            {
                return RedirectToAction(nameof(Index), new { search, page = totalPages });
            }

            // Fix: ensure page is at least 1
            if (page < 1)
            {
                return RedirectToAction(nameof(Index), new { search, page = 1 });
            }

            var products = allProducts
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchQuery = search;

            return View(products);
        }
        
        [AllowAnonymous]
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

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Test()
        {
            return Ok(new { message = "ProductController is working!", timestamp = DateTime.Now });
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult TestForm()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TestPost([FromForm] string testName, [FromForm] IFormFile testFile)
        {
            Console.WriteLine($"TestPost called - Name: {testName}, File: {testFile?.FileName}");
            return Ok(new { 
                message = "POST works!", 
                name = testName, 
                fileName = testFile?.FileName,
                fileSize = testFile?.Length 
            });
        }

        [Authorize(Roles = "Admin,Buyer")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [Authorize(Roles = "Admin,Buyer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto productDto)
        {
            try
            {
                Console.WriteLine("=== CREATE PRODUCT START ===");
                
                // ✅ NEW: Debug incoming request
                Console.WriteLine("=== REQUEST DEBUG ===");
                Console.WriteLine($"Request Content-Type: {Request.ContentType}");
                Console.WriteLine($"Request Has Form: {Request.HasFormContentType}");
                if (Request.HasFormContentType && Request.Form != null)
                {
                    Console.WriteLine($"Form Keys: {string.Join(", ", Request.Form.Keys)}");
                    Console.WriteLine($"Form Files Count: {Request.Form.Files.Count}");
                    foreach (var file in Request.Form.Files)
                    {
                        Console.WriteLine($"  File: {file.Name}, FileName: {file.FileName}, Length: {file.Length}");
                    }
                }
                Console.WriteLine("=== END REQUEST DEBUG ===");
                
                Console.WriteLine($"Step 1: Loading categories...");
                
                var categories = await _categoryService.GetAllAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", productDto.CategoryId);
                
                Console.WriteLine($"Step 2: Checking ModelState... Valid: {ModelState.IsValid}");
                if (!ModelState.IsValid)
                {
                    Console.WriteLine("ModelState is invalid. Errors:");
                    foreach (var key in ModelState.Keys)
                    {
                        var errors = ModelState[key].Errors;
                        if (errors.Any())
                        {
                            foreach (var error in errors)
                            {
                                Console.WriteLine($"  {key}: {error.ErrorMessage}");
                            }
                        }
                    }
                    TempData["ErrorMessage"] = "❌ Please fix validation errors.";
                    return View(productDto);
                }

                Console.WriteLine($"Step 3: Checking image file...");
                Console.WriteLine($"ImageFile is null: {productDto.ImageFile == null}");
                if (productDto.ImageFile != null)
                {
                    Console.WriteLine($"ImageFile Length: {productDto.ImageFile.Length}");
                    Console.WriteLine($"ImageFile FileName: {productDto.ImageFile.FileName}");
                }
                
                if (productDto.ImageFile == null || productDto.ImageFile.Length == 0)
                {
                    Console.WriteLine("ERROR: No image file uploaded");
                    ModelState.AddModelError("ImageFile", "Product image is required.");
                    TempData["ErrorMessage"] = "❌ Product image is required.";
                    return View(productDto);
                }

                Console.WriteLine($"Step 4: Validating file type...");
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(productDto.ImageFile.FileName).ToLowerInvariant();
                Console.WriteLine($"File extension: {extension}");
                
                if (!allowedExtensions.Contains(extension))
                {
                    Console.WriteLine($"ERROR: Invalid file type {extension}");
                    ModelState.AddModelError("ImageFile", "Only image files (.jpg, .jpeg, .png, .gif, .webp) are allowed.");
                    TempData["ErrorMessage"] = "❌ Invalid file type. Only images are allowed.";
                    return View(productDto);
                }

                Console.WriteLine($"Step 5: Validating file size...");
                if (productDto.ImageFile.Length > 15 * 1024 * 1024)
                {
                    Console.WriteLine($"ERROR: File too large ({productDto.ImageFile.Length} bytes)");
                    ModelState.AddModelError("ImageFile", "File size must be less than 15MB.");
                    TempData["ErrorMessage"] = "❌ File size must be less than 15MB.";
                    return View(productDto);
                }

                Console.WriteLine($"Step 6: Creating uploads directory...");
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                Console.WriteLine($"Uploads path: {uploads}");
                
                if (!Directory.Exists(uploads))
                {
                    Console.WriteLine("Creating directory...");
                    Directory.CreateDirectory(uploads);
                }

                Console.WriteLine($"Step 7: Saving file...");
                var fileName = Path.GetFileNameWithoutExtension(productDto.ImageFile.FileName);
                var uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploads, uniqueFileName);
                Console.WriteLine($"File path: {filePath}");

                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await productDto.ImageFile.CopyToAsync(stream);
                    }
                    Console.WriteLine("File saved successfully");
                }
                catch (IOException ioEx)
                {
                    Console.WriteLine($"IO Error saving file: {ioEx.Message}");
                    Console.WriteLine($"Stack trace: {ioEx.StackTrace}");
                    TempData["ErrorMessage"] = "❌ Error saving file. Please try again.";
                    return View(productDto);
                }

                Console.WriteLine($"Step 8: Setting product properties...");
                productDto.Photo = $"/images/{uniqueFileName}";
                productDto.Image = productDto.Photo;
                productDto.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                productDto.CreatedDate = DateTime.Now;
                
                Console.WriteLine($"Product Name: {productDto.Name}");
                Console.WriteLine($"Product Price: {productDto.Price}");
                Console.WriteLine($"Product CategoryId: {productDto.CategoryId}");
                Console.WriteLine($"Product Photo: {productDto.Photo}");
                Console.WriteLine($"Product CreatedByUserId: {productDto.CreatedByUserId}");
                Console.WriteLine($"Product CreatedDate: {productDto.CreatedDate}");

                Console.WriteLine($"Step 9: Saving to database...");
                await _productService.AddAsync(productDto);
                
                Console.WriteLine("=== CREATE PRODUCT SUCCESS ===");
                TempData["SuccessMessage"] = "✅ Product added successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("=== CREATE PRODUCT ERROR ===");
                Console.WriteLine($"ERROR Type: {ex.GetType().Name}");
                Console.WriteLine($"ERROR Message: {ex.Message}");
                Console.WriteLine($"ERROR Source: {ex.Source}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception Type: {ex.InnerException.GetType().Name}");
                    Console.WriteLine($"Inner Exception Message: {ex.InnerException.Message}");
                    Console.WriteLine($"Inner Stack Trace: {ex.InnerException.StackTrace}");
                }

                try
                {
                    var categories = await _categoryService.GetAllAsync();
                    ViewBag.Categories = new SelectList(categories, "Id", "Name", productDto.CategoryId);
                }
                catch (Exception catEx)
                {
                    Console.WriteLine($"Error loading categories: {catEx.Message}");
                }

                TempData["ErrorMessage"] = $"❌ Error: {ex.Message}";
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(productDto);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Buyer")]
        public async Task<IActionResult> Edit(int id, ProductDto productDto)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "❌ Product not found.";
                return RedirectToAction(nameof(Index));
            }

            // ✅ NEW: Check ownership - Buyers can only edit their own products
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("Buyer") && product.CreatedByUserId != currentUserId)
            {
                TempData["ErrorMessage"] = "❌ You don't have permission to edit this product. You can only edit products you created.";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);

            return View(product);
        }
        
        [Authorize(Roles = "Admin,Buyer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllAsync();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", productDto.CategoryId);
                return View(productDto);
            }

            var existingProduct = await _productService.GetByIdAsync(productDto.Id);
            if (existingProduct == null)
            {
                TempData["ErrorMessage"] = "❌ Product not found.";
                return RedirectToAction(nameof(Index));
            }

            // ✅ NEW: Check ownership before updating
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (User.IsInRole("Buyer") && existingProduct.CreatedByUserId != currentUserId)
            {
                TempData["ErrorMessage"] = "❌ You don't have permission to edit this product.";
                return RedirectToAction(nameof(Index));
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

            // ✅ Preserve creator info
            productDto.CreatedByUserId = existingProduct.CreatedByUserId;
            productDto.CreatedDate = existingProduct.CreatedDate;

            await _productService.UpdateAsync(productDto);
            TempData["SuccessMessage"] = "✅ Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Buyer")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _productService.GetByIdAsync(id);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "❌ Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                // ✅ NEW: Check ownership before deleting
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (User.IsInRole("Buyer") && product.CreatedByUserId != currentUserId)
                {
                    TempData["ErrorMessage"] = "❌ You don't have permission to delete this product.";
                    return RedirectToAction(nameof(Index));
                }

                await _productService.DeleteAsync(id);
                TempData["SuccessMessage"] = "✅ Product deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "❌ Failed to delete product.";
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
