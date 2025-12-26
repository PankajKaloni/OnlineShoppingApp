using OnlineShoppingApp.Models;

namespace OnlineShoppingApp.Services.Interfaces
{
    public interface IAuthService
    {
        User? Login(string email, string password);
        int Register(string email, string password);
    }
}
