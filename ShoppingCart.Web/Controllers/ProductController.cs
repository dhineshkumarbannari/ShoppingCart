using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Services.Interfaces;

namespace ShoppingCart.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly ICatalogService _catalog;
        public ProductController(ICatalogService catalog)
        {
            _catalog = catalog;
        }

        public IActionResult Index(int id)
        {
            ViewBag.CatID = id;
            return View();
        }

        [HttpGet]
        public IActionResult GetProducts(int categoryId)
        {
            var prods = _catalog.GetProductsByCategory(categoryId);
            return Json(prods);
        }
    }
}
