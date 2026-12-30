# Roadmap

> Status: **Ready for review**

Statuses: `Planned` · `In Spec` · `In Progress` · `Done`

| # | Feature | Assignment part | Spec folder | Status |
|---|---|---|---|---|
| 1 | **Data access**: `Product` entity + `IProductsRepository` (Core); `ApplicationDbContext`, `ProductsRepository`, PostgreSQL registration, initial migration with seed data (Infrastructure) | DAL 1–4 | [2026-12-27-data-access](2026-12-27-data-access/) | Done |
| 2 | **Business logic**: DTOs, Mapster config, `IProductsService` + `ProductsService`, FluentValidation validators | BLL 1–3 | [2026-12-29-business-logic](2026-12-29-business-logic/) | Done |
| 3 | **Pagination**: `PaginationParameters`, `PagedResult<T>`, validator; paged repository and service methods for list + search | — (added 2026-12-29) | [2026-12-29-pagination](2026-12-29-pagination/) | Done |
| 4 | **Product API endpoints**: switch from Controllers to Minimal APIs, `ProductAPIEndpoints` with all 6 routes, validation returning 400 | API 1–2 | [2026-12-29-product-api-endpoints](2026-12-29-product-api-endpoints/) | In Spec |
| 5 | **Global exception handling**: middleware that logs and returns a generic 500 | API 3 | — | Planned |
| 6 | **Swagger & CORS**: Swagger UI (Swashbuckle), CORS policy for `http://localhost:4200` | Bonus | — | Planned |

## Endpoint contract (target)

| Method | Route | Success | Errors |
|---|---|---|---|
| GET | `/api/products?pageNumber=&pageSize=` | 200 `PagedResult<ProductResponse>` | 400 (invalid paging) |
| GET | `/api/products/search/product-id/{productId:guid}` | 200 `ProductResponse` | 404 |
| GET | `/api/products/search/{searchString}?pageNumber=&pageSize=` | 200 `PagedResult<ProductResponse>`: name **or** category contains `searchString` | 400 (invalid paging) | |
| POST | `/api/products` | 201 `ProductResponse` (+ `Location` header) | 400 |
| PUT | `/api/products` (ID in body) | 200 `ProductResponse` | 400, 404 |
| DELETE | `/api/products/{productId:guid}` | 204 No Content | 404 |

Any unhandled exception on any route returns 500 with a generic body.

Note: the assignment's `/api/products/products/search/{searchString}` is treated as a typo for the route above.

## Later (not in the assignment)

- Health checks
