using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .HasConversion(e => e.Value, dbid => OrderItemId.Of(dbid));

            builder.HasOne<Product>().WithMany().HasForeignKey(e => e.ProductId);

            builder.Property(e => e.Quantity).IsRequired();

            builder.Property(e => e.Price).IsRequired();

        }
    }
}
