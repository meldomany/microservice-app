namespace Ordering.Application.Orders.Commands.CreateOrderCommand
{
    public record CreateOrderCommand(OrderDto Order) : ICommand<CreateOrderResult>;
    public record CreateOrderResult(Guid Id);

    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(e => e.Order.OrderName).NotEmpty().WithMessage("Name is required");
            RuleFor(e => e.Order.CustomerId).NotNull().WithMessage("CustomerId is required");
            RuleFor(e => e.Order.OrderItems).NotEmpty().WithMessage("OrderItems shouldn't be empty");
        }
    }
}
