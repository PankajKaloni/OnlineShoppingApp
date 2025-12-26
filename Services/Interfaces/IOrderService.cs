using OnlineShoppingApp.Models;

namespace OnlineShoppingApp.Services.Interfaces
{
    public interface IOrderService
    {
        int PlaceOrder(int userId, string phone, string address, List<CartItem> cart, PurchaseSummary summary);
    }
}
