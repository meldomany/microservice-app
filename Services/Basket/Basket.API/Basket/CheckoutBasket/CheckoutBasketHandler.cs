using Basket.API.DTOs;
using BuildingBlocks.Messaging.Events;
using MassTransit;

namespace Basket.API.Basket.CheckoutBasket
{
    public class CheckoutBasketHandler
    {
        public record CheckoutBasketCommand(CheckoutBasketDto CheckoutBasket) : ICommand<CheckoutBasketResult>;
        public record CheckoutBasketResult(bool IsSuccess);

        public class CheckoutBasketValidator : AbstractValidator<CheckoutBasketCommand>
        {
            public CheckoutBasketValidator()
            {
                RuleFor(e => e.CheckoutBasket).NotNull().WithMessage("Checkout Basket is required");
                RuleFor(e => e.CheckoutBasket.UserName).NotEmpty().WithMessage("Username is required");
            }
        }

        public class CheckoutBasketCommandHandler(IBasketRepository basketRepository, IPublishEndpoint publishEndpoint) : ICommandHandler<CheckoutBasketCommand, CheckoutBasketResult>
        {
            public async Task<CheckoutBasketResult> Handle(CheckoutBasketCommand request, CancellationToken cancellationToken)
            {
                var basket = await basketRepository.GetShoppingCart(request.CheckoutBasket.UserName, cancellationToken);
                if (basket is null)
                    return new CheckoutBasketResult(false);

                var eventMessage = request.CheckoutBasket.Adapt<BasketCheckOutEvent>();
                eventMessage.TotalPrice = basket.TotalPrice;

                await publishEndpoint.Publish(eventMessage, cancellationToken);

                await basketRepository.DeleteShoppingCart(request.CheckoutBasket.UserName, cancellationToken);

                return new CheckoutBasketResult(true);
            }
        }
    }
}
