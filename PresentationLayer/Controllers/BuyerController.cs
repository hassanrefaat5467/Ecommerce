using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Buyer,Admin")]
    public class BuyerController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IOrderService _orderService;

        public BuyerController(
            IProductService productService, 
            ICategoryService categoryService,
            IOrderService orderService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _orderService = orderService;
        }

        // GET: /Buyer/Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                // Get all products
                var allProducts = await _productService.GetAllAsync();
                
                // ? NEW: Filter products created by this buyer
                var myProducts = allProducts.Where(p => p.CreatedByUserId == currentUserId).ToList();
                
                // Get all categories
                var allCategories = await _categoryService.GetAllAsync();
                
                // Get all orders
                var allOrders = await _orderService.GetAllAsync();

                // ? NEW: Calculate revenue only from buyer's products
                decimal myProductRevenue = 0;
                int myProductOrderCount = 0;
                
                foreach (var order in allOrders.Where(o => o.Status == "Paid"))
                {
                    if (order.Products != null)
                    {
                        foreach (var orderProduct in order.Products)
                        {
                            // Check if this order contains any of my products
                            if (myProducts.Any(p => p.Id == orderProduct.ProductId))
                            {
                                var product = myProducts.First(p => p.Id == orderProduct.ProductId);
                                myProductRevenue += product.Price * orderProduct.Quantity;
                                myProductOrderCount++;
                            }
                        }
                    }
                }

                // Calculate statistics for buyer's products only
                ViewBag.MyTotalProducts = myProducts.Count;
                ViewBag.MyProductRevenue = myProductRevenue;
                ViewBag.MyProductOrders = myProductOrderCount;
                
                // General statistics
                ViewBag.TotalProducts = allProducts.Count();
                ViewBag.TotalCategories = allCategories.Count();
                ViewBag.TotalOrders = allOrders.Count();
                ViewBag.TotalRevenue = allOrders.Where(o => o.Status == "Paid").Sum(o => o.TotalPrice);
                ViewBag.PendingOrders = allOrders.Count(o => o.Status != "Paid");
                ViewBag.CompletedOrders = allOrders.Count(o => o.Status == "Paid");

                // Get recent products created by this buyer (last 5)
                ViewBag.RecentProducts = myProducts
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(5)
                    .ToList();

                // Get user info
                var userName = User.Identity?.Name ?? "Buyer";
                ViewBag.UserName = userName;
                ViewBag.IsAdmin = User.IsInRole("Admin");

                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"? Error loading dashboard: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
