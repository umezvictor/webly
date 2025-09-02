using Domain.Shopping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    internal sealed class LineItemConfiguration : IEntityTypeConfiguration<LineItem>
    {
        public void Configure(EntityTypeBuilder<LineItem> builder)
        {
            builder.HasKey(x => x.LineItemId);

            builder.HasOne(x => x.Order).WithMany(u => u.OrderDetails).HasForeignKey(x => x.OrderId).IsRequired();
            builder.HasOne(x => x.Product).WithMany(u => u.LineItems).HasForeignKey(x => x.ProductId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


