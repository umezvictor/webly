
--get the department name and total number of employees in each deartment
--the result should only include those departments with two or more employees
--tip: once you see things like get the total number of something in each something 
--just think of using GROUP BY
--and aggregate functions like COUNT, SUM, AVG, MIN, MAX

/**
--join and inner join returns the same result
 *The GROUP BY statement: groups rows that have the same values into summary 
 rows, like "find the number of customers in each country".
 */

--using views - views are saved in the database and can be reused
CREATE VIEW vWDepartmentEmployeeCount
as
select dbo.Department.Name, dbo.Employee.DepartmentId, COUNT(*) as TotalEmployee
from Employee 
join Department on Employee.DepartmentId = Department.Id
Group by Department.Name, Employee.DepartmentId;
--run the above query to create the view before running the below select statement
select Name, TotalEmployee from vWDepartmentEmployeeCount
where TotalEmployee >= 2

--using a derived table - this isnt saved in the database
select Name, TotalEmployee from (
	select dbo.Department.Name, COUNT(*) as TotalEmployee
	from Employee 
	join Department on Employee.DepartmentId = Department.Id
	Group by Department.Name
) as DepartmentEmployeeCount
where TotalEmployee >= 2 

--using temp table to achieve the same result - closes when session ends
select Department.Name, Employee.DepartmentId, COUNT(*) as TotalEmployees
into #DepartmentEmployeeCount
from Employee
join Department on Employee.DepartmentId = Department.Id
Group by Department.Name, Employee.DepartmentId

select Name, TotalEmployees from #DepartmentEmployeeCount
where TotalEmployees >= 2

Drop table #DepartmentEmployeeCount ---drop temp table


--using a table variable to achieve the same result
--table variables can be passed to stored procedures
--define the table properties and data type
declare @DepartmentEmployeeCount table (Name varchar(50), DepartmentId int, TotalEmployees int)
--insert data into the table 
insert into @DepartmentEmployeeCount
select Department.Name, Employee.DepartmentId, COUNT(*) as TotalEmployees
from Employee
join Department on employee.DepartmentId = Department.Id
Group by Department.Name, Employee.DepartmentId

select Name, TotalEmployees from @DepartmentEmployeeCount
where TotalEmployees >= 2

--the advantage of table variable is that you don't have to drop it like temp variable


--using a common table expression (CTE) to achieve the same result
/**
A CTE can be thought of as a temporary result set that is defined within the 
execution scope of a single SELECT, INSERT, UPDATE, or DELETE or create view statement.
it is similar to a derived table, in that it is not stored as an object and lasts only 
for the duration of the query.

for short: it is a temporary result set that can be referenced within a 
SELECT, INSERT, UPDATE, or DELETE statement, that immediately follows the cte.

syntax:
WITH CTE_Name (Column1, Column2, ...)
AS(
	SELECT Column1, Column2, ...
	FROM TableName
	WHERE condition
	)
	select column1, column2, ... 
	from CTE_Name
	where condition
 */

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

 --cte example 2
 --get total number of employees by department id

 with EmployeeCount(DepartmentId, TotalEmployees)
 as
 (
 -- Count the total number of employees for each department id
	select DepartmentId, COUNT(*) as TotalEmployees 
	from Employee
	group by DepartmentId
 )
 --to get the name of the department, we need to join with the Department table
 select Department.Name, TotalEmployees
 from Department
 join EmployeeCount on Department.Id = EmployeeCount.DepartmentId
 order by TotalEmployees


-- Delete duplicate rows using self-join
--deletes the row with the higher ID, keeping only the first occurrence of each name.
delete e1
from Employee e1
join Employee e2
on e1.Name = e2.Name and e1.Id > e2.Id


