using Microsoft.AspNetCore.Http.Features;

namespace Basket.API.Models
{
    public class ShoppingCart
    {
        public string Username { get; set; } = default!;
        public List<ShoppingCartItem> Items { get; set; } = new();
        public decimal TotalPrice => Items.Sum(e =>  e.Price * e.Quantity);

        public ShoppingCart() { }

        public ShoppingCart(string username)
        {
            Username = username;
        }
    }
}
