using Domain.Shopping;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.ProductId);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired();

            builder.HasOne(x => x.Category).WithMany(u => u.Products).HasForeignKey(x => x.CategoryId).IsRequired();
            builder.HasOne(x => x.Supplier).WithMany(u => u.Products).HasForeignKey(x => x.SupplierId).IsRequired();
            builder.HasMany(x => x.LineItems).WithOne(u => u.Product).HasForeignKey(x => x.ProductId).IsRequired();
        }
    }
}




