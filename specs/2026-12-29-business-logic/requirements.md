# Business Logic — Requirements

- **Date:** 2026-12-29
- **Roadmap item:** #2
- **Status:** Done

## Summary

Add the business logic layer in `Cartly.Products.Core`:
- request and response DTOs
- Mapster mapping between the entity and the DTOs
- `IProductsService` / `ProductsService`, which sits on top of `IProductsRepository`
- FluentValidation validators for the add and update requests

No HTTP endpoints yet. Those are feature #4, which also calls the validators.

## User stories

- As the **API layer**, I want an `IProductsService` that takes and returns DTOs, so endpoints never touch the `Product` entity or the repository directly.
- As the **API layer**, I want ready-made validators for `ProductAddRequest` and `ProductUpdateRequest` so I can return detailed 400 errors.

## Functional requirements

### DTOs (`Core/DTOs`)

**FR-1** All three DTOs are immutable `record` types:

| DTO | Properties |
|---|---|
| `ProductAddRequest` | `string ProductName`, `string Category`, `double? UnitPrice`, `int? QuantityInStock` |
| `ProductUpdateRequest` | `Guid ProductID`, `string ProductName`, `string Category`, `double? UnitPrice`, `int? QuantityInStock` |
| `ProductResponse` | `Guid ProductID`, `string ProductName`, `string Category`, `double? UnitPrice`, `int? QuantityInStock` |

### Mapping (`Core/Mappings`)

**FR-2** `ProductMappingConfig : IRegister` defines:

| From | To | Notes |
|---|---|---|
| `ProductAddRequest` | `Product` | `ProductID` is ignored; the service sets it |
| `ProductUpdateRequest` | `Product` | Every field is copied, including `ProductID` |
| `Product` | `ProductResponse` | Every field is copied |

**FR-3** Mapping is used through Mapster's injectable `IMapper` (package `Mapster.DependencyInjection`), not the static `.Adapt<T>()`.

### Service contract (`Core/ServiceContracts`)

**FR-4** `IProductsService` has explicit methods. It does not take raw expressions, so callers never deal with the entity:

| Method | Returns | Behaviour |
|---|---|---|
| `GetProducts()` | `Task<List<ProductResponse>>` | All products |
| `GetProductByProductId(Guid productId)` | `Task<ProductResponse?>` | One product, or `null` |
| `SearchProducts(string searchString)` | `Task<List<ProductResponse>>` | Products whose `ProductName` **or** `Category` contains the search string |
| `AddProduct(ProductAddRequest request)` | `Task<ProductResponse>` | Creates the product and returns it |
| `UpdateProduct(ProductUpdateRequest request)` | `Task<ProductResponse?>` | Updates the product; `null` if it doesn't exist |
| `DeleteProduct(Guid productId)` | `Task<bool>` | `true` if deleted, `false` if it doesn't exist |

> **Superseded in part by feature #3 (Pagination):** `GetProducts` and `SearchProducts` become paged and return `PagedResult<ProductResponse>`. See `../2026-12-29-pagination/requirements.md` FR-7.

### Service implementation (`Core/Services`)

**FR-5** `ProductsService : IProductsService` depends only on `IProductsRepository` and `IMapper`.

**FR-6** `AddProduct` sets `ProductID = Guid.NewGuid()` before calling the repository.

**FR-7** `SearchProducts`:
- trims and lower-cases the search string, then calls `GetProductsByCondition(p => p.ProductName.ToLower().Contains(s) || p.Category.ToLower().Contains(s))`;
- is **case-insensitive**. PostgreSQL string comparison is case-sensitive, so both sides are lower-cased. EF translates this to `lower(...)`. Npgsql's `ILike` would also work, but it is provider-specific and Core must not depend on Npgsql;
- returns an **empty list** when the search string is empty or whitespace.

**FR-8** The service does **not** validate. Endpoints in #4 run the validators before calling it, as decided in `tech-stack.md`.

### Validators (`Core/Validators`)

**FR-9** `ProductAddRequestValidator : AbstractValidator<ProductAddRequest>`:

| Property | Rule | Message |
|---|---|---|
| `ProductName` | Not empty; max 100 characters | "Product name is required" / "…can't exceed 100 characters" |
| `Category` | Not empty; max 100 characters | "Category is required" / "…can't exceed 100 characters" |
| `UnitPrice` | If provided: ≥ 0 | "Unit price can't be negative" |
| `QuantityInStock` | If provided: ≥ 0 | "Quantity in stock can't be negative" |

**FR-10** `ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>` has the same rules as FR-9, plus `ProductID` must not be `Guid.Empty` ("Product ID is required").

The 100-character limits match the database columns from feature #1.

### Dependency injection

**FR-11** `AddCore()` registers:
- `IProductsService → ProductsService` (scoped)
- every validator in the Core assembly (`AddValidatorsFromAssembly`)
- Mapster: a `TypeAdapterConfig` that scans the Core assembly, registered as a singleton, plus `IMapper → ServiceMapper` (scoped)

## Non-functional requirements

- **NFR-1** Core still has **no** EF Core or database-provider dependency. It gains only `FluentValidation.DependencyInjectionExtensions`, `Mapster` and `Mapster.DependencyInjection`.
- **NFR-2** The build produces no new warnings.

## Acceptance criteria

- [x] AC-1: `dotnet build` succeeds with no new warnings.
- [x] AC-2: Core's package list matches NFR-1.
- [x] AC-3: The API starts, and `IProductsService`, both validators and `IMapper` all resolve from DI.
- [x] AC-4: Each method in FR-4 through FR-7 behaves as described. This is checked end to end through the endpoints in #4.
- [x] AC-5: Each validator rule in FR-9 and FR-10 behaves as described. This is checked end to end in #4.

## Out of scope

- HTTP endpoints and returning 400 responses (#4)
- Exception middleware (#5)
- Tests

## Decisions (2026-12-29)

1. The service uses explicit methods (FR-4), not expressions.
2. Price and quantity may be `0`; only negative values are rejected (FR-9).
3. A blank search returns an empty list (FR-7).
