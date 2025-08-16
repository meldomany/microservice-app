using Basket.API.Basket.StoreBasket;
using Basket.API.DTOs;
using static Basket.API.Basket.CheckoutBasket.CheckoutBasketHandler;

namespace Basket.API.Basket.CheckoutBasket
{
    public class CheckoutBasketEndpoint
    {
        public record CheckoutBasketRequest(CheckoutBasketDto CheckoutBasket);
        public record CheckoutBasketResponse(bool IsSuccess);

        public class CheckoutBasketEndpoints : ICarterModule
        {
            public void AddRoutes(IEndpointRouteBuilder app)
            {
                app.MapPost("/basket/checkout", async (CheckoutBasketRequest request, ISender sender) =>
                {
                    var command = request.Adapt<CheckoutBasketCommand>();
                    var result = await sender.Send(command);
                    var response = result.Adapt<CheckoutBasketResponse>();
                    return Results.Ok(response);
                }).WithName("CheckoutBasket")
                .Produces<CheckoutBasketResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Checkout Basket")
                .WithDescription("Checkout Basket");
            }
        }
    }
}
