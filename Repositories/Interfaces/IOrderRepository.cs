using OnlineShoppingApp.Models;

namespace OnlineShoppingApp.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        int CreateOrder(int userId,string phone, string address, List<CartItem> cart, PurchaseSummary summary);
    }
}
