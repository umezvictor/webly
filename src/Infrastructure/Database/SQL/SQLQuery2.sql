select * from Employee

-- Common Table Expression (CTE) to rank rows based on 'Name'
delete e1
from Employee e1
join Employee e2
on e1.Name = e2.Name and e1.Id > e2.Id
