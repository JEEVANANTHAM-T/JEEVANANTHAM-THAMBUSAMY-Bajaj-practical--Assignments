# Bajaj Corporate Events API — Extended implementation

## Implemented scheme

Database: `BajajEventsDb`

Included entities:
- Organization
- Department
- Employee
- EventCategory
- Venue
- Event
- EventSession
- EventRegistration
- EventFeedback
- User
- Role

Explicitly excluded:
- EventTeam
- EventTargetAudience

`EventSession` is implemented once. Employee has `Designation` and a unique `UserId`; Employee does not contain `Role` or `RoleId`. Role remains related to User.

## Architecture retained

- `Bajaj.corporate.Events.Api`: controllers, Program.cs, API versioning
- `Bajaj.corporate.Events.Application`: separate entity services, contracts, pagination models
- `Bajaj.corporate.Events.Domain`: entities and enums
- `Bajaj.corporate.Events.Dal`: EF Core DbContext
- `Bajaj.corporate.Events.Infrastructure`: generic common repository and pagination/sorting repository

CRUD operations use `ICommonRepository<T>` + `CommonRepository<T>` and a separate service for each entity.
Pagination and sorting use `IPaginationSortingRepository<T>` + `PaginationSortingRepository<T>` and `PaginationSortingService<T>`.

## Pagination and sorting

Every entity controller provides:
`GET /api/v1.0/{Controller}/paged?pageNumber=1&pageSize=10&sortBy=Name&sortDirection=asc`

- pageNumber starts at 1
- pageSize is limited to 1..200
- sortDirection is `asc` or `desc`
- sortBy must be a property on that entity
- response contains Items, PageNumber, PageSize, TotalRecords, TotalPages, HasPreviousPage, HasNextPage

Example:
`GET /api/v1.0/Events/paged?pageNumber=2&pageSize=5&sortBy=StartDateTime&sortDirection=desc`

## Setup

1. Open `Bajaj.Corporate.slnx` in Visual Studio with the .NET 10 SDK.
2. Update `ConnectionStrings:APiConStr` in `Bajaj.corporate.Events.Api/appsettings.json` for your SQL Server instance. Do not commit production credentials.
3. Because the entity schema has changed substantially, regenerate migrations from the new model. The old migrations describe only the former User/Role model and must not be applied as if they represented this new complete schema.
4. From the solution folder, run:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCorporateEventsSchema --project Bajaj.corporate.Events.Dal --startup-project Bajaj.corporate.Events.Api --output-dir Migrations
dotnet ef database update --project Bajaj.corporate.Events.Dal --startup-project Bajaj.corporate.Events.Api
```

If `BajajEventsDb` already contains the previous User/Role schema, back it up first. For a development database that can be recreated, drop/recreate it before applying the new initial migration. For a database that must retain data, create a deliberate incremental migration instead.

## Notes / next hardening tasks

- The controllers expose CRUD and paged reads. Add DTOs for all entities before production, rather than binding EF entities directly.
- User responses omit Password. Password update/login should be implemented through dedicated DTOs and authentication workflows.
- JWT authentication/authorization is not included in the original project and has not been invented here.
- Validate cross-organization consistency (e.g. Employee.DepartmentId must belong to Employee.OrganizationId) in services before production.
- Review cascade/restrict delete policies against your business retention requirements.
- `CreatedAtAction` and all routes should be integration-tested under all three configured API version readers.
