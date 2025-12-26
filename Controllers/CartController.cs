using Microsoft.AspNetCore.Mvc;
using OnlineShoppingApp.Helpers;
using OnlineShoppingApp.Models;
using OnlineShoppingApp.Repositories.Interfaces;
using OnlineShoppingApp.Services.Interfaces;
using System.Text.Json;

namespace OnlineShoppingApp.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _repo;
        private readonly ICartService _cartService;

        public CartController(IProductRepository repo, ICartService cartService)
        {
            _repo = repo;
            _cartService = cartService;
        }

        [HttpPost]
        public IActionResult Add(int id)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
            var product = _repo.GetById(id);

            _cartService.AddItem(cart, product, 1);

            HttpContext.Session.SetObject("cart", cart);

            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        public IActionResult Increase(int productId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
            _cartService.IncreaseQuantity(cart, productId);
            HttpContext.Session.SetObject("cart", cart);

            return RedirectToAction("Summary");
        }

        [HttpPost]
        public IActionResult Decrease(int productId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
            _cartService.DecreaseQuantity(cart, productId);
            HttpContext.Session.SetObject("cart", cart);

            return RedirectToAction("Summary");
        }
        public IActionResult Summary()
        {
            var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();

            ViewBag.Summary = _cartService.CalculateSummary(cart);

            return View(cart);
        }
    }
}
