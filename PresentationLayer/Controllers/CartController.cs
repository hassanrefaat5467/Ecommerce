using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin, User ,Buyer")]
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;

        public CartController(IProductService productService, IOrderService orderService)
        {
            _productService = productService;
            _orderService = orderService;
        }

        private List<CartProductDto>? GetCart()
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            return string.IsNullOrEmpty(sessionData)
                ? new List<CartProductDto>()
                : JsonConvert.DeserializeObject<List<CartProductDto>>(sessionData);
        }

        private void SaveCart(List<CartProductDto> cart)
        {
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Total = cart?.Sum(x => x.Price * x.Quantity) ?? 0;
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "❌ Product not found.";
                return RedirectToAction("Index", "Product");
            }

            var cart = GetCart();
            var existing = cart?.FirstOrDefault(x => x.ProductId == id);

            if (existing != null)
            {
                existing.Quantity++;
                TempData["SuccessMessage"] = $"✅ {product.Name} quantity updated in cart! (x{existing.Quantity})";
            }
            else
            {
                cart?.Add(new CartProductDto
                {
                    ProductId = id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.Photo,
                    Quantity = 1
                });
                TempData["SuccessMessage"] = $"✅ {product.Name} added to cart!";
            }

            SaveCart(cart);
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart?.FirstOrDefault(x => x.ProductId == id);
            
            if (item != null)
            {
                var itemName = item.Name;
                cart?.Remove(item);
                SaveCart(cart);
                TempData["SuccessMessage"] = $"🗑️ {itemName} removed from cart successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "❌ Item not found in cart.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            var cart = GetCart();
            var itemCount = cart?.Count ?? 0;
            
            HttpContext.Session.Remove("Cart");
            TempData["SuccessMessage"] = $"🧹 Cart cleared successfully! ({itemCount} item(s) removed)";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCart();
            if (cart == null || !cart.Any())
            {
                TempData["ErrorMessage"] = "❌ Your cart is empty! Add some products first.";
                return RedirectToAction("Index");
            }

            try
            {
                // ✅ Get the logged-in user's ID
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["ErrorMessage"] = "🔒 You must be logged in to checkout.";
                    return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") });
                }
                     
                // Create order with the actual user ID
                var orderId = await _orderService.CreateFromCartAsync(userId, cart);
                
                HttpContext.Session.Remove("Cart");
                TempData["SuccessMessage"] = $"✅ Order #{orderId} created successfully! Complete payment to confirm.";
                return RedirectToAction("Index", "Order");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"❌ Checkout failed: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
