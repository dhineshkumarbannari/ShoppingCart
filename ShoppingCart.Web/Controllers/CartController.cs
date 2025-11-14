using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Models;
using ShoppingCart.Services.Interfaces;
using ShoppingCart.Common;

namespace ShoppingCart.Web.Controllers
{
    public class CartController : Controller
    {
        private const string SessionCartKey = "CartSession";
        private readonly ICatalogService _catalog;

        public CartController(ICatalogService catalog)
        {
            _catalog = catalog;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddToCart(int prodId, int quantity = 1)
        {
            var prod = _catalog.GetProductById(prodId);
            if (prod == null) return Json(new { success = false, message = "Product not found." });

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.ProdID == prod.ProdID);
            if (existing != null) existing.Quantity += quantity;
            else cart.Add(new CartItem
            {
                ProdID = prod.ProdID,
                ProdName = prod.ProdName,
                ProdImg = prod.ProdImg,
                Price = prod.Price,
                Quantity = quantity
            });

            SaveCart(cart);
            return Json(new { success = true, cartCount = cart.Sum(c => c.Quantity) });
        }

        [HttpGet]
        public IActionResult GetCartItems()
        {
            var cart = GetCart();
            return Json(cart);
        }

        [HttpPost]
        public IActionResult UpdateQty(int prodId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProdID == prodId);
            if (item != null)
            {
                if (quantity <= 0) cart.Remove(item);
                else item.Quantity = quantity;
                SaveCart(cart);
            }
            return Json(new { success = true, total = cart.Sum(c => c.Total) });
        }

        [HttpPost]
        public IActionResult RemoveItem(int prodId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProdID == prodId);
            if (item != null) { cart.Remove(item); SaveCart(cart); }
            return Json(new { success = true });
        }

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey);
            if (cart == null) { cart = new List<CartItem>(); HttpContext.Session.SetObjectAsJson(SessionCartKey, cart); }
            return cart;
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
        }
    }
}
