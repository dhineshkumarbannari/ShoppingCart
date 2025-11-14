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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDbConnectionFactory _connFactory;
        public CategoryRepository(IDbConnectionFactory connFactory) => _connFactory = connFactory;

        public IEnumerable<Category> GetAll()
        {
            var list = new List<Category>();
            using (var conn = _connFactory.CreateConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "sp_GetCategories";
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            list.Add(new Category
                            {
                                CatID = rdr.GetInt32(rdr.GetOrdinal("CatID")),
                                CatName = rdr.GetString(rdr.GetOrdinal("CatName")),
                                CatImage = rdr.IsDBNull(rdr.GetOrdinal("CatImage")) ? null : rdr.GetString(rdr.GetOrdinal("CatImage")),
                                CatDesc = rdr.IsDBNull(rdr.GetOrdinal("CatDesc")) ? null : rdr.GetString(rdr.GetOrdinal("CatDesc"))
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}
