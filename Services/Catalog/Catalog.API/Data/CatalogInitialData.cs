using Marten.Schema;

namespace Catalog.API.Data
{
    public class CatalogInitialData : IInitialData
    {
        public async Task Populate(IDocumentStore store, CancellationToken cancellation)
        {
            using var session = store.LightweightSession();

            if (await session.Query<Product>().AnyAsync())
                return;

            session.Store<Product>(GetProducts());
            await session.SaveChangesAsync();
        }

        private static IEnumerable<Product> GetProducts()
        {
            return new List<Product>()
            {
                new Product()
                {
                    Id = Guid.NewGuid(),
                    Name = "Phone 1",
                    Description = "Description 1",
                    ImageFile = "Phone1.jpg",
                    Price = 1000,
                    Category = ["phone"]
                },
                new Product()
                {
                    Id = Guid.NewGuid(),
                    Name = "Phone 2",
                    Description = "Description 2",
                    ImageFile = "Phone2.jpg",
                    Price = 800,
                    Category = ["phone"]
                },
                new Product()
                {
                    Id = Guid.NewGuid(),
                    Name = "Phone 3",
                    Description = "Description 3",
                    ImageFile = "Phone3.jpg",
                    Price = 650,
                    Category = ["phone"]
                },
                new Product()
                {
                    Id = Guid.NewGuid(),
                    Name = "Phone 4",
                    Description = "Description 4",
                    ImageFile = "Phone4.jpg",
                    Price = 600,
                    Category = ["phone"]
                }
            };
        }
    }
}
