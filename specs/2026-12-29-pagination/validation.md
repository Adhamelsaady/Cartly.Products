# Pagination — Validation

- **Status:** Passed — 2026-12-29

No automated tests (project decision). The HTTP endpoints don't exist yet, so behaviour is checked at service level with a throwaway console app outside the repo, like feature #2. It runs against the real PostgreSQL database. The HTTP-level checks are repeated in #4.

## Manual checks

| # | Check | How | Covers |
|---|---|---|---|
| 1 | Build: no new warnings | `dotnet build Cartly.Products.slnx` | AC-1, NFR-3 |
| 2 | Page metadata | `GetProducts(new(1, 2))`: 2 items, total 5, 3 pages, next=true, previous=false | AC-2 |
| 3 | Pages cover everything | Pages 1–3 at size 2: 5 distinct IDs in `ProductName` order | AC-3 |
| 4 | Past the last page | `GetProducts(new(99, 10))`: empty items, total 5 | AC-4 |
| 5 | Paged search | `SearchProducts("elec", new(1, 1))`: 1 item, total 2 | AC-5 |
| 6 | Blank search | `SearchProducts("  ", new(1, 10))`: empty, total 0 | AC-6 |
| 7 | Validator bounds | 0/10, 1/0 and 1/51 are invalid; 1/1 and 1/50 are valid | AC-7 |
| 8 | SQL runs in the database | Turn on EF command logging in the smoke app; the SQL has `ORDER BY`, `LIMIT` and `OFFSET`, plus a `COUNT(*)` query | AC-8, NFR-1 |
| 9 | Core dependencies unchanged | `dotnet list src/Cartly.Products.Core package` | NFR-2 |

## Results (2026-12-29)

| # | Result |
|---|---|
| 1 | ✅ 0 warnings, 0 errors |
| 2 | ✅ Page 1/2: 2 items, total 5, 3 pages, next=true, previous=false |
| 3 | ✅ Pages 1–3: Coffee Mug, Mechanical Keyboard, Office Chair, Running Shoes, Wireless Mouse (5 distinct, sorted); last page next=false |
| 4 | ✅ Page 99: 0 items, total 5 |
| 5 | ✅ Search `"elec"` 1/1: 1 item, total 2, 2 pages |
| 6 | ✅ Blank search: 0 items, total 0, echoes page 3, size 7 |
| 7 | ✅ 0/10, 1/0 and 1/51 invalid; 1/1, 1/50 and the defaults valid. Messages: "Page number must be at least 1", "Page size must be between 1 and 50" |
| 8 | ✅ `COUNT(*)` query, plus `… WHERE lower("ProductName") LIKE … OR lower("Category") LIKE … ORDER BY "ProductName", "ProductID" LIMIT … OFFSET …` |
| 9 | ✅ Core packages unchanged |

## Definition of done

- [x] Every check above passes
- [x] All acceptance criteria in `requirements.md` are met
- [x] General specs updated (plan step 6)
- [x] `roadmap.md`: feature #3 marked **Done**
