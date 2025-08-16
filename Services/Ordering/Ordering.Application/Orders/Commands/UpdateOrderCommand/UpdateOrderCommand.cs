namespace Ordering.Application.Orders.Commands.UpdateOrderCommand
{
    public record UpdateOrderCommand(OrderDto Order) : ICommand<UpdateOrderResult>;
    public record UpdateOrderResult(Guid Id);

    public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            RuleFor(e => e.Order.OrderName).NotEmpty().WithMessage("Name is required");
            RuleFor(e => e.Order.CustomerId).NotNull().WithMessage("CustomerId is required");
            RuleFor(e => e.Order.OrderItems).NotEmpty().WithMessage("OrderItems shouldn't be empty");
        }
    }
}
