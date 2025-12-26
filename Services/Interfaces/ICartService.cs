using OnlineShoppingApp.Models;

namespace OnlineShoppingApp.Services.Interfaces
{
    public interface ICartService
    {
        void AddItem(List<CartItem> cart, Product product, int quantity);
        void RemoveItem(List<CartItem> cart, int productId);
        void UpdateQuantity(List<CartItem> cart, int productId, int quantity);

        void IncreaseQuantity(List<CartItem> cart, int productId);
        void DecreaseQuantity(List<CartItem> cart, int productId);

        PurchaseSummary CalculateSummary(List<CartItem> cart);

    }
}
