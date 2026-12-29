# Data Access — Requirements

- **Date:** 2026-12-27
- **Roadmap item:** #1
- **Status:** Approved

## Summary

Build the persistence foundation of the Products service: the `Product` entity, the repository contract, an EF Core `ApplicationDbContext` on MySQL, the repository implementation, DI registration, and an initial migration that includes a little seed data. No business logic and no endpoints yet; those are features #2 and #3.

## User stories

- As the **business logic layer**, I want an `IProductsRepository` abstraction so I can read and write products without knowing about EF Core or MySQL.
- As a **developer**, I want an EF Core migration I can apply by hand to create the `Products` table with sample data.

## Prerequisite (owner: you)

A running MySQL 8.x instance and a connection string in `ConnectionStrings:DefaultConnection` (appsettings). This is needed before the migration step; see plan step 6.

## Functional requirements

### Entity (Core)

**FR-1** Define a `Product` entity in `Cartly.Products.Core/Entities`:

| Property | C# type | DB column | Constraint |
|---|---|---|---|
| `ProductID` | `Guid` | `char(36)` | Primary key |
| `ProductName` | `string` | `varchar(100)` | Required |
| `Category` | `string` | `varchar(100)` | Required |
| `UnitPrice` | `double?` | `double` | Nullable |
| `QuantityInStock` | `int?` | `int` | Nullable |

**FR-2** The entity has no EF Core attributes. All mapping lives in Infrastructure, so Core stays free of EF Core.

### Repository contract (Core)

**FR-3** Define `IProductsRepository` in `Cartly.Products.Core/RepositoryContracts`. Every method is async:

| Method | Returns | Behaviour |
|---|---|---|
| `GetProducts()` | `Task<IEnumerable<Product>>` | All products |
| `GetProductsByCondition(Expression<Func<Product,bool>>)` | `Task<IEnumerable<Product>>` | Every product matching the condition |
| `GetProductByCondition(Expression<Func<Product,bool>>)` | `Task<Product?>` | First match, or `null` |
| `AddProduct(Product)` | `Task<Product>` | Inserts and returns the saved product |
| `UpdateProduct(Product)` | `Task<Product?>` | Updates by `ProductID`; `null` if it doesn't exist |
| `DeleteProduct(Guid)` | `Task<bool>` | `true` if deleted, `false` if it doesn't exist |

**FR-4** The repository does **not** generate `ProductID`. The caller (the service in #2) sets it.

### DbContext (Infrastructure)

**FR-5** `ApplicationDbContext : DbContext` in `Cartly.Products.Infrastructure/DbContext`, exposing `DbSet<Product> Products`, mapped to the table `Products`. The column configuration from FR-1 uses the Fluent API in `OnModelCreating`.

### Seed data

**FR-6** Seed 5 products through `HasData` in `OnModelCreating`, with fixed GUIDs so the migration is deterministic:

| ProductID | ProductName | Category | UnitPrice | QuantityInStock |
|---|---|---|---|---|
| `1a2b3c4d-0001-4000-8000-000000000001` | Wireless Mouse | Electronics | 25.99 | 150 |
| `1a2b3c4d-0002-4000-8000-000000000002` | Mechanical Keyboard | Electronics | 89.50 | 75 |
| `1a2b3c4d-0003-4000-8000-000000000003` | Office Chair | Furniture | 199.00 | 20 |
| `1a2b3c4d-0004-4000-8000-000000000004` | Coffee Mug | Kitchen | 9.99 | 300 |
| `1a2b3c4d-0005-4000-8000-000000000005` | Running Shoes | Sports | 120.00 | 40 |

### Repository implementation (Infrastructure)

**FR-7** `ProductsRepository : IProductsRepository` in `Cartly.Products.Infrastructure/Repositories`.
- Reads use `AsNoTracking()`.
- `UpdateProduct` loads the existing row by ID, copies `ProductName`, `Category`, `UnitPrice` and `QuantityInStock`, and saves.
- `DeleteProduct` uses `ExecuteDeleteAsync` and returns whether at least one row was affected.

### Dependency injection

**FR-8** The signature changes to `AddInfrastructure(this IServiceCollection, IConfiguration)`. It registers:
- `ApplicationDbContext` via `UseMySql(connectionString, MySqlServerVersion 8.4)`. The server version is explicit, not `AutoDetect`, so the app and `dotnet ef migrations add` don't need a live database.
- `IProductsRepository → ProductsRepository` as **scoped**.

**FR-9** The connection string is read from `ConnectionStrings:DefaultConnection`. If it is missing or empty, startup fails with a clear message.

**FR-10** `Program.cs` calls `builder.Services.AddInfrastructure(builder.Configuration)`.

### Migrations

**FR-11** An initial migration `InitialCreate` lives in `Cartly.Products.Infrastructure/Migrations`, generated with Api as the startup project. It creates the table and inserts the seed rows.

**FR-12** `dotnet-ef` is pinned as a **local tool** (`.config/dotnet-tools.json`).

**FR-13** Migrations are **applied by hand** (`dotnet ef database update`). The app does **not** migrate at startup.

### Configuration

**FR-14** The connection string is **not** written by this feature. You add `ConnectionStrings:DefaultConnection` to appsettings once MySQL is set up.

## Non-functional requirements

- **NFR-1** Core gets **no** new package references. EF Core and Pomelo are referenced only by Infrastructure, plus `Microsoft.EntityFrameworkCore.Design` in Api for tooling.
- **NFR-2** All package versions stay on the .NET 9 line (EF Core 9.x, Pomelo 9.x).
- **NFR-3** The build produces no new warnings.

## Acceptance criteria

- [ ] AC-1: `dotnet build` succeeds for the whole solution.
- [ ] AC-2: `Cartly.Products.Core.csproj` has no EF Core or MySQL package reference.
- [ ] AC-3: The `InitialCreate` migration exists. It creates `Products` as in FR-1 and inserts the 5 seed rows from FR-6.
- [ ] AC-4: After `dotnet ef database update`, the `Products` table exists in MySQL with the 5 seed rows.
- [ ] AC-5: With a valid connection string, the API starts without errors.
- [ ] AC-6: With no connection string, the API fails at startup with a clear message.

## Out of scope

- DTOs, services, validation, mapping (#2)
- Endpoints and removing Controllers (#3)
- Docker / docker-compose
- Applying migrations automatically
- Tests
