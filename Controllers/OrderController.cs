using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApp.Helpers;
using OnlineShoppingApp.Models;
using OnlineShoppingApp.Services.Interfaces;

namespace OnlineShoppingApp.Controllers
{
    public class OrderController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;

        public OrderController(
            ICartService cartService,
            IOrderService orderService)
        {
            _cartService = cartService;
            _orderService = orderService;
        }

        public IActionResult PlaceOrder()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return RedirectToAction("DeliveryDetails");
        }

        public IActionResult DeliveryDetails()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DeliveryDetails(string address, string phone)
        {
            HttpContext.Session.SetString("Address", address);
            HttpContext.Session.SetString("Phone", phone);

            return RedirectToAction("ConfirmOrder");
        }

        public IActionResult ConfirmOrder()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("cart");

            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Product");
            }

            var summary = _cartService.CalculateSummary(cart);

            ViewBag.TotalAmount = summary.FinalAmount;

            return View(summary);
        }

        [HttpPost]
        public IActionResult MakePayment()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = HttpContext.Session.GetObject<List<CartItem>>("cart");
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Product");
            }

            var phone = HttpContext.Session.GetString("Phone")!;
            var address = HttpContext.Session.GetString("Address")!;
            var summary = _cartService.CalculateSummary(cart);

            // ✅ Persist order to DB
            _orderService.PlaceOrder(
                userId.Value,
                phone,
                address,
                cart,
                summary);

            // cleanup
            HttpContext.Session.Remove("cart");
            HttpContext.Session.Remove("Phone");
            HttpContext.Session.Remove("Address");

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
