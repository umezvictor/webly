using Domain.Todos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations
{
    //strongly typed config for refresh token
    internal sealed class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
    {
        public void Configure(EntityTypeBuilder<TodoItem> builder)
        {
            builder.HasKey(x => x.TodoItemId);

            builder.HasOne(x => x.User).WithMany(u => u.Todos).HasForeignKey(x => x.UserId);
        }
    }
}

