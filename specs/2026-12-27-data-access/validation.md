# Data Access — Validation

- **Status:** Approved

No automated tests (project decision). All checks are manual.

## Manual checks

| # | Check | How | Covers |
|---|---|---|---|
| 1 | The solution builds with no new warnings | `dotnet build Cartly.Products.slnx` | AC-1, NFR-3 |
| 2 | Core has no EF Core or MySQL dependency | `dotnet list src/Cartly.Products.Core package` | AC-2, NFR-1 |
| 3 | The migration matches the spec | Read `*_InitialCreate.cs`: table `Products`, PK `ProductID`, `varchar(100)` required name and category, nullable price and qty, 5 `InsertData` rows | AC-3 |
| 4 | The migration applies | `dotnet ef database update …` finishes without errors | AC-4 |
| 5 | Schema and seed data are in the DB | In MySQL: `DESCRIBE Products;` `SELECT * FROM Products;` (5 rows) `SELECT * FROM __EFMigrationsHistory;` | AC-4 |
| 6 | The API starts against MySQL | `dotnet run --project src/Cartly.Products.Api`; no startup errors | AC-5 |
| 7 | A missing connection string fails clearly | Run with `ConnectionStrings__DefaultConnection=""`; the startup error names the missing setting | AC-6 |

> The repository methods can't be exercised over HTTP until #3. They get checked end to end in #3's validation.

## Definition of done

- [ ] Every check above passes
- [ ] All acceptance criteria in `requirements.md` are met
- [ ] `roadmap.md`: feature #1 is marked **Done**
