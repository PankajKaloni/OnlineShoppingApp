using Microsoft.Data.SqlClient;
using OnlineShoppingApp.Models;
using OnlineShoppingApp.Repositories.Interfaces;

namespace OnlineShoppingApp.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("ConnectionString");
        }

        public List<Product> GetAll()
        {
            List<Product> products = new();

            try
            {
                using SqlConnection con = new(_connectionString);
                using SqlCommand cmd = new("SELECT * FROM Products", con);
                con.Open();

                using SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    products.Add(MapProduct(dr));
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching products", ex);
            }

            return products;
        }

        public Product GetById(int id)
        {
            try
            {
                using SqlConnection con = new(_connectionString);
                using SqlCommand cmd = new("SELECT * FROM Products WHERE Id=@Id", con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                using SqlDataReader dr = cmd.ExecuteReader();

                return dr.Read() ? MapProduct(dr) : null;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching product", ex);
            }
        }

        private Product MapProduct(SqlDataReader dr)
        {
            return new Product
            {
                Id = (int)dr["Id"],
                Name = dr["Name"].ToString(),
                Description = dr["Description"].ToString(),
                Price = (decimal)dr["Price"],
                DiscountPercent = (int)dr["DiscountPercent"]
            };
        }
    }

}
