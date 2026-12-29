# Business Logic — Validation

- **Status:** Passed — 2026-12-29

No automated tests (project decision). This feature adds no endpoints, so most behaviour is checked end to end in #4.

## Manual checks

| # | Check | How | Covers |
|---|---|---|---|
| 1 | The solution builds with no new warnings | `dotnet build Cartly.Products.slnx` | AC-1, NFR-2 |
| 2 | Core's dependencies are correct | `dotnet list src/Cartly.Products.Core package`: only DI abstractions, FluentValidation and Mapster; no EF Core | AC-2, NFR-1 |
| 3 | DI is wired correctly | Run the API in Development (`ValidateOnBuild` is on by default there); it starts with no DI errors | AC-3 |
| 4 | Code review against the spec | Walk through each FR-1 to FR-11 in the code | AC-4, AC-5 (statically) |
| 5 | Behaviour end to end | Deferred to #4's validation: each service method and validator rule through HTTP | AC-4, AC-5 |

## Results (2026-12-29)

| # | Result |
|---|---|
| 1 | ✅ Build: 0 warnings, 0 errors |
| 2 | ✅ Core packages: DI Abstractions 9.0.9, FluentValidation.DependencyInjectionExtensions 12.2.0, Mapster 10.0.16, Mapster.DependencyInjection 10.0.16. No EF Core. |
| 3 | ✅ API started in Development (DI `ValidateOnBuild`), no resolution errors |
| 4 | ✅ Code reviewed against FR-1 to FR-11 |
| 5 | ⏳ HTTP-level checks still happen in #4 |

**Extra service-level smoke test** (a throwaway console app outside the repo that calls the real service and validators against PostgreSQL): 16/16 passed.
- `GetProducts` returns 5 rows; get by ID maps correctly; an unknown ID gives `null`.
- Search: `"ELEC"` gives 2 results (case-insensitive, category); `"  mouse "` gives 1 (trimmed, name); blank and `"zzz"` give an empty list.
- Add sets a new ID and accepts `0` price and quantity; update returns the new values; updating an unknown ID gives `null`; delete gives `true`, then `false`. The table was back to 5 rows afterwards.
- Validators: nulls and zeros pass; blank name, 101-character category, and negative price and quantity give the 4 expected messages; an update with an empty ID gives "Product ID is required".

## Definition of done

- [x] Checks 1–4 pass
- [x] `roadmap.md`: feature #2 marked **Done** (check 5 is tracked in #4)
