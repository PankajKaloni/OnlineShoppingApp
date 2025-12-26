using OnlineShoppingApp.Models;
using OnlineShoppingApp.Repositories.Interfaces;
using OnlineShoppingApp.Services.Interfaces;

namespace OnlineShoppingApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;

        public OrderService(IOrderRepository repo)
        {
            _repo = repo;
        }

        public int PlaceOrder(
            int userId,
            string phone,
            string address,
            List<CartItem> cart,
            PurchaseSummary summary)
        {
            return _repo.CreateOrder(userId, phone, address, cart, summary);
        }
    }
}
