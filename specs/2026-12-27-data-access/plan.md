# Data Access — Plan

- **Status:** Done — amended 2026-12-29

## Approach

- **Clean layering:** Core owns the entity and the repository contract; Infrastructure implements them with EF Core + Npgsql.
- **Fluent API instead of attributes:** keeps Core free of EF Core.
- **Seed data with `HasData`:** it becomes part of `InitialCreate`, so one `database update` gives you a ready-to-use table.
- **Manual migrations:** no `Migrate()` call in `Program.cs`.

## Packages

| Project | Package | Version |
|---|---|---|
| Infrastructure | `Npgsql.EntityFrameworkCore.PostgreSQL` | 9.0.x (latest 9.x) |
| Api | `Microsoft.EntityFrameworkCore.Design` | 9.0.x (`PrivateAssets=all`) |
| Local tool | `dotnet-ef` | 9.0.x |

## Files to add / change

| Project | File | Change |
|---|---|---|
| Core | `Entities/Product.cs` | **New**: entity |
| Core | `RepositoryContracts/IProductsRepository.cs` | **New**: contract |
| Infrastructure | `Cartly.Products.Infrastructure.csproj` | Add Npgsql |
| Infrastructure | `DbContext/ApplicationDbContext.cs` | **New**: DbSet, Fluent config, seed data |
| Infrastructure | `Repositories/ProductsRepository.cs` | **New**: implementation |
| Infrastructure | `DependencyInjection.cs` | Take `IConfiguration`; register DbContext and repository |
| Infrastructure | `Migrations/*_InitialCreate.cs` | **New**: generated |
| Api | `Cartly.Products.Api.csproj` | Add EF Core Design |
| Api | `Program.cs` | Pass `builder.Configuration` to `AddInfrastructure` |
| Root | `.config/dotnet-tools.json` | **New**: `dotnet-ef` local tool |

`appsettings*.json` are **not** touched. You add the connection string.

## Implementation steps

1. [x] Create `Product` and `IProductsRepository` in Core.
2. [x] Add the provider to Infrastructure; create `ApplicationDbContext` with the Fluent configuration and the `HasData` seed.
3. [x] Implement `ProductsRepository`.
4. [x] Update `AddInfrastructure(IConfiguration)`: register the DbContext (with a check for a missing connection string) and the repository. Update `Program.cs`.
5. [x] Add EF Core Design to Api; create the tool manifest and install `dotnet-ef`. Build.
6. [x] ⏸ **Pause:** you set up the database and add `ConnectionStrings:DefaultConnection`. The missing-connection-string check (FR-9) also runs at design time, so `migrations add` needs it.
7. [x] Generate the migration: `dotnet ef migrations add InitialCreate -p src/Cartly.Products.Infrastructure -s src/Cartly.Products.Api -o Migrations`. Review it against FR-1 and FR-6.
### Amendment steps (MySQL → PostgreSQL)

- [x] A1. Remove `Pomelo.EntityFrameworkCore.MySql`; add `Npgsql.EntityFrameworkCore.PostgreSQL` 9.0.x.
- [x] A2. `AddInfrastructure`: `UseMySql(...)` becomes `UseNpgsql(connectionString)`; remove `MySqlVersion`.
- [x] A3. Delete the MySQL migration files (`Migrations/*`). It was never applied, so it is safe to delete.
- [x] A4. ⏸ **Pause:** you start PostgreSQL and put a PostgreSQL connection string in `appsettings.json`.
- [x] A5. Generate `InitialCreate` again and review it against FR-1 and FR-6.

8. [x] You apply it: `dotnet ef database update -p src/Cartly.Products.Infrastructure -s src/Cartly.Products.Api`.
9. [x] Run the validation checklist.

## Sketch

```csharp
// Core/RepositoryContracts/IProductsRepository.cs
public interface IProductsRepository
{
    Task<IEnumerable<Product>> GetProducts();
    Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> condition);
    Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition);
    Task<Product> AddProduct(Product product);
    Task<Product?> UpdateProduct(Product product);
    Task<bool> DeleteProduct(Guid productId);
}
```

## Risks

- **Version alignment:** Npgsql 9.x matches EF Core 9.x; we pin both to the 9.x line.
- **Quoted identifiers:** PascalCase names need double quotes in raw SQL. EF handles this; it only matters when you query by hand.
- **The service is set to start manually:** the local `postgresql-x64-18` service must be started before running the API or `dotnet ef database update`.
