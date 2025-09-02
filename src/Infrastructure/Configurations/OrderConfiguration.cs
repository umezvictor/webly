using Domain.Shopping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(x => x.OrderId);

            builder.HasOne(x => x.User).WithMany(u => u.Orders).HasForeignKey(x => x.UserId);
            builder.HasOne(x => x.Shipper).WithMany(u => u.Orders).HasForeignKey(x => x.ShipperId);
            builder.HasMany(x => x.OrderDetails).WithOne(u => u.Order).HasForeignKey(x => x.OrderId).IsRequired();
        }
    }
}

