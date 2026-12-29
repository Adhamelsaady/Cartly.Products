# Data Access — Validation

- **Status:** Passed — 2026-12-29

No automated tests (project decision). All checks are manual.

## Manual checks

| # | Check | How | Covers |
|---|---|---|---|
| 1 | The solution builds with no new warnings | `dotnet build Cartly.Products.slnx` | AC-1, NFR-3 |
| 2 | Core has no EF Core or database-provider dependency | `dotnet list src/Cartly.Products.Core package` | AC-2, NFR-1 |
| 3 | The migration matches the spec | Read `*_InitialCreate.cs`: table `Products`, PK `ProductID` (`uuid`), `character varying(100)` required name and category, nullable price and qty, 5 `InsertData` rows | AC-3 |
| 4 | The migration applies | `dotnet ef database update …` finishes without errors | AC-4 |
| 5 | Schema and seed data are in the DB | In `psql`: `\d "Products"`, `SELECT * FROM "Products";` (5 rows), `SELECT * FROM "__EFMigrationsHistory";` | AC-4 |
| 6 | The API starts against PostgreSQL | `dotnet run --project src/Cartly.Products.Api`; no startup errors | AC-5 |
| 7 | A missing connection string fails clearly | Run with `ConnectionStrings__DefaultConnection=""`; the startup error names the missing setting | AC-6 |

> The repository methods can't be exercised over HTTP until #3. They get checked end to end in #3's validation.

## Results (2026-12-29)

| # | Result |
|---|---|
| 1 | ✅ Build: 0 warnings, 0 errors |
| 2 | ✅ Core packages: only `Microsoft.Extensions.DependencyInjection.Abstractions` |
| 3 | ✅ `uuid` PK, `character varying(100)` NOT NULL ×2, nullable `double precision` / `integer`, 5 `InsertData` rows |
| 4 | ✅ `20261229185518_InitialCreate` applied to `Cartly.Products` |
| 5 | ✅ `\d "Products"` matches FR-1; 5 seed rows; 1 row in `__EFMigrationsHistory` (EF 9.0.23) |
| 6 | ✅ API started (`Application started`), `/openapi/v1.json` returned 200 |
| 7 | ✅ Empty connection string → `InvalidOperationException: Connection string 'ConnectionStrings:DefaultConnection' is missing or empty…` |

Note: startup doesn't open a DB connection, so check 6 proves DI and config only. Checks 4–5 confirm the app's connection string reaches PostgreSQL.

## Definition of done

- [x] Every check above passes
- [x] All acceptance criteria in `requirements.md` are met
- [x] `roadmap.md`: feature #1 is marked **Done**
