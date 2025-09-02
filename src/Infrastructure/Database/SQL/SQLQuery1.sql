SELECT Orders.OrderDate, Products.ProductName, Products.Unit, Products.Price 
FROM Orders
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
ORDER BY Orders.OrderDate DESC

SELECT Orders.OrderDate, Orders.OrderId, Products.ProductName, Products.Unit, Products.Price 
                FROM Orders
                LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
                LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
                WHERE Orders.UserId = '698a3da6-5cd6-42ad-b435-4762914c8177'
                ORDER BY Orders.OrderDate DESC

-- total price of each of the items that has been ordered by customers
select  Orders.Orderid, Products.ProductName, Products.Price, LineItems.Quantity, 
       (Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId

-- total price of each item in an order - a single order
select  Orders.Orderid, Products.ProductName, Products.Price, LineItems.Quantity, 
       (Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
WHERE Orders.OrderId = 10

-- calculate the total price all the items in an order - i.e how much it costs in total
select Orders.OrderId, SUM(Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
WHERE Orders.OrderId = 10
GROUP BY Orders.OrderId

-- calculate the total price all the items in each order - i.e how much each order costs in total
SELECT Orders.OrderId, SUM(Products.Price * LineItems.Quantity) AS TotalPrice
FROM Orders 
LEFT JOIN LineItems ON Orders.OrderId = LineItems.OrderId
LEFT JOIN Products ON Products.ProductId = LineItems.ProductId
GROUP BY Orders.OrderId

SELECT SUM(Quantity)
FROM OrderDetails;


--number of items in each order
SELECT COUNT(LineItemId) AS ItemCount, OrderId
FROM LineItems
GROUP BY OrderId;
