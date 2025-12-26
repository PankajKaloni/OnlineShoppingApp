using OnlineShoppingApp.Models;
using OnlineShoppingApp.Services.Interfaces;

namespace OnlineShoppingApp.Services
{
    public class CartService : ICartService
    {
        private const decimal DISCOUNT_THRESHOLD = 5000;

        public void AddItem(List<CartItem> cart, Product product, int quantity)
        {
            var existingItem = cart.FirstOrDefault(x => x.Product.Id == product.Id);

            if (existingItem != null)
                existingItem.Quantity += quantity;
            else
                cart.Add(new CartItem
                {
                    Product = product,
                    Quantity = quantity
                });

            ApplyDiscount(cart);
        }


        public void RemoveItem(List<CartItem> cart, int productId)
        {
            var item = cart.FirstOrDefault(x => x.Product.Id == productId);
            if (item != null) cart.Remove(item);

            ApplyDiscount(cart);
        }


        public PurchaseSummary CalculateSummary(List<CartItem> cart)
        {
            var summary = new PurchaseSummary
            {
                Items = cart,
                SubTotal = cart.Sum(x => x.LineTotal)
            };

            if (summary.SubTotal > 5000)
            {
                summary.Discount = summary.SubTotal * 0.10m;
            }

            summary.FinalAmount = summary.SubTotal - summary.Discount;

            return summary;
        }

        private void ApplyDiscount(List<CartItem> cart)
        {
            decimal total = cart.Sum(x => x.LineTotal);

            foreach (var item in cart)
                item.DiscountAmount = 0;

            if (total > 5000)
            {
                decimal discount = total * 0.10m;

                foreach (var item in cart)
                {
                    item.DiscountAmount = (item.LineTotal / total) * discount;
                }
            }
        }


        public void UpdateQuantity(List<CartItem> cart, int productId, int quantity)
        {
            var item = cart.FirstOrDefault(x => x.Product.Id == productId);

            if (item != null)
            {
                item.Quantity = quantity <= 0 ? 1 : quantity;
                ApplyDiscount(cart);
            }
        }

        public void IncreaseQuantity(List<CartItem> cart, int productId)
        {
            var item = cart.FirstOrDefault(c => c.Product.Id == productId);
            if (item != null)
                item.Quantity++;
        }

        public void DecreaseQuantity(List<CartItem> cart, int productId)
        {
            var item = cart.FirstOrDefault(c => c.Product.Id == productId);

            if (item == null) return;

            item.Quantity--;

            if (item.Quantity <= 0)
            {
                cart.Remove(item);
            }
        }

    }

}
