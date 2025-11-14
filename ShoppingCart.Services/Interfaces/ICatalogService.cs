using ShoppingCart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart.Services.Interfaces
{
    public interface ICatalogService
    {
        IEnumerable<Category> GetAllCategories();
        IEnumerable<Product> GetProductsByCategory(int catId);
        Product GetProductById(int prodId);
    }
}
