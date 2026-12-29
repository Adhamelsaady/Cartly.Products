# Tech Stack

> Status: **Ready for review**

## Runtime & language

| Item | Choice | Notes |
|---|---|---|
| Language | C# (nullable enabled, implicit usings) | |
| Framework | .NET 9 / ASP.NET Core | `net9.0` |
| API style | **Minimal APIs** | Endpoints grouped in a static `ProductAPIEndpoints` class (`MapProductAPIEndpoints()` extension on `IEndpointRouteBuilder`). The current `AddControllers()` / `MapControllers()` setup is removed. |
| API docs | **Swashbuckle.AspNetCore** (Swagger UI) | The .NET 9 template no longer ships Swagger UI. Swashbuckle replaces `Microsoft.AspNetCore.OpenApi`. |

## Solution structure & layering

The current project names stay. They map onto the assignment's layers like this:

| Project | Assignment layer | Contains | References |
|---|---|---|---|
| `Cartly.Products.Api` | API Layer | `ProductAPIEndpoints`, `ExceptionHandlingMiddleware`, CORS, Swagger, `Program.cs` | Core, Infrastructure |
| `Cartly.Products.Core` | Business Logic Layer | `Product` entity, `IProductsRepository`, DTOs, Mapster config, `IProductsService` / `ProductsService`, validators | — |
| `Cartly.Products.Infrastructure` | Data Access Layer | `ApplicationDbContext`, `ProductsRepository`, EF configuration, migrations | Core |

**Dependency rule:** Core depends on nothing. Infrastructure implements the interfaces Core defines (dependency inversion). The Api project wires everything together.

> Note: the assignment puts the entity and `IProductsRepository` in the DAL. Here they live in **Core**, so Core never references Infrastructure. The responsibilities are the same; only the place they live changes.

Each project exposes one extension in `DependencyInjection.cs`:
- `AddCore()`: services, validators, Mapster config
- `AddInfrastructure(IConfiguration)`: `ApplicationDbContext` (PostgreSQL), `ProductsRepository`

### Folder layout

```
Cartly.Products.Core/
  Entities/Product.cs
  RepositoryContracts/IProductsRepository.cs
  DTOs/ProductResponse.cs, ProductAddRequest.cs, ProductUpdateRequest.cs
  ServiceContracts/IProductsService.cs
  Services/ProductsService.cs
  Validators/ProductAddRequestValidator.cs, ProductUpdateRequestValidator.cs
  Mappings/ProductMappingConfig.cs
Cartly.Products.Infrastructure/
  DbContext/ApplicationDbContext.cs
  Repositories/ProductsRepository.cs
  Migrations/
Cartly.Products.Api/
  Endpoints/ProductAPIEndpoints.cs
  Middleware/ExceptionHandlingMiddleware.cs
```

## Data access

| Item | Choice | Notes |
|---|---|---|
| Database | **PostgreSQL 18** | Installed locally and set up by the developer. Replaces MySQL, which the assignment specifies (decision of 2026-12-29). |
| ORM | **EF Core 9** | |
| PostgreSQL provider | **Npgsql.EntityFrameworkCore.PostgreSQL 9.x** | |
| Schema management | **EF Core migrations, applied by hand** | Migrations in Infrastructure; `dotnet ef database update` with Api as the startup project; no auto-migrate at startup |
| Seed data | `HasData` in `ApplicationDbContext` | A few sample products, included in the migration |
| Connection string | `ConnectionStrings:DefaultConnection` in `appsettings` | Added by the developer. Format: `Host=localhost;Port=5432;Database=…;Username=…;Password=…` |

### Repository contract

| Method | Purpose |
|---|---|
| `GetProducts()` | All products |
| `GetProductsByCondition(Expression<Func<Product,bool>>)` | Products matching a condition (used for search) |
| `GetProductByCondition(Expression<Func<Product,bool>>)` | A single product or `null` |
| `AddProduct(Product)` | Insert, returns the saved entity |
| `UpdateProduct(Product)` | Update, returns `null` if not found |
| `DeleteProduct(Guid)` | Returns `true` if deleted, `false` if not found |

All methods are `async` (`Task<…>`).

## Cross-cutting

| Item | Choice | Notes |
|---|---|---|
| Validation | **FluentValidation** (`FluentValidation.DependencyInjectionExtensions`) | Endpoints call `IValidator<T>` explicitly; failures return `Results.ValidationProblem(errors)`, which is a 400 with a field-to-messages dictionary |
| Mapping | **Mapster** | `TypeAdapterConfig` registered in `AddCore()`; entity ↔ DTO with `.Adapt<T>()` |
| Error handling | Custom `ExceptionHandlingMiddleware` | Registered first in the pipeline; logs with `ILogger`; returns 500 with a generic `ProblemDetails` JSON body (no exception details) |
| Pagination | Offset (`pageNumber`, `pageSize`); `PaginationParameters` / `PagedResult<T>` in `Core/Common` | Default 10, max 50; invalid values return 400; fixed order `ProductName`, `ProductID`; `COUNT` + `LIMIT/OFFSET` in SQL |
| Logging | Built-in `ILogger` | |
| CORS | Named policy allowing `http://localhost:4200` | Any header, any method |

## Testing

No automated tests, by decision. Verification is manual:
- `Cartly.Products.Api.http` covers every endpoint and the error cases
- Swagger UI
- Each feature's `validation.md` lists its checks

## Build & deploy

| Item | Choice |
|---|---|
| Run locally | `dotnet run --project src/Cartly.Products.Api` |
| Container | **Out of scope for now.** The existing `Dockerfile` stays untouched. |
