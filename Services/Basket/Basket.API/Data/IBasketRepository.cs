namespace Basket.API.Data
{
    public interface IBasketRepository
    {
        Task<ShoppingCart> GetShoppingCart(string userName, CancellationToken cancellationToken = default);
        Task<ShoppingCart> StoreShoppingCart(ShoppingCart shoppingCart, CancellationToken cancellationToken = default);
        Task<bool> DeleteShoppingCart(string userName, CancellationToken cancellationToken = default);
    }
}
