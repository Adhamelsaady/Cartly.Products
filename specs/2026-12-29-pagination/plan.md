# Pagination — Plan

- **Status:** Done

## Approach

- **Offset pagination (`pageNumber`/`pageSize`):** the simplest option. It fits an Angular paged table, and it's plenty for this data size.
- **One generic `PagedResult<T>`** is used by both the repository (`Product`) and the service (`ProductResponse`). The `Map` helper converts the items and keeps the metadata.
- **Repository:** add paged methods next to the originals rather than replacing them, so the methods the assignment requires still exist.
- **Service:** replace the list methods, so nothing in the API can accidentally return an unbounded list.
- **Validation over clamping:** this matches how the other inputs are handled (explicit 400s).

## Files to add / change

| Project | File | Change |
|---|---|---|
| Core | `Common/PaginationParameters.cs` | **New** |
| Core | `Common/PagedResult.cs` | **New** |
| Core | `Validators/PaginationParametersValidator.cs` | **New** (picked up automatically by `AddValidatorsFromAssembly`) |
| Core | `RepositoryContracts/IProductsRepository.cs` | Add 2 paged methods |
| Core | `ServiceContracts/IProductsService.cs` | Change `GetProducts` and `SearchProducts` signatures |
| Core | `Services/ProductsService.cs` | Call the paged repository methods; map with `PagedResult.Map` |
| Infrastructure | `Repositories/ProductsRepository.cs` | Implement the paged methods, sharing one private helper |

No new packages and no migration.

## Implementation steps

1. [x] Add `PaginationParameters`, `PagedResult<T>` and `PaginationParametersValidator`.
2. [x] Add the paged methods to `IProductsRepository` and implement them in `ProductsRepository`, using one private `ToPagedResultAsync(IQueryable<Product>, PaginationParameters)` helper.
3. [x] Update `IProductsService` and `ProductsService`.
4. [x] Build.
5. [x] Run the validation checklist.
6. [x] Update the general specs:
   - `mission.md`: move pagination out of "Out of scope".
   - `roadmap.md`: update the endpoint contract table.
   - `tech-stack.md`: add a "Pagination" row.

## Sketches

```csharp
public record PaginationParameters(int PageNumber = 1, int PageSize = 10);

public record PagedResult<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public PagedResult<TOut> Map<TOut>(Func<IReadOnlyList<T>, IReadOnlyList<TOut>> map) =>
        new(map(Items), PageNumber, PageSize, TotalCount);
}
```

```csharp
// ProductsRepository
private static async Task<PagedResult<Product>> ToPagedResultAsync(IQueryable<Product> query, PaginationParameters p)
{
    var total = await query.CountAsync();
    var items = await query
        .OrderBy(x => x.ProductName).ThenBy(x => x.ProductID)
        .Skip((p.PageNumber - 1) * p.PageSize)
        .Take(p.PageSize)
        .ToListAsync();
    return new PagedResult<Product>(items, p.PageNumber, p.PageSize, total);
}
```

## Risks

- **Two queries (count + page) aren't atomic:** a write between them can make `TotalCount` off by one. Acceptable here.
- **Deep `OFFSET` gets slower on large tables:** not a concern at this size. Keyset pagination is the upgrade path if it ever matters.
- **The response shape changes from an array to an object:** the Angular client must read `items`. Nothing consumes the API yet, so this costs nothing now.
