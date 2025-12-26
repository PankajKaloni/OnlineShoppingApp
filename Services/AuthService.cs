using OnlineShoppingApp.Models;
using OnlineShoppingApp.Repositories.Interfaces;
using OnlineShoppingApp.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace OnlineShoppingApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;

        public AuthService(IUserRepository repo)
        {
            _repo = repo;
        }

        public User? Login(string email, string password)
        {
            var user = _repo.GetByEmail(email);
            if (user == null) return null;

            if (string.Equals(
            user.PasswordHash.Trim(),
            Hash(password),
            StringComparison.Ordinal))
            {
                return (User?)user;
            }
            else
            {
                return null;
            }
        }

        public int Register(string email, string password)
        {
            return _repo.Create(new User
            {
                Email = email,
                PasswordHash = Hash(password)
            });
        }

        private string Hash(string value)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(value)));
        }
    }
}
