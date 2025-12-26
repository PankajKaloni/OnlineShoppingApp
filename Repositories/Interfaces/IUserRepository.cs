using OnlineShoppingApp.Models;

namespace OnlineShoppingApp.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User? GetByEmail(string email);
        int Create(User user);
    }
}
