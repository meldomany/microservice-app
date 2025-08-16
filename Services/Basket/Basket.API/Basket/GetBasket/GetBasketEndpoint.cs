namespace Basket.API.Basket.GetBasket
{
    public record GetBasketResponse(ShoppingCart ShoppingCart);

    public class GetBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/basket/{username}", async (string username, ISender sender) =>
            {
                var query = await sender.Send(new GetBasketQuery(username));
                var response = query.Adapt<GetBasketResponse>();
                return Results.Ok(response);
            }).WithName("GetShoppingCart")
            .Produces<GetBasketResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Shopping Cart")
            .WithDescription("Get Shopping Cart"); ;
        }
    }
}
