using OnlineShoppingApp.Models;
using OnlineShoppingApp.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace OnlineShoppingApp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("ConnectionString");
        }

        public User? GetByEmail(string email)
        {
            using SqlConnection con = new(_connectionString);
            con.Open();

            using var tx = con.BeginTransaction();

            try
            {
                using var cmd = new SqlCommand(
                    @"SELECT Id, Email, PasswordHash
                  FROM Users
                  WHERE Email = @Email",
                    con, tx);

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

                using var r = cmd.ExecuteReader();

                if (!r.Read())
                {
                    tx.Commit(); // read-only but consistent
                    return null;
                }

                var user = new User
                {
                    Id = (int)r["Id"],
                    Email = r["Email"].ToString()!,
                    PasswordHash = r["PasswordHash"].ToString()!
                };

                
                return user;
            }
            catch
            {
                
                throw; 
            }
        }

        public int Create(User user)
        {
            using SqlConnection con = new(_connectionString);
            con.Open();

            using var tx = con.BeginTransaction();

            try
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO Users (Email, PasswordHash)
                  OUTPUT INSERTED.Id
                  VALUES (@Email, @Pwd)",
                    con, tx);

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = user.Email.Trim();
                cmd.Parameters.Add("@Pwd", SqlDbType.NVarChar, 256).Value = user.PasswordHash;

                int userId = (int)cmd.ExecuteScalar()!;

                tx.Commit();
                return userId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
