using BusinessLayer.Interfaces;
using EcommerceManagement.BLL.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PresentationLayer.Views.Shared;
using Stripe.Checkout;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    public class PaymentController : Controller

    {
        private readonly StripeSettings _stripeSettings;
        private readonly IOrderService _orderService;
        public readonly ICartService _cartService;
        public PaymentController(IOptions<StripeSettings> stripeSettings, IOrderService orderService, ICartService cartService)
        {
            _orderService = orderService;

            _stripeSettings = stripeSettings.Value;
            Stripe.StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            _cartService = cartService;
        }

        [HttpPost]
        public IActionResult Checkout(int orderId, decimal totalPrice)
        {
            var domain = $"{Request.Scheme}://{Request.Host}/";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmountDecimal = totalPrice * 100, 
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Order #{orderId}"
                            }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = domain + $"Payment/Success?orderId={orderId}",
                CancelUrl = domain + $"Payment/Cancel?orderId={orderId}"
            };

            var service = new SessionService();
            Session session = service.Create(options);

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }
        
        // ✅ Changed from [HttpPost] to [HttpGet] since Stripe redirects with GET request
        [HttpGet]
        public async Task<IActionResult> Success(int orderId)
        {
            // ✅ 1. Update order status to "Paid"
            await _orderService.UpdateOrderStatusAsync(orderId, "Paid");

            // ✅ 2. Remove cart (for guest and logged users)
            HttpContext.Session.Remove("Cart");

            // ✅ 3. Success message
            TempData["SuccessMessage"] = $"🎉 Payment successful! Order #{orderId} confirmed.";

            // ✅ 4. Redirect to order details page instead of order list
            return RedirectToAction("Details", "Order", new { id = orderId });
        }

        [HttpGet]
        public IActionResult Cancel(int orderId)
        {
            TempData["ErrorMessage"] = $"❌ Payment was canceled for Order #{orderId}.";
            return RedirectToAction("Index", "Order");
        }


    }
}
