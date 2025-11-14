using ShoppingCart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart.Common.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetByCategory(int catId);
        Product GetById(int prodId);
    }
}
