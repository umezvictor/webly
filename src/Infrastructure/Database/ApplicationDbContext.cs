using Application.Abstractions.Data;
using Domain.Shopping;
using Domain.Todos;
using Domain.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Shared;

namespace Infrastructure.Database
{
    public sealed class ApplicationDbContext(
       DbContextOptions<ApplicationDbContext> options
   ) : IdentityDbContext<User>(options), IApplicationDbContext
    {
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<LineItem> LineItems { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Shipper> Shippers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        //dtos - tables won't be created in the database
        //this will be used for mapping the columns returned from the database to a DTO
        // eg await _context.Set<ProductOrderDto>().FromSqlRaw(sqlQuery).ToListAsync(cancellationToken)
        //define a modelbuilder for it and specify that it has no key below
        public DbSet<ProductOrderDto> ProductOrderDtos { get; set; }
        public DbSet<PriceOfItemsInOrdersDto> PriceOfItemsInOrdersDto { get; set; }
        public DbSet<OrderTotalPriceDto> OrderTotalPriceDto { get; set; }

        public DatabaseFacade Database => base.Database;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            /*
             * base.OnModelCreating(builder) ensures that the default configurations for ASP.NET Core Identity are applied 
             * to the database schema. 
             * Without calling this method, the Identity framework will not automatically configure its internal entity 
             * relationships, table structures, and keys,
             */
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            //i used these dtos in db select query projections
            builder.Entity<ProductOrderDto>().HasNoKey();
            builder.Entity<OrderTotalPriceDto>().HasNoKey();
            builder.Entity<PriceOfItemsInOrdersDto>().HasNoKey();


        }

    }
}
