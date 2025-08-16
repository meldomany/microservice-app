namespace Ordering.Application.Orders.Commands.UpdateOrderCommand
{
    public class UpdateOrderHandler(IApplicationDbContext dbContext) : ICommandHandler<UpdateOrderCommand, UpdateOrderResult>
    {
        public async Task<UpdateOrderResult> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var orderId = OrderId.Of(request.Order.Id);

            var order = dbContext.Orders.FirstOrDefault(e => e.Id == orderId);
            if (order is null)
                throw new OrderNotFoundException(request.Order.Id);

            UpdateOrder(order, request.Order);
            dbContext.Orders.Update(order);
            await dbContext.SaveChangesAsync(cancellationToken);
            return new UpdateOrderResult(order.Id.Value);
        }
        private void UpdateOrder(Order orderToUpdate, OrderDto order)
        {
            var billingAddress = Address.Of(order.BillingAddress.FirstName, order.BillingAddress.LastName, order.BillingAddress.EmailAddress, order.BillingAddress.AddressLine, order.BillingAddress.Country, order.BillingAddress.State, order.BillingAddress.ZipCode);
            var shippingAddress = Address.Of(order.ShippingAddress.FirstName, order.ShippingAddress.LastName, order.ShippingAddress.EmailAddress, order.ShippingAddress.AddressLine, order.ShippingAddress.Country, order.ShippingAddress.State, order.ShippingAddress.ZipCode);

            var payment = Payment.Of(order.Payment.CardName, order.Payment.CardNumber, order.Payment.Expiration, order.Payment.Cvv, order.Payment.PaymentMethod);

            orderToUpdate.Update(OrderName.Of(order.OrderName), shippingAddress, billingAddress, payment, order.Status);

            foreach (var orderItem in order.OrderItems)
            {
                orderToUpdate.Add(ProductId.Of(orderItem.ProductId), orderItem.Quantity, orderItem.Price);
            }
        }
    }
}
