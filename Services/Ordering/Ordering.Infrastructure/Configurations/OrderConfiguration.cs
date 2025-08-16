using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.Domain.Enums;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Id)
                .HasConversion(e => e.Value, dbid => OrderId.Of(dbid));

            builder.HasOne<Customer>().WithMany().HasForeignKey(e => e.CustomerId).IsRequired();

            builder.HasMany(e => e.OrderItems).WithOne().HasForeignKey(e => e.OrderId);
                
            builder.ComplexProperty(e => e.OrderName, nameBuilder =>
            {
                nameBuilder.Property(e => e.Value)
                .HasColumnName(nameof(Order.OrderName)).HasMaxLength(100).IsRequired();
            });

            builder.ComplexProperty(e => e.ShippingAddress, builder =>
            {
                builder.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
                builder.Property(e => e.LastName).HasMaxLength(50).IsRequired();
                builder.Property(e => e.EmailAddress).HasMaxLength(50);
                builder.Property(e => e.AddressLine).HasMaxLength(180).IsRequired();
                builder.Property(e => e.Country).HasMaxLength(50);
                builder.Property(e => e.State).HasMaxLength(50);
                builder.Property(e => e.ZipCode).HasMaxLength(50).IsRequired();
            });

            builder.ComplexProperty(e => e.BillingAddress, builder =>
            {
                builder.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
                builder.Property(e => e.LastName).HasMaxLength(50).IsRequired();
                builder.Property(e => e.EmailAddress).HasMaxLength(50);
                builder.Property(e => e.AddressLine).HasMaxLength(180).IsRequired();
                builder.Property(e => e.Country).HasMaxLength(50);
                builder.Property(e => e.State).HasMaxLength(50);
                builder.Property(e => e.ZipCode).HasMaxLength(50).IsRequired();
            });

            builder.ComplexProperty(e => e.Payment, builder =>
            {
                builder.Property(e => e.CardName).HasMaxLength(50);
                builder.Property(e => e.CardNumber).HasMaxLength(24).IsRequired();
                builder.Property(e => e.Expiration).HasMaxLength(10);
                builder.Property(e => e.CVV).HasMaxLength(3);
                builder.Property(e => e.PaymentMethod);
            });

            builder.Property(e => e.Status).HasDefaultValue(OrderStatus.Draft)
                .HasConversion(e => e.ToString(), dbStatus => (OrderStatus)Enum.Parse(typeof(OrderStatus), dbStatus));

            builder.Property(e => e.TotalPrice);
        }
    }
}
