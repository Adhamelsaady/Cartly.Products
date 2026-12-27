# Tech Stack

> Status: **Draft** — known facts are filled in from the current codebase; _TBD_ items to be decided.

## Runtime & language

| Item | Choice | Notes |
|---|---|---|
| Language | C# (nullable enabled, implicit usings) | |
| Framework | .NET 9 / ASP.NET Core | `net9.0` |
| API style | Controllers | `AddControllers()` / `MapControllers()` |
| API docs | `Microsoft.AspNetCore.OpenApi` | `/openapi/v1.json` in Development; UI (Scalar / Swagger UI) _TBD_ |

## Solution structure

| Project | Role |
|---|---|
| `Cartly.Products.Api` | HTTP entry point: controllers, middleware, composition root |
| `Cartly.Products.Core` | Domain + application logic; no infrastructure dependencies |
| `Cartly.Products.Infrastructure` | Persistence & external integrations; references Core |

Each layer exposes an `Add<Layer>()` extension in `DependencyInjection.cs`.
Dependency rule: `Api → Core, Infrastructure`; `Infrastructure → Core`; `Core →` nothing.

## Data & integrations

| Item | Choice |
|---|---|
| Database | _TBD (PostgreSQL / SQL Server / MongoDB?)_ |
| Data access | _TBD (EF Core / Dapper?)_ |
| Caching | _TBD_ |
| Messaging / events | _TBD (RabbitMQ / MassTransit / none?)_ |
| Authentication | _TBD (JWT from an identity service?)_ |

## Cross-cutting

| Item | Choice |
|---|---|
| Validation | _TBD (FluentValidation / DataAnnotations?)_ |
| Mapping | _TBD (manual / Mapster / AutoMapper?)_ |
| Error handling | _TBD (ProblemDetails?)_ |
| Logging | _TBD (built-in / Serilog?)_ |

## Testing

| Item | Choice |
|---|---|
| Unit tests | _TBD (xUnit / NUnit?)_ |
| Integration tests | _TBD (WebApplicationFactory + Testcontainers?)_ |
| Assertions / mocking | _TBD_ |

## Build & deploy

| Item | Choice |
|---|---|
| Container | Docker — multi-stage `src/Cartly.Products.Api/Dockerfile`, build context = repo root, ports 8080/8081 |
| Local orchestration | _TBD (docker-compose / .NET Aspire?)_ |
| CI/CD | _TBD (GitHub Actions?)_ |
