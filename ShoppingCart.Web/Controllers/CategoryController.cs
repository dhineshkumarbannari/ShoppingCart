using Microsoft.AspNetCore.Mvc;
using ShoppingCart.Services.Interfaces;

namespace ShoppingCart.Web.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICatalogService _catalog;
        public CategoryController(ICatalogService catalog)
        {
            _catalog = catalog;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetCategories()
        {
            var cats = _catalog.GetAllCategories();
            return Json(cats);
        }
    }
}
