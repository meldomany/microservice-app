namespace Catalog.API.Products.GetProductByCategory
{
    public record GetProductsByCategoryQuery(string category) : IQuery<GetProductsByCategoryResult>;
    public record GetProductsByCategoryResult(IEnumerable<Product> Products);
    internal class GetProductsByCategoryQueryHandler : IQueryHandler<GetProductsByCategoryQuery, GetProductsByCategoryResult>
    {
        private readonly IDocumentSession session;

        public GetProductsByCategoryQueryHandler(IDocumentSession session)
        {
            this.session = session;
        }

        public async Task<GetProductsByCategoryResult> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            var products = await session.Query<Product>().Where(e => e.Category.Contains(request.category)).ToListAsync();
            return new GetProductsByCategoryResult(products);
        }
    }
}
