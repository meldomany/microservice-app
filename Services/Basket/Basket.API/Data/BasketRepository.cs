namespace Basket.API.Data
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDocumentSession session;

        public BasketRepository(IDocumentSession session)
        {
            this.session = session;
        }

        public async Task<ShoppingCart> GetShoppingCart(string userName, CancellationToken cancellationToken = default)
        {
            var shoppingCart = await session.LoadAsync<ShoppingCart>(userName, cancellationToken);
            return shoppingCart is null ? throw new BasketNotFoundException("Basket", userName) : shoppingCart;
        }

        public async Task<ShoppingCart> StoreShoppingCart(ShoppingCart shoppingCart, CancellationToken cancellationToken = default)
        {
            session.Store(shoppingCart);
            await session.SaveChangesAsync(cancellationToken);
            return shoppingCart;
        }
        public async Task<bool> DeleteShoppingCart(string userName, CancellationToken cancellationToken = default)
        {
            session.Delete<ShoppingCart>(userName);
            await session.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
