using ShoppingCart.Common.Interfaces;
using ShoppingCart.Models;
using ShoppingCart.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart.Services
{
    public class CatalogService : ICatalogService
    {
        private readonly ICategoryRepository _catRepo;
        private readonly IProductRepository _prodRepo;

        public CatalogService(ICategoryRepository catRepo, IProductRepository prodRepo)
        {
            _catRepo = catRepo;
            _prodRepo = prodRepo;
        }

        public IEnumerable<Category> GetAllCategories() => _catRepo.GetAll();
        public IEnumerable<Product> GetProductsByCategory(int catId) => _prodRepo.GetByCategory(catId);
        public Product GetProductById(int prodId) => _prodRepo.GetById(prodId);
    }
}
