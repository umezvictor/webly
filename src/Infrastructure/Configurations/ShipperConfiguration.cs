using Domain.Shopping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    internal sealed class ShipperConfiguration : IEntityTypeConfiguration<Shipper>
    {
        public void Configure(EntityTypeBuilder<Shipper> builder)
        {
            builder.HasKey(x => x.ShipperId);

            builder.HasMany(x => x.Orders).WithOne(u => u.Shipper).HasForeignKey(x => x.ShipperId).IsRequired();
        }
    }
}




