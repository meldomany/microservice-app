namespace Basket.API.Basket.DeleteBasket
{
    public record DeleteBasketCommand(string username) : ICommand<DeleteBasketResult>;
    public record DeleteBasketResult(bool IsSuccess);
    public class DeleteBasketHandlerValidator : AbstractValidator<DeleteBasketCommand>
    {
        public DeleteBasketHandlerValidator()
        {
            RuleFor(e => e.username).NotEmpty().WithMessage("Username is required");
        }
    }
    public class DeleteBasketHandler(IBasketRepository repository) : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
    {
        public async Task<DeleteBasketResult> Handle(DeleteBasketCommand request, CancellationToken cancellationToken)
        {
            await repository.DeleteShoppingCart(request.username, cancellationToken);
            return new DeleteBasketResult(true);
        }
    }
}
