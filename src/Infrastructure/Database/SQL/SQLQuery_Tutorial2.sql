select Name, TotalEmployee from (
	select dbo.Department.Name, COUNT(*) as TotalEmployee
	from Employee 
	join Department on Employee.DepartmentId = Department.Id
	Group by Department.Name
) as DepartmentEmployeeCount
where TotalEmployee >= 2 

 With DepartmentEmployeeCount(DepartmentName, DepartmentId, TotalEmployees)
 as
 (
 select Department.Name, Employee.DepartmentId, COUNT(*) as TotalEmployees
 from Employee
 join Department on Employee.DepartmentId = Department.Id
 Group by Department.Name, Employee.DepartmentId
 )

 select DepartmentName, TotalEmployees from DepartmentEmployeeCount
 where TotalEmployees >= 2

SELECT SupplierName
FROM Suppliers
WHERE EXISTS (SELECT ProductName FROM Products WHERE Products.SupplierID = Suppliers.supplierID);


--the HAVING clause was added to SQL because the WHERE keyword cannot be used with aggregate functions.
--list the number of customers in each country. Only include countries with more than 5 customers:

--list the number of employees in each department, only include departments with more than one employee
SELECT COUNT(Id) as EmployeeId, DepartmentId
FROM Employee
GROUP BY DepartmentId
HAVING COUNT(Id) > 1;


 With DepartmentEmployeeCount(DepartmentName, DepartmentId, TotalEmployees)
 as
 (
 select Department.Name, Employee.DepartmentId, COUNT(*) as TotalEmployees
 from Employee
 join Department on Employee.DepartmentId = Department.Id
 Group by Department.Name, Employee.DepartmentId
 )

 select DepartmentName, TotalEmployees from DepartmentEmployeeCount
 where TotalEmployees >= 2

