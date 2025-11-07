using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    [Authorize(Roles = "Admin,User,Buyer")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // ✅ SECURITY FIX: Show user's own orders, or all orders for admin
        public async Task<IActionResult> Index()
        {
            IEnumerable<EcommerceManagement.BLL.DTOs.OrderDto> orders;

            if (User.IsInRole("Admin"))
            {
                // Admin sees all orders
                orders = await _orderService.GetAllAsync();
            }
            else
            {
                // Regular users see only their orders
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["ErrorMessage"] = "Unable to retrieve your orders.";
                    return RedirectToAction("Index", "Home");
                }
                orders = await _orderService.GetOrdersByUserIdAsync(userId);
            }

            return View(orders);
        }

        // ✅ SECURITY FIX: Verify user owns the order before showing details
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found!";
                return RedirectToAction("Index");
            }

            // ✅ Check if user has permission to view this order
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!User.IsInRole("Admin") && order.UserId != userId)
            {
                TempData["ErrorMessage"] = "You don't have permission to view this order.";
                return RedirectToAction("Index");
            }

            return View(order);
        }

        // ✅ SECURITY FIX: Verify user owns the order before deleting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // Get the order first to check ownership
                var order = await _orderService.GetByIdAsync(id);
                if (order == null)
                {
                    TempData["ErrorMessage"] = "Order not found!";
                    return RedirectToAction(nameof(Index));
                }

                // ✅ Check if user has permission to delete this order
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!User.IsInRole("Admin") && order.UserId != userId)
                {
                    TempData["ErrorMessage"] = "You don't have permission to delete this order.";
                    return RedirectToAction(nameof(Index));
                }

                await _orderService.DeleteAsync(id);
                TempData["SuccessMessage"] = $"Order #{id} has been deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to delete order: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
