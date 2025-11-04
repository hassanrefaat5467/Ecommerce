using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PresentationLayer.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;

        public CartController(IProductService productService, IOrderService orderService)
        {
            _productService = productService;
            _orderService = orderService;
        }

        private List<CartProductDto> GetCart()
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
            ViewBag.Total = cart.Sum(x => x.Price * x.Quantity);
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            ViewBag.ErrorMessage = TempData["ErrorMessage"];
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Index", "Product");
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(x => x.ProductId == id);

            if (existing != null)
                existing.Quantity++;
            else
                cart.Add(new CartProductDto
                {
                    ProductId = id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.Photo,
                    Quantity = 1
                });

            SaveCart(cart);
            TempData["SuccessMessage"] = $"{product.Name} added to cart!";
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
                cart.Remove(item);

            SaveCart(cart);
            TempData["SuccessMessage"] = "Product removed from cart.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");
            TempData["SuccessMessage"] = "Cart cleared successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCart();
            if (cart == null || !cart.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty!";
                return RedirectToAction("Index");
            }

            try
            {
                // ✅ Use null for guest orders (no authentication required)
                var orderId = await _orderService.CreateFromCartAsync(null, cart);
                
                HttpContext.Session.Remove("Cart");
                TempData["SuccessMessage"] = $"✅ Your order #{orderId} has been placed successfully!";
                return RedirectToAction("Index", "Order");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to complete checkout: {ex.Message}";
                System.IO.File.AppendAllText("wwwroot/debug-log.txt",
                    $"Checkout error: {ex}{Environment.NewLine}");
                return RedirectToAction("Index");
            }


        }
    }
}
