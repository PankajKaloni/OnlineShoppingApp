using OnlineShoppingApp.Models;
using OnlineShoppingApp.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace OnlineShoppingApp.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _conn;

        public OrderRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("ConnectionString");
        }

        public int CreateOrder(
            int userId,
            string phone,
            string address,
            List<CartItem> cart,
            PurchaseSummary summary)
        {
            using SqlConnection con = new(_conn);
            con.Open();

            using var tx = con.BeginTransaction();

            try
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO Orders
                  (UserId, Phone, Address, SubTotal, Discount, FinalAmount)
                  OUTPUT INSERTED.Id
                  VALUES (@UserId, @Phone, @Address, @SubTotal, @Discount, @FinalAmount)",
                    con, tx);

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = phone.Trim();
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value = address.Trim();
                cmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = summary.SubTotal;
                cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = summary.Discount;
                cmd.Parameters.Add("@FinalAmount", SqlDbType.Decimal).Value = summary.FinalAmount;

                int orderId = (int)cmd.ExecuteScalar()!;

                foreach (var item in cart)
                {
                    using var icmd = new SqlCommand(
                        @"INSERT INTO OrderItems
                      (OrderId, ProductId, Price, Quantity)
                      VALUES (@OrderId, @ProductId, @Price, @Qty)",
                        con, tx);

                    icmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    icmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.Product.Id;
                    icmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = item.Product.Price;
                    icmd.Parameters.Add("@Qty", SqlDbType.Int).Value = item.Quantity;

                    icmd.ExecuteNonQuery();
                }

                tx.Commit();
                return orderId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
