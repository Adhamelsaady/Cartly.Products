# Product API Endpoints — Validation

- **Status:** Draft — awaiting review

No automated tests (project decision). The checks run against the real app: start it with `dotnet run --project src/Cartly.Products.Api --urls http://localhost:5199` (spare port, under a timeout), call each route with `curl`, and check counts in PostgreSQL with `psql` (credentials read into environment variables, never printed). The same requests are in `Cartly.Products.Api.http` for manual use.

## Manual checks

| # | Check | How | Covers |
|---|---|---|---|
| 1 | Clean build, no Controllers | `dotnet build Cartly.Products.slnx`; `grep -n "Controllers" src/Cartly.Products.Api/Program.cs` finds nothing | AC-1, NFR-3 |
| 2 | List, default paging | `curl -s localhost:5199/api/products` → 200, `totalCount` 5, `pageSize` 10, 5 items | AC-2 |
| 3 | List, page 2 of size 2 | `?pageNumber=2&pageSize=2` → 2 items, previous=true, next=true | AC-3 |
| 4 | Invalid paging | `?pageSize=51` → 400 with `errors.PageSize`; `?pageNumber=0` → 400 with `errors.PageNumber`; `?pageSize=abc` → 400 | AC-4, FR-9 |
| 5 | Get by ID | Seed ID → 200; random GUID → 404 with `ProblemDetails`; `abc` → 404 | AC-5, FR-10 |
| 6 | Search | `/search/ELEC?pageSize=1` → 1 item, `totalCount` 2; `/search/%20` → 200, `totalCount` 0 | AC-6, FR-7 |
| 7 | Create | `curl -i -X POST` valid body → 201, `Location` header; GET on it → 200, same product | AC-7, FR-6 |
| 8 | Create, invalid | Body with `productName: ""`, `unitPrice: -1` → 400, both fields in `errors`; DB count unchanged | AC-8, FR-8 |
| 9 | Create, malformed JSON | Body `{` → 400 | AC-9, FR-9 |
| 10 | Update | Created ID + new name → 200, new name; random ID → 404; empty GUID → 400 with `errors.ProductID` | AC-10 |
| 11 | Delete | Created ID → 204; again → 404 | AC-11 |
| 12 | Seed data intact | `psql`: `SELECT count(*)` = 5 and the 5 seed rows unchanged after the run | AC-12 |
| 13 | No new packages; Core/Infrastructure untouched | `git diff --stat src/Cartly.Products.Core src/Cartly.Products.Infrastructure` empty; Api `.csproj` unchanged | NFR-2 |

## Definition of done

- [ ] Every check above passes
- [ ] All acceptance criteria in `requirements.md` are met
- [ ] `Cartly.Products.Api.http` covers every route and error case
- [ ] General specs updated (plan step 7)
- [ ] `roadmap.md`: feature #4 marked **Done**
