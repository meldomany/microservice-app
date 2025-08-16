namespace Basket.API.Basket.GetBasket
{
    public record GetBasketQuery(string username) : IQuery<GetBasketResult>;
    public record GetBasketResult(ShoppingCart ShoppingCart);

    public class GetBasketHandler(IBasketRepository repository) : IQueryHandler<GetBasketQuery, GetBasketResult>
    {
        public async Task<GetBasketResult> Handle(GetBasketQuery request, CancellationToken cancellationToken)
        {
            var shoppingCart = await repository.GetShoppingCart(request.username, cancellationToken);
            return new GetBasketResult(shoppingCart);
        }
    }
}
