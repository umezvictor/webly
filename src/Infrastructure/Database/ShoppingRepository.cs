using Application.Abstractions.Data;
using Domain.Shopping;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Infrastructure.Database
{
    public class ShoppingRepository(ApplicationDbContext _context) : IShoppingRepository
    {
        public async Task<List<Product>> GetAllProducts(CancellationToken cancellationToken)
        {
            var products = await _context.Products
                .FromSqlRaw("SELECT * FROM Products").Select(p => new Product
                {
                    ProductId = p.ProductId,
                    Unit = p.Unit,
                    Price = p.Price,
                }).ToListAsync(cancellationToken);

            return products;
        }
        public async Task<List<ProductOrderDto>> GetAllProductsAndLineItems(CancellationToken cancellationToken)
        {
            string sqlQuery = @"
                   SELECT Orders.OrderDate, Orders.OrderId, Products.ProductName, Products.Unit, Products.Price 
                   FROM Orders
                   LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
                   LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
                   WHERE Orders.UserId = '698a3da6-5cd6-42ad-b435-4762914c8177'
                   ORDER BY Orders.OrderDate DESC";

            //here i set the context to ProductOrderDto because there's no ProductOrderDto table in the database
            var orders = await _context.Set<ProductOrderDto>()
         .FromSqlRaw(sqlQuery)
         .ToListAsync(cancellationToken);

            return orders;

            //this is the LINQ query equivalent of the SQL query below
            //var orders = await _context.Orders
            //    .Include(o => o.OrderDetails)
            //    .ThenInclude(li => li.Product)
            //    .Where(o => o.UserId == "698a3da6-5cd6-42ad-b435-4762914c8177")
            //    .OrderByDescending(o => o.OrderDate)
            //    .Select(o => new ProductOrderDto
            //    {
            //        OrderDate = o.OrderDate,
            //        OrderId = o.OrderId,
            //        ProductName = o.OrderDetails.Select(li => li.Product.ProductName).FirstOrDefault(),
            //        Unit = o.OrderDetails.Select(li => li.Product.Unit).FirstOrDefault(),
            //        Price = o.OrderDetails.Select(li => li.Product.Price).FirstOrDefault()
            //    })
            //    .ToListAsync(cancellationToken);
        }

        // total price of all the items ordered by customers
        public async Task<List<PriceOfItemsInOrdersDto>> GetTotalPriceOfAllItemsOrderedByCustomers(CancellationToken cancellationToken)
        {
            string sqlQuery = @"
                    select  Orders.Orderid, Products.ProductName, Products.Price, LineItems.Quantity, 
                           (Products.Price * LineItems.Quantity) AS TotalPrice
                    FROM Orders 
                    LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
                    LEFT JOIN Products ON Products.ProductId = LineItems.ProductId";

            var orders = await _context.Set<PriceOfItemsInOrdersDto>()
         .FromSqlRaw(sqlQuery)
         .ToListAsync(cancellationToken);

            return orders;
        }

        public async Task<List<PriceOfItemsInOrdersDto>> GetTotalPriceOfEachItemInAnOrder(CancellationToken cancellationToken)
        {
            string sqlQuery = @"
                    select  Orders.OrderId, Products.ProductName, Products.Price, LineItems.Quantity, 
                    (Products.Price * LineItems.Quantity) AS TotalPrice
                    FROM Orders 
                    LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
                    LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
                    WHERE Orders.OrderId = 10";

            var orders = await _context.Set<PriceOfItemsInOrdersDto>()
         .FromSqlRaw(sqlQuery)
         .ToListAsync(cancellationToken);

            return orders;
        }


        public async Task<OrderTotalPriceDto> GetOrderTotalPriceDto(CancellationToken cancellationToken)
        {
            string sqlQuery = @"
                    select Orders.OrderId, SUM(Products.Price * LineItems.Quantity) AS TotalPrice
                    FROM Orders 
                    LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
                    LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
                    WHERE Orders.OrderId = 10
                    GROUP BY Orders.OrderId";

            var orders = await _context.Set<OrderTotalPriceDto>()
         .FromSqlRaw(sqlQuery)
         .SingleOrDefaultAsync(cancellationToken);

            return orders!;
        }
    }
}

/*
 --1 total price of each of the items that has been ordered by customers
select  Orders.Orderid, Products.ProductName, Products.Price, LineItems.Quantity, 
       (Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId

--2 total price of each item in an order - a single order
select  Orders.Orderid, Products.ProductName, Products.Price, LineItems.Quantity, 
       (Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
WHERE Orders.OrderId = 10

--3 calculate the total price all the items in an order - i.e how much it costs in total
select Orders.OrderId, SUM(Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
WHERE Orders.OrderId = 10
GROUP BY Orders.OrderId

--4 calculate the total price all the items in each order - i.e how much each order costs in total
SELECT Orders.OrderId, SUM(Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
GROUP BY Orders.OrderId

5 SELECT SUM(Quantity)
FROM OrderDetails;


6 --number of items in each order
SELECT COUNT(LineItemId) AS ItemCount, OrderId
FROM LineItems
GROUP BY OrderId;
 */