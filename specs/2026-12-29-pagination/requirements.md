# Pagination — Requirements

- **Date:** 2026-12-29
- **Roadmap item:** #3
- **Status:** Done

## Summary

Add **offset pagination** to the two operations that return a list: *get all products* and *search*. Paging happens **in the database**: `Skip`/`Take` plus a count query. The full table is never loaded into memory.

This reverses the earlier "no pagination" decision (`mission.md`, out of scope). It changes code from features #1 and #2, and feature #4 (endpoints) will expose it over HTTP.

## User stories

- As the **Angular frontend**, I want to ask for one page of products at a time, along with the total count, so I can render a paged table.
- As the **service owner**, I want list endpoints to have a maximum page size so one request can't pull the whole table.

## Functional requirements

### Pagination types (`Core/Common`)

**FR-1** `PaginationParameters`: a record with `int PageNumber = 1` and `int PageSize = 10`.

**FR-2** `PagedResult<T>`: a record with:

| Property | Type | Notes |
|---|---|---|
| `Items` | `IReadOnlyList<T>` | The items on this page |
| `PageNumber` | `int` | Echoes the request |
| `PageSize` | `int` | Echoes the request |
| `TotalCount` | `int` | Matching items across all pages |
| `TotalPages` | `int` | Computed: `ceil(TotalCount / PageSize)` |
| `HasPreviousPage` | `bool` | Computed: `PageNumber > 1` |
| `HasNextPage` | `bool` | Computed: `PageNumber < TotalPages` |

It includes a `Map<TOut>(Func<IReadOnlyList<T>, IReadOnlyList<TOut>>)` helper, so the service can turn `PagedResult<Product>` into `PagedResult<ProductResponse>` while keeping the paging metadata.

**FR-3** Asking for a page past the end (e.g. page 99) is **not** an error. It returns an empty `Items` list with the correct `TotalCount` and `TotalPages`.

### Validation (`Core/Validators`)

**FR-4** `PaginationParametersValidator`:

| Property | Rule | Message |
|---|---|---|
| `PageNumber` | ≥ 1 | "Page number must be at least 1" |
| `PageSize` | 1 to 50 | "Page size must be between 1 and 50" |

As with the other validators, endpoints call it (#4). Invalid values return **400**; they are not silently adjusted.

### Ordering

**FR-5** Paged queries have a fixed order, **`ProductName` ascending, then `ProductID`**, so pages don't overlap or skip rows. PostgreSQL gives no guaranteed order without `ORDER BY`.

### Repository (`IProductsRepository` / `ProductsRepository`)

**FR-6** Add two paged methods. The original unpaged methods stay, because the assignment lists `GetProducts()`:

| Method | Returns |
|---|---|
| `GetProductsPaged(PaginationParameters pagination)` | `Task<PagedResult<Product>>` |
| `GetProductsByConditionPaged(Expression<Func<Product,bool>> condition, PaginationParameters pagination)` | `Task<PagedResult<Product>>` |

Each one runs `CountAsync` on the filtered query, then `OrderBy(...).ThenBy(...).Skip((n-1)*size).Take(size)`, using `AsNoTracking()`.

### Service (`IProductsService` / `ProductsService`)

**FR-7** These signatures change. The service no longer has an unpaged list method:

| Before | After |
|---|---|
| `Task<List<ProductResponse>> GetProducts()` | `Task<PagedResult<ProductResponse>> GetProducts(PaginationParameters pagination)` |
| `Task<List<ProductResponse>> SearchProducts(string searchString)` | `Task<PagedResult<ProductResponse>> SearchProducts(string searchString, PaginationParameters pagination)` |

**FR-8** The search rules from feature #2 still apply: trim, case-insensitive, name **or** category. A blank search returns an **empty page** (`Items = []`, `TotalCount = 0`), echoing the requested page number and size.

### HTTP contract (implemented in #4, defined here)

**FR-9** Query string parameters on both list routes: `?pageNumber=1&pageSize=10`. Both are optional and default to 1 and 10.

| Route | Before | After |
|---|---|---|
| `GET /api/products` | `ProductResponse[]` | `PagedResult<ProductResponse>` |
| `GET /api/products/search/{searchString}` | `ProductResponse[]` | `PagedResult<ProductResponse>` |

Example response:
```json
{
  "items": [ { "productID": "…", "productName": "Coffee Mug", "category": "Kitchen", "unitPrice": 9.99, "quantityInStock": 300 } ],
  "pageNumber": 1, "pageSize": 10, "totalCount": 5, "totalPages": 1,
  "hasPreviousPage": false, "hasNextPage": false
}
```

## Non-functional requirements

- **NFR-1** Paging and counting run in SQL (`LIMIT`/`OFFSET` and `COUNT(*)`); nothing is filtered in memory.
- **NFR-2** Core still has no EF Core or database-provider dependency.
- **NFR-3** The build produces no new warnings.

## Acceptance criteria

- [x] AC-1: `dotnet build` succeeds with no new warnings.
- [x] AC-2: With 5 seed products, page 1 / size 2 returns 2 items, `TotalCount=5`, `TotalPages=3`, `HasNextPage=true`, `HasPreviousPage=false`.
- [x] AC-3: Pages 1, 2 and 3 at size 2 together return all 5 products in `ProductName` order, with no duplicates.
- [x] AC-4: Page 99 returns empty `Items` with `TotalCount=5`.
- [x] AC-5: Search `"elec"` with size 1 returns 1 item and `TotalCount=2`.
- [x] AC-6: A blank search returns an empty page with `TotalCount=0`.
- [x] AC-7: The validator rejects `PageNumber=0`, `PageSize=0` and `PageSize=51`, and accepts `1/1` and `1/50`.
- [x] AC-8: The generated SQL contains `ORDER BY`, `LIMIT` and `OFFSET`. Check it in the EF log.

## Decisions (2026-12-29)

1. Default page size is 10; the maximum is 50.
2. Invalid paging values return 400; they are not adjusted.
3. The sort order is fixed: `ProductName`, then `ProductID`.

## Out of scope

- Sorting chosen by the client (the order is fixed by FR-5)
- Cursor/keyset pagination
- Pagination headers (`X-Total-Count`, `Link`); the metadata is in the response body
- HTTP wiring (#4)
