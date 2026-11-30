# MyExpenses

Full-stack personal expense tracker built with ASP.NET Core (.NET 10), Angular and SQL Server, following Clean Architecture.

#### Description: 

This is a individual project, to manage mi personal expenses. The main idea is to be able to save any expense in any place 
from anywhere, using a web page or my phone. 
Why? Because I am a very organized with my money but maybe family is not, and because I hate ads. 
I hope develop more modules in this application to manage my personal stock portfolio.

#### Tecnologies:

- .NET 10 / C#
- SQL Server
- Git
- Angular
- xUnit

#### Structure:

- Solution
  - Unit Tests 
  -  Integration Tests
  - API
  - Application
  - Domain
  - Infrastructure
	
#### Status:

Working on my favorite part: Domain layer.

## Performance

The movements list filters by user and date range, sorted by date, with pagination.
With 200,000 test movements spread across 50 users, the query scanned the whole table.

| Paged movements list | Before | After |
| --- | --- | --- |
| Logical reads (Movements) | 2,693 | 71 |
| Access operator | Clustered Index Scan | Index Seek |
| Sort operator | Yes (11% of cost) | No |
| Row estimate | 116 actual vs 1,622 estimated | 20 actual vs 20 estimated |

**Solution:** a composite index `(UserId, Date)` including `MovementType`, `Amount` and `CategoryId`.

- The paged list reads only the 20 rows it needs, already in order, so the sort disappeared.
- The monthly summary stored procedure (`usp_GetMonthlySummary`) uses the same index with an Index Seek and no key lookups: the included columns fully cover it.
- The index replaced the original foreign-key index on `UserId`, so one index serves both queries.
- It is defined in the EF Core configuration, so it is versioned with the migrations.