namespace Ordering.Application.Orders.Commands.DeleteOrderCommand
{
    public class DeleteOrderHadler(IApplicationDbContext dbContext) : ICommandHandler<DeleteOrderCommand, DeleteOrderResult>
    {
        public async Task<DeleteOrderResult> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var orderId = OrderId.Of(request.OrderId);
            var orderToDelete = dbContext.Orders.FirstOrDefault(e => e.Id == orderId);

            if (orderToDelete is null)
                throw new OrderNotFoundException(request.OrderId);

            dbContext.Orders.Remove(orderToDelete);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new DeleteOrderResult(true);
        }
    }
}
