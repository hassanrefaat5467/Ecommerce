using BusinessLayer.Interfaces;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            IProductService productService,
            ICategoryService categoryService,
            IOrderService orderService,
            UserManager<ApplicationUser> userManager)
        {
            _productService = productService;
            _categoryService = categoryService;
            _orderService = orderService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            try
            {
                // Get all data
                var allProducts = await _productService.GetAllAsync();
                var allCategories = await _categoryService.GetAllAsync();
                var allOrders = await _orderService.GetAllAsync();
                var allUsers = _userManager.Users.ToList();

                // Calculate statistics
                ViewBag.TotalProducts = allProducts.Count();
                ViewBag.TotalCategories = allCategories.Count();
                ViewBag.TotalOrders = allOrders.Count();
                ViewBag.TotalUsers = allUsers.Count;
                ViewBag.TotalBuyers = allUsers.Count(u => _userManager.IsInRoleAsync(u, "Buyer").Result);
                ViewBag.TotalCustomers = allUsers.Count(u => _userManager.IsInRoleAsync(u, "User").Result);

                // Order statistics
                ViewBag.PendingOrders = allOrders.Count(o => o.Status != "Paid");
                ViewBag.CompletedOrders = allOrders.Count(o => o.Status == "Paid");
                ViewBag.CanceledOrders = allOrders.Count(o => o.Status == "Canceled");

                // Revenue statistics
                var completedOrders = allOrders.Where(o => o.Status == "Paid");
                ViewBag.TotalRevenue = completedOrders.Sum(o => o.TotalPrice);
                ViewBag.AverageOrderValue = completedOrders.Any() ? completedOrders.Average(o => o.TotalPrice) : 0;

                // Recent data
                ViewBag.RecentProducts = allProducts.OrderByDescending(p => p.Id).Take(5).ToList();
                ViewBag.RecentOrders = allOrders.OrderByDescending(o => o.OrderDate).Take(5).ToList();

                // Top products (most ordered)
                var productOrderCounts = new Dictionary<int, int>();
                foreach (var order in allOrders.Where(o => o.Products != null))
                {
                    foreach (var orderProduct in order.Products)
                    {
                        if (!productOrderCounts.ContainsKey(orderProduct.ProductId))
                            productOrderCounts[orderProduct.ProductId] = 0;
                        productOrderCounts[orderProduct.ProductId] += orderProduct.Quantity;
                    }
                }

                var topProductIds = productOrderCounts.OrderByDescending(x => x.Value).Take(5).Select(x => x.Key).ToList();
                ViewBag.TopProducts = allProducts.Where(p => topProductIds.Contains(p.Id)).ToList();

                return View();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"❌ Error loading dashboard: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
