# Data Access — Plan

- **Status:** Approved

## Approach

- **Clean layering:** Core owns the entity and the repository contract; Infrastructure implements them with EF Core + Pomelo.
- **Fluent API instead of attributes:** keeps Core free of EF Core.
- **Explicit `MySqlServerVersion(8.4)`:** avoids `ServerVersion.AutoDetect`, which opens a connection at startup.
- **Seed data with `HasData`:** it becomes part of `InitialCreate`, so one `database update` gives you a ready-to-use table.
- **Manual migrations:** no `Migrate()` call in `Program.cs`.

## Packages

| Project | Package | Version |
|---|---|---|
| Infrastructure | `Pomelo.EntityFrameworkCore.MySql` | 9.0.x (latest 9.x) |
| Api | `Microsoft.EntityFrameworkCore.Design` | 9.0.x (`PrivateAssets=all`) |
| Local tool | `dotnet-ef` | 9.0.x |

## Files to add / change

| Project | File | Change |
|---|---|---|
| Core | `Entities/Product.cs` | **New**: entity |
| Core | `RepositoryContracts/IProductsRepository.cs` | **New**: contract |
| Infrastructure | `Cartly.Products.Infrastructure.csproj` | Add Pomelo |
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
2. [x] Add Pomelo to Infrastructure; create `ApplicationDbContext` with the Fluent configuration and the `HasData` seed.
3. [x] Implement `ProductsRepository`.
4. [x] Update `AddInfrastructure(IConfiguration)`: register the DbContext (with a check for a missing connection string) and the repository. Update `Program.cs`.
5. [x] Add EF Core Design to Api; create the tool manifest and install `dotnet-ef`. Build.
6. [x] ⏸ **Pause:** you set up MySQL and add `ConnectionStrings:DefaultConnection`. The missing-connection-string check (FR-9) also runs at design time, so `migrations add` needs it.
7. [x] Generate the migration: `dotnet ef migrations add InitialCreate -p src/Cartly.Products.Infrastructure -s src/Cartly.Products.Api -o Migrations`. Review it against FR-1 and FR-6.
8. [ ] You apply it: `dotnet ef database update -p src/Cartly.Products.Infrastructure -s src/Cartly.Products.Api`.
9. [ ] Run the validation checklist.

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

- **Pomelo lags behind EF Core releases:** we pin both to the 9.x line.
- **`Guid` storage:** Pomelo maps `Guid` to `char(36)` by default. This is readable and fine for this scale.
- **MySQL version mismatch:** if your MySQL isn't 8.x, update the `MySqlServerVersion` in `AddInfrastructure`.
