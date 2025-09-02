using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    //strongly typed config for refresh token
    internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            //define the key

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Token).HasMaxLength(200);

            //index
            builder.HasIndex(x => x.Token).IsUnique();

            //user
            builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        }
    }
}
