using ShoppingCart.Common.Interfaces;
using ShoppingCart.Common;
using ShoppingCart.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart.Data.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnectionFactory _connFactory;
        public ProductRepository(IDbConnectionFactory connFactory) => _connFactory = connFactory;

        public IEnumerable<Product> GetByCategory(int catId)
        {
            var list = new List<Product>();
            using (var conn = _connFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "sp_GetProductsByCategory";
                    cmd.CommandType = CommandType.StoredProcedure;
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@CatID";
                    p.Value = catId;
                    p.DbType = DbType.Int32;
                    cmd.Parameters.Add(p);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            list.Add(new Product
                            {
                                ProdID = rdr.GetInt32(rdr.GetOrdinal("ProdID")),
                                CatID = rdr.GetInt32(rdr.GetOrdinal("CatID")),
                                ProdName = rdr.GetString(rdr.GetOrdinal("ProdName")),
                                ProdImg = rdr.IsDBNull(rdr.GetOrdinal("ProdImg")) ? null : rdr.GetString(rdr.GetOrdinal("ProdImg")),
                                Price = rdr.GetDecimal(rdr.GetOrdinal("Price")),
                                ProdDesc = rdr.IsDBNull(rdr.GetOrdinal("ProdDesc")) ? null : rdr.GetString(rdr.GetOrdinal("ProdDesc"))
                            });
                        }
                    }
                }
            }
            return list;
        }

        public Product GetById(int prodId)
        {
            using (var conn = _connFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "sp_GetProductById";
                    cmd.CommandType = CommandType.StoredProcedure;
                    var p = cmd.CreateParameter();
                    p.ParameterName = "@ProdID";
                    p.Value = prodId;
                    p.DbType = DbType.Int32;
                    cmd.Parameters.Add(p);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            return new Product
                            {
                                ProdID = rdr.GetInt32(rdr.GetOrdinal("ProdID")),
                                CatID = rdr.GetInt32(rdr.GetOrdinal("CatID")),
                                ProdName = rdr.GetString(rdr.GetOrdinal("ProdName")),
                                ProdImg = rdr.IsDBNull(rdr.GetOrdinal("ProdImg")) ? null : rdr.GetString(rdr.GetOrdinal("ProdImg")),
                                Price = rdr.GetDecimal(rdr.GetOrdinal("Price")),
                                ProdDesc = rdr.IsDBNull(rdr.GetOrdinal("ProdDesc")) ? null : rdr.GetString(rdr.GetOrdinal("ProdDesc"))
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
