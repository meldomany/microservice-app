namespace Ordering.Application.Orders.Queries.GetOrders
{
    public class GetOrdersHandler(IApplicationDbContext dbContext) : IQueryHandler<GetOrdersQuery, GetOrdersResult>
    {
        public async Task<GetOrdersResult> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            var totalCount = await dbContext.Orders.LongCountAsync(cancellationToken);
            var orders = await dbContext.Orders
                .Include(e => e.OrderItems)
                .AsNoTracking()
                .Skip(request.PaginationRequest.PageSize *  request.PaginationRequest.PageIndex)
                .Take(request.PaginationRequest.PageSize)
                .OrderBy(e => e.OrderName)
                .ToListAsync(cancellationToken);

            return new GetOrdersResult(new PaginationResult<OrderDto>(request.PaginationRequest.PageIndex,
                request.PaginationRequest.PageSize, totalCount, orders.ToOrderDtoList()));
        }
    }
}
