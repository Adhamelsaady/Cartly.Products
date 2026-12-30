# Product API Endpoints — Plan

- **Status:** Draft — awaiting review

## Approach

- **Minimal APIs, one route group.** `MapGroup("/api/products")` keeps the prefix in one place; every route is mapped on the group inside `ProductAPIEndpoints.MapProductAPIEndpoints()`, as `tech-stack.md` requires.
- **Handlers as private static methods** in `ProductAPIEndpoints` (not inline lambdas), so each route reads as a small named function and the map calls stay a compact table.
- **`TypedResults` + `Results<…>`** return types: compile-time checked status codes, and Swagger (#6) picks up the response types without extra `.Produces(...)` calls.
- **Validation before the service**, by explicit `IValidator<T>` calls (open question 2). The service still assumes valid input, as decided in #2.
- **Paging query parameters** are bound as two optional `int` parameters (`int pageNumber = 1, int pageSize = 10`) and turned into a `PaginationParameters`. That keeps the defaults visible in the handler and avoids `[AsParameters]` on a positional record.
- **404 as `ProblemDetails`** (open question 1) via one small private helper, so the message is the same on all three routes.
- **Location header** with `CreatedAtRoute` and the endpoint name `GetProductByProductId`, so the URL is generated, not hand-built.

## API changes

| Method | Route | Request | Response | Notes |
|---|---|---|---|---|
| GET | `/api/products` | `?pageNumber&pageSize` | 200 `PagedResult<ProductResponse>` / 400 | |
| GET | `/api/products/search/product-id/{productId:guid}` | — | 200 `ProductResponse` / 404 | |
| GET | `/api/products/search/{searchString}` | `?pageNumber&pageSize` | 200 `PagedResult<ProductResponse>` / 400 | |
| POST | `/api/products` | `ProductAddRequest` | 201 `ProductResponse` / 400 | `Location` header |
| PUT | `/api/products` | `ProductUpdateRequest` | 200 `ProductResponse` / 400 / 404 | |
| DELETE | `/api/products/{productId:guid}` | — | 204 / 404 | |

## Domain / data changes

None. No migration.

## Files to add / change

| Project | File | Change |
|---|---|---|
| Api | `Endpoints/ProductAPIEndpoints.cs` | **New**: group, 6 routes, handlers, 404 helper |
| Api | `Program.cs` | Remove Controllers and `UseAuthorization`; call `MapProductAPIEndpoints()` |
| Api | `Controllers/` | **Delete** (empty, untracked folder) |
| Api | `Cartly.Products.Api.http` | Requests for every route and the error cases |

No new packages. Core and Infrastructure are unchanged.

## Implementation steps

1. [ ] Add `Endpoints/ProductAPIEndpoints.cs` with the group, the 6 routes and their names (FR-1, FR-4, FR-5).
2. [ ] Implement the handlers: validation → service → typed result (FR-3, FR-6 – FR-10).
3. [ ] Update `Program.cs` and delete the empty `Controllers/` folder (FR-2).
4. [ ] Fill in `Cartly.Products.Api.http` (FR-11).
5. [ ] Build: `dotnet build Cartly.Products.slnx`.
6. [ ] Run the validation checklist.
7. [ ] Update the general specs: `roadmap.md` row #4 → link + status; `tech-stack.md` "API style" row → note that the Controllers setup is gone (present tense) and that 404s return `ProblemDetails` (if decided).

## Sketches

```csharp
public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/", GetProducts).WithName("GetProducts");
        group.MapGet("/search/product-id/{productId:guid}", GetProductByProductId).WithName("GetProductByProductId");
        group.MapGet("/search/{searchString}", SearchProducts).WithName("SearchProducts");
        group.MapPost("/", AddProduct).WithName("AddProduct");
        group.MapPut("/", UpdateProduct).WithName("UpdateProduct");
        group.MapDelete("/{productId:guid}", DeleteProduct).WithName("DeleteProduct");

        return app;
    }

    private static async Task<Results<Ok<PagedResult<ProductResponse>>, ValidationProblem>> GetProducts(
        IProductsService service, IValidator<PaginationParameters> validator,
        int pageNumber = 1, int pageSize = 10)
    {
        var pagination = new PaginationParameters(pageNumber, pageSize);
        var validation = await validator.ValidateAsync(pagination);
        if (!validation.IsValid) return TypedResults.ValidationProblem(validation.ToDictionary());

        return TypedResults.Ok(await service.GetProducts(pagination));
    }

    private static async Task<Results<CreatedAtRoute<ProductResponse>, ValidationProblem>> AddProduct(
        ProductAddRequest request, IProductsService service, IValidator<ProductAddRequest> validator)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid) return TypedResults.ValidationProblem(validation.ToDictionary());

        var created = await service.AddProduct(request);
        return TypedResults.CreatedAtRoute(created, "GetProductByProductId", new { productId = created.ProductID });
    }

    private static NotFound<ProblemDetails> ProductNotFound(Guid productId) =>
        TypedResults.NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Product not found",
            Detail = $"Product with ID {productId} was not found",
        });

    // GetProductByProductId, SearchProducts, UpdateProduct, DeleteProduct follow the same pattern.
}
```

```csharp
// Program.cs (after)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCore();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment()) app.MapOpenApi();
else app.UseHttpsRedirection();

app.MapProductAPIEndpoints();
app.Run();
```

## Risks

- **Binding errors and #5.** In Development, Minimal APIs *throw* `BadHttpRequestException` (status 400) for malformed JSON instead of writing the 400 directly. Today the developer exception page turns it into a 400. When #5 adds the exception middleware, it must respect `BadHttpRequestException.StatusCode` or malformed JSON will become a 500. Note to carry into #5's spec.
- **`TypedResults.NotFound(ProblemDetails)`** writes `application/json`, not `application/problem+json`. Acceptable; the body shape is the same. (If it matters, `TypedResults.Problem(...)` gives the right content type but loses the typed 404 in the union.)
- **Search segment encoding:** a search string containing `/` can't be expressed in the route. Acceptable; it's the contract from the assignment.
