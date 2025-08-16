namespace Catalog.API.Products.GetProductById
{
    public record GetProductByIdQuery(Guid productId) : IQuery<GetProductByIdResult>;
    public record GetProductByIdResult(Product Product);
    internal class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        private readonly IDocumentSession session;

        public GetProductByIdHandler(IDocumentSession session)
        {
            this.session = session;
        }

        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await session.LoadAsync<Product>(request.productId, cancellationToken);
            if (product != null)
                return new GetProductByIdResult(product);
            throw new ProductNotFoundException("Product", request.productId);
        }
    }
}
