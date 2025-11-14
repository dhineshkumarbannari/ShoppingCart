using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart.Models
{
    public class Product
    {
        public int ProdID { get; set; }
        public int CatID { get; set; }
        public string ProdName { get; set; }
        public string ProdImg { get; set; }
        public decimal Price { get; set; }
        public string ProdDesc { get; set; }
    }
}
