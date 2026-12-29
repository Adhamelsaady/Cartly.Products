# Mission

> Status: **Ready for review**

## Purpose

`Cartly.Products` is the **Products microservice** of the Cartly e-commerce platform. It is the only owner of product data and offers a REST API to create, read, search, update and delete products.

The service is built as a course assignment. The goal is to show clean layering (data access, business logic, API), the repository pattern, request validation and global error handling in ASP.NET Core.

## Consumers

- **Angular frontend** at `http://localhost:4200` (needs CORS)
- Other Cartly services that need product data (later)

## Responsibilities (in scope)

- Store products in **PostgreSQL**
- **CRUD** on products
- **Search** by product ID, and a "contains" search on product name or category
- **Paginate** list results (page number and size, max 50, ordered by name). Added 2026-12-29.
- **Validate** incoming requests and return detailed `400 Bad Request` errors
- **Handle unhandled exceptions globally**: log them and return a generic `500`
- Generate **API documentation** with Swagger

## Product model

| Field | Type | Notes |
|---|---|---|
| `ProductID` | `Guid` | Primary key |
| `ProductName` | `string` | |
| `Category` | `string` | Free text, not a separate entity |
| `UnitPrice` | `double?` | |
| `QuantityInStock` | `int?` | |

## Out of scope

- Authentication and authorization
- Categories as their own entity / category management
- Orders, carts, payments, users (owned by other services)
- Client-chosen sorting, caching, events or messaging
- Automated tests (manual checks via the `.http` file and Swagger)
- Docker / docker-compose (not for now)

## Success criteria

- Every endpoint in the roadmap works against a real PostgreSQL database
- Invalid input returns `400` with field-level validation errors
- No stack traces leak to clients; unhandled errors are logged and return `500`
- Swagger UI shows every endpoint
- The Angular app on `localhost:4200` can call the API
