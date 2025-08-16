using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Basket.API.Data
{
    public class CashedBasketRepository(IBasketRepository repository, IDistributedCache cache) : IBasketRepository
    {

        public async Task<ShoppingCart> GetShoppingCart(string userName, CancellationToken cancellationToken = default)
        {
            var cachedBasket = await cache.GetStringAsync(userName, cancellationToken);
            if (!string.IsNullOrEmpty(cachedBasket))
                return JsonSerializer.Deserialize<ShoppingCart>(cachedBasket)!;
            
            var basket = await repository.GetShoppingCart(userName, cancellationToken);
            await cache.SetStringAsync(userName, JsonSerializer.Serialize(basket));
            return basket;
        }

        public async Task<ShoppingCart> StoreShoppingCart(ShoppingCart shoppingCart, CancellationToken cancellationToken = default)
        {
            await repository.StoreShoppingCart(shoppingCart, cancellationToken);
            await cache.SetStringAsync(shoppingCart.Username, JsonSerializer.Serialize(shoppingCart), cancellationToken);
            return shoppingCart;
        }

        public async Task<bool> DeleteShoppingCart(string userName, CancellationToken cancellationToken = default)
        {
            await repository.DeleteShoppingCart(userName, cancellationToken);
            await cache.RemoveAsync(userName, cancellationToken);
            return true;
        }
    }
}
