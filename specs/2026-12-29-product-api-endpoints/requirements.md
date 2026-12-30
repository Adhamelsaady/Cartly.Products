# Product API Endpoints — Requirements

- **Date:** 2026-12-29
- **Roadmap item:** #4
- **Status:** Draft — awaiting review

## Summary

Expose the product service over HTTP with **Minimal APIs**. A static `ProductAPIEndpoints` class maps all 6 routes from the roadmap's endpoint contract under `/api/products`. Each route validates its input with FluentValidation and returns **400** with field-level errors when it's invalid, **404** when the product doesn't exist, and the success codes in the contract. The leftover Controllers setup (`AddControllers()` / `MapControllers()`) is removed.

Builds on #2 (service, DTOs, validators) and #3 (pagination). Global exception handling (#5) and Swagger/CORS (#6) are not part of this feature.

## User stories

- As the **Angular frontend**, I want REST endpoints to list, search, create, update and delete products, so I can build the product screens.
- As a **client developer**, I want invalid requests to return 400 with a message per field, so I can show the errors next to the right input.

## Functional requirements

### Wiring (`Cartly.Products.Api`)

**FR-1** `Endpoints/ProductAPIEndpoints.cs`: a `public static class ProductAPIEndpoints` with one extension method, `IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)`. It creates a route group `app.MapGroup("/api/products")` and maps every route on it.

**FR-2** `Program.cs`: remove `AddControllers()`, `MapControllers()` and `UseAuthorization()` (no auth in this service). Call `app.MapProductAPIEndpoints()`. Remove the empty `Controllers/` folder. `AddOpenApi()` / `MapOpenApi()` stay until #6 replaces them with Swashbuckle.

**FR-3** Handlers use **`TypedResults`** with `Results<…>` union return types (e.g. `Task<Results<Ok<ProductResponse>, NotFound<ProblemDetails>>>`), so the response types are known to OpenAPI/Swagger in #6.

### Routes

**FR-4** All routes, matching the roadmap contract:

| Method | Route | Input | Validation | Success | Errors |
|---|---|---|---|---|---|
| GET | `/api/products` | query `pageNumber` (default 1), `pageSize` (default 10) | `PaginationParametersValidator` | 200 `PagedResult<ProductResponse>` | 400 |
| GET | `/api/products/search/product-id/{productId:guid}` | route | route constraint | 200 `ProductResponse` | 404 |
| GET | `/api/products/search/{searchString}` | route + query `pageNumber`, `pageSize` | `PaginationParametersValidator` | 200 `PagedResult<ProductResponse>` | 400 |
| POST | `/api/products` | body `ProductAddRequest` | `ProductAddRequestValidator` | 201 `ProductResponse` + `Location` | 400 |
| PUT | `/api/products` | body `ProductUpdateRequest` (ID in body) | `ProductUpdateRequestValidator` | 200 `ProductResponse` | 400, 404 |
| DELETE | `/api/products/{productId:guid}` | route | route constraint | 204 No Content | 404 |

**FR-5** Endpoint names (via `.WithName(...)`), used for `Location` and later by Swagger:

| Route | Name |
|---|---|
| GET list | `GetProducts` |
| GET by ID | `GetProductByProductId` |
| GET search | `SearchProducts` |
| POST | `AddProduct` |
| PUT | `UpdateProduct` |
| DELETE | `DeleteProduct` |

**FR-6** POST returns `201 Created` with `Location: /api/products/search/product-id/{newId}` (built with `TypedResults.CreatedAtRoute(..., "GetProductByProductId", new { productId })`) and the created `ProductResponse` as the body.

**FR-7** The search route keeps the service rules from #2/#3: trimmed, case-insensitive, name **or** category. A blank (whitespace-only, e.g. `%20`) search string returns 200 with an empty page.

### Validation responses

**FR-8** Each handler resolves `IValidator<T>` from DI and calls `ValidateAsync` **before** calling the service. On failure it returns `TypedResults.ValidationProblem(result.ToDictionary())`: status 400, `application/problem+json`, with `errors` mapping each property name to its messages:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "ProductName": ["Product name is required"], "UnitPrice": ["Unit price can't be negative"] }
}
```

The messages are the ones defined in #2 and #3; this feature adds none.

**FR-9** A malformed or missing JSON body, or a non-numeric `pageNumber`/`pageSize`, is rejected by ASP.NET Core's own binding with **400** before the handler runs. A non-GUID `productId` doesn't match the route constraint, so it returns **404**.

### Not-found responses

**FR-10** ❓ *(see open question 1)* GET by ID, PUT and DELETE return **404** when the product doesn't exist, with a `ProblemDetails` body: `title` "Product not found", `detail` "Product with ID {id} was not found".

### Manual test file

**FR-11** `Cartly.Products.Api.http` contains a request for every route plus the error cases in the acceptance criteria (invalid paging, invalid body, unknown ID), so the feature can be checked by hand.

## Non-functional requirements

- **NFR-1** The Api project keeps no business rules: handlers only validate, call `IProductsService`, and turn the result into an HTTP response.
- **NFR-2** No new NuGet packages. FluentValidation comes through the Core project reference.
- **NFR-3** `dotnet build` produces no new warnings.
- **NFR-4** JSON uses the ASP.NET Core defaults (camelCase property names), as in the #3 example response.

## Acceptance criteria

All against the real PostgreSQL database with the 5 seed products.

- [ ] AC-1: `dotnet build` succeeds with no new warnings; `Program.cs` has no `AddControllers` / `MapControllers`.
- [ ] AC-2: `GET /api/products` → 200, `totalCount` 5, `pageSize` 10, 5 items.
- [ ] AC-3: `GET /api/products?pageNumber=2&pageSize=2` → 200, 2 items, `hasPreviousPage` true, `hasNextPage` true.
- [ ] AC-4: `GET /api/products?pageSize=51` → 400, `errors.PageSize` = ["Page size must be between 1 and 50"]; `?pageNumber=0` → 400, `errors.PageNumber`.
- [ ] AC-5: `GET /api/products/search/product-id/{seed id}` → 200 with that product; a random GUID → 404; `/search/product-id/abc` → 404.
- [ ] AC-6: `GET /api/products/search/ELEC?pageSize=1` → 200, 1 item, `totalCount` 2; `/search/%20` → 200, `totalCount` 0.
- [ ] AC-7: `POST /api/products` with a valid body → 201, `Location` ends with `/api/products/search/product-id/{new id}`, and GET on that location returns the product.
- [ ] AC-8: `POST` with `productName` "" and `unitPrice` -1 → 400 with `errors.ProductName` and `errors.UnitPrice`; nothing is inserted (count stays the same).
- [ ] AC-9: `POST` with malformed JSON → 400.
- [ ] AC-10: `PUT /api/products` with the created product's ID and a new name → 200 with the new name; with a random ID → 404; with an empty `productID` → 400 with `errors.ProductID`.
- [ ] AC-11: `DELETE /api/products/{created id}` → 204; deleting it again → 404.
- [ ] AC-12: After the checks, the products table holds exactly the 5 seed products, unchanged.

## Out of scope

- Global exception handling / 500 responses (#5)
- Swagger UI, Swashbuckle and CORS (#6)
- Authentication and authorization
- Automated tests (project decision)
- API versioning, rate limiting, `PATCH`

## Open questions

1. **404 body.** (a) **`ProblemDetails`** with title "Product not found" and a detail naming the ID *(recommended: consistent with the 400 bodies, and the Angular client can show `detail`)*; (b) empty 404 body (`TypedResults.NotFound()`).
2. **How handlers run validation.** (a) **Explicit `IValidator<T>` call in each handler** *(recommended: what `tech-stack.md` already says, and the easiest to read for the assignment)*; (b) a reusable `ValidationFilter<T>` endpoint filter added with `.AddEndpointFilter<…>()`, which removes the repetition but hides the check from the handler.
