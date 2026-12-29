# Business Logic — Plan

- **Status:** Done

## Approach

- **Everything lives in Core.** The service depends only on the abstractions `IProductsRepository` and `IMapper`.
- **DTOs are `record` types:** immutable, with value equality and short syntax.
- **Mapster through `IMapper`:** the mapping config is defined once with `IRegister` and scanned at startup. Injecting `IMapper` keeps the service free of static state.
- **Validators are defined and registered here, but called in #4:** the endpoint decides the HTTP response (400), and the service stays free of HTTP concerns.

## Packages (Core)

| Package | Version |
|---|---|
| `Mapster` | 10.0.x (latest stable) |
| `Mapster.DependencyInjection` | 10.0.x |
| `FluentValidation.DependencyInjectionExtensions` | 12.x (latest stable) |

If Mapster 10 turns out not to support `net9.0`, fall back to the latest version that does, and record the change here.

## Files to add / change

| Project | File | Change |
|---|---|---|
| Core | `Cartly.Products.Core.csproj` | Add the 3 packages |
| Core | `DTOs/ProductAddRequest.cs` | **New** |
| Core | `DTOs/ProductUpdateRequest.cs` | **New** |
| Core | `DTOs/ProductResponse.cs` | **New** |
| Core | `Mappings/ProductMappingConfig.cs` | **New**: `IRegister` |
| Core | `ServiceContracts/IProductsService.cs` | **New** |
| Core | `Services/ProductsService.cs` | **New** |
| Core | `Validators/ProductAddRequestValidator.cs` | **New** |
| Core | `Validators/ProductUpdateRequestValidator.cs` | **New** |
| Core | `DependencyInjection.cs` | Register the service, validators and Mapster |

No changes to Infrastructure or Api.

## Implementation steps

1. [x] Add the packages to Core.
2. [x] Create the three DTOs.
3. [x] Create `ProductMappingConfig`.
4. [x] Create `IProductsService` and `ProductsService`.
5. [x] Create both validators. Shared rules for name, category, price and quantity go in one place, so add and update can't drift apart.
6. [x] Update `AddCore()`.
7. [x] Build, then run the validation checklist.

## Sketches

```csharp
public interface IProductsService
{
    Task<List<ProductResponse>> GetProducts();
    Task<ProductResponse?> GetProductByProductId(Guid productId);
    Task<List<ProductResponse>> SearchProducts(string searchString);
    Task<ProductResponse> AddProduct(ProductAddRequest request);
    Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request);
    Task<bool> DeleteProduct(Guid productId);
}
```

```csharp
public static IServiceCollection AddCore(this IServiceCollection services)
{
    var mapsterConfig = new TypeAdapterConfig();
    mapsterConfig.Scan(typeof(DependencyInjection).Assembly);
    services.AddSingleton(mapsterConfig);
    services.AddScoped<IMapper, ServiceMapper>();

    services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
    services.AddScoped<IProductsService, ProductsService>();
    return services;
}
```

## Risks

- **`Contains` on two columns can't use an index (`LIKE '%x%'`):** acceptable at this scale.
- **Lower-casing on both sides prevents index use:** acceptable at this scale. `LIKE '%x%'` can't use an index anyway.
