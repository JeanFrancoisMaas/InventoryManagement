# Solution Design & Trade-offs

This document describes the architectural decisions behind the Inventory Management system and the trade-offs that shaped them.

---

## 1. Overall Architecture

The solution uses a **four-layer backend** and a **standalone Angular SPA**:

```
InventoryManagement.Api          → HTTP, middleware, serialization
InventoryManagement.Application  → services, DTOs, search, validation
InventoryManagement.Domain       → entities, repository abstractions
InventoryManagement.Infrastructure → EF Core, in-memory repos, caching
```

**Why:** Separating concerns makes it easy to demonstrate specific C# skills (generics, pattern matching, custom middleware) in the API layer while keeping domain logic testable and persistence swappable.

**Trade-off:** More projects and files than a single-project API. For a demo/assignment this overhead is acceptable; for a tiny CRUD app it would be over-engineering.

---

## 2. Data Access: Hybrid Persistence

| Entity | Storage | Rationale |
|--------|---------|-----------|
| Products, Categories | EF Core InMemory | Satisfies "EF for most data access"; supports LINQ extensions, includes, and relational modeling |
| Inventory transactions | Pure `List` + `Dictionary` | Satisfies the in-memory repository requirement; models an append-only audit log |

### Repository pattern

- **`Repository<T>`** — abstract base with shared contract (`GetById`, `Find`, `Add`, etc.)
- **`EfProductRepository` / `EfCategoryRepository`** — EF-backed, expose `IQueryable` for composable LINQ filters
- **`InMemoryInventoryTransactionRepository`** — thread-safe dictionary indexes by transaction ID and product ID

**Trade-off:** Two persistence styles in one app adds complexity. In production, inventory history would typically live in the same database as products (for transactional consistency). Here, splitting storage is intentional to meet assignment constraints and to show that repositories abstract the backing store.

**Trade-off:** EF InMemory is not a real database — no migrations, no concurrency semantics, data lost on restart. Chosen for zero-setup local dev; swapping to SQL Server is a one-line DI change.

---

## 3. Product Search

### `ProductSearchEngine<T>` (BCL only)

A generic, in-memory search utility constrained by `ISearchable`. Products are wrapped in `ProductSearchAdapter` to expose searchable fields without polluting the domain entity.

**Scoring pipeline (per field):**

1. Exact substring match → 1.0
2. Field starts with query → 0.9
3. Token prefix match → 0.75
4. Per-token fuzzy match (Levenshtein) → up to ~0.9
5. Full-field fuzzy fallback

Field scores are combined using configurable weights (name: 3.0, SKU: 2.5, description: 1.5).

**Trade-off — in-memory scan vs. indexed search:** Every search loads matching products from EF and scores them in memory. This is O(n) per query. Fine for hundreds/thousands of products; would not scale to millions without an inverted index (Elasticsearch, SQL full-text, etc.).

**Trade-off — custom Levenshtein vs. library:** Implemented manually to satisfy "BCL only." Less sophisticated than dedicated fuzzy libraries (Soundex, n-gram indexes) but demonstrates algorithm understanding and keeps zero external deps for search.

**Trade-off — adapter vs. interface on entity:** `ProductSearchAdapter` decouples search concerns from `Product`. Adding `ISearchable` directly to the entity would be simpler but mixes persistence/domain with search presentation.

### Search vs. list paths

- **No search term:** EF LINQ pipeline with pagination, category filter, and sorting (`ProductQueryExtensions`)
- **With search term:** Load products (optionally filtered by category) → score in `ProductSearchEngine` → paginate in memory

**Trade-off:** Search and browse use different code paths. Unified behavior would require pushing fuzzy logic into SQL or a search index. The split keeps LINQ clean for structured queries and allows fuzzy logic where EF cannot express it.

---

## 4. Search Result Cache

`DictionarySearchResultCache` stores full search result lists keyed by `search + categoryId + page + pageSize`.

**Trade-off — simplicity vs. correctness:**

- **Pro:** Trivial to implement; avoids repeated scoring for identical queries
- **Con:** No TTL or size limit — memory grows unbounded in long-running processes
- **Con:** Cache key includes page, so the same search with different pages is stored separately (redundant scoring on first hit per page)
- **Con:** Invalidated wholesale on any product mutation (`InvalidateAll`) — safe but coarse

A production system would use LRU eviction, cache the full scored list once (paginate from cache), and optionally use `IMemoryCache` with sliding expiration.

---

## 5. Category Tree

`CategoryTreeBuilder` builds a recursive `CategoryTreeNodeDto` tree from a flat category list using a parent-ID lookup dictionary.

**Trade-off:** Tree is computed on each request rather than stored. For small category hierarchies this is fast and always consistent. Deep/wide trees would benefit from materialized paths or nested-set modeling in the database.

**Trade-off:** No cycle detection on create beyond checking parent existence. `EfCategoryRepository.WouldCreateCycleAsync` exists for future use but is not wired to `CategoryService` — kept minimal for scope.

---

## 6. API Layer Decisions

### Custom middleware (`RequestTimingMiddleware`)

Implemented with a raw `RequestDelegate` chain — no `UseMiddleware<T>()` helper. Adds `X-Request-Id` and `X-Response-Time-Ms` headers and logs timing to console.

**Trade-off:** Demonstrates middleware mechanics; not a substitute for structured logging (Serilog, OpenTelemetry) in production.

### Manual model binding (`POST /api/products/manual`)

`ManualProductCreateBinder` reads form fields explicitly instead of relying on `[FromBody]` model binding.

**Trade-off:** Verbose but shows understanding of the HTTP pipeline. The standard JSON endpoint (`POST /api/products`) remains the primary path used by the Angular client.

### Custom JSON serialization (`GET /api/products/export`)

Hand-built JSON string via `StringBuilder` — custom property names (`qty`, `category`), export metadata wrapper.

**Trade-off:** Bypasses `System.Text.Json` conventions deliberately. Fragile for complex types (manual escaping relies on `JsonSerializer.Serialize` for strings only). Acceptable for a single export endpoint.

### Validation

Pattern matching in `RequestValidator` (C# switch expressions on record properties) keeps validation declarative without FluentValidation.

**Trade-off:** Validation logic is centralized but not automatically wired to ASP.NET model state — services call validators explicitly and return error strings.

### Inventory adjustments

Quantity changes go through `InventoryService.AdjustAsync`: validate → update product quantity → append in-memory transaction.

**Trade-off:** Not wrapped in a distributed transaction across EF and in-memory stores. A failure after updating the product but before logging the transaction could leave inconsistent audit state. In production, both would share one DB transaction.

---

## 7. Dependency Injection

| Service | Lifetime | Reason |
|---------|----------|--------|
| `ProductSearchEngine<T>` | Singleton | Stateless; safe to reuse |
| `DictionarySearchResultCache` | Singleton | Shared cache across requests |
| `InMemoryInventoryTransactionRepository` | Singleton | In-memory store must persist across requests |
| Repositories, services | Scoped | Align with `DbContext` scope |

**Trade-off:** Singleton in-memory repos hold state for the app lifetime — correct for a demo, but would need thread-safe design review under high concurrency (locks are used in the transaction repo).

---

## 8. Domain Modeling

### `Product : IComparable<Product>`

Compares by name (case-insensitive), then price, then SKU. Enables `List<Product>.Sort()` and documents sort semantics in the domain.

**Trade-off:** `IComparable` on the entity is useful for in-memory sorts; API sorting uses LINQ extensions instead to keep ordering explicit at the query layer.

### Record DTOs

All API contracts are C# 9+ `record` types — immutable by default, concise syntax, value-based equality for tests.

**Trade-off:** Records are less ideal if DTOs need mutable binding from frameworks; `[FromBody]` deserialization works fine with init-only properties.

### Nullable reference types

Enabled solution-wide via `Directory.Build.props`. Entities use nullable navigation properties (`Category?`); DTOs use `string?` where optional.

---

## 9. Frontend Architecture

### Standalone components (Angular 18)

No NgModules. Each feature component declares its own imports. Routing uses `provideRouter`; HTTP uses `provideHttpClient(withFetch())`.

**Trade-off:** More explicit imports per file vs. shared module barrels — aligns with current Angular defaults and tree-shaking.

### State management

Products page uses RxJS `BehaviorSubject` + `combineLatest` + `switchMap` to react to filter/page/refresh changes. No NgRx — appropriate for this scope.

**Trade-off:** State lives in the page component, not a global store. Adding cross-page product state would require a dedicated service with `BehaviorSubject`.

### Proxy

`proxy.conf.json` forwards `/api` to `http://localhost:5090` during `ng serve`, avoiding CORS configuration in the API for local dev.

**Trade-off:** Production deployment needs either same-origin hosting or explicit CORS policy on the API.

### Component split

| Component | Responsibility |
|-----------|----------------|
| `SearchBarComponent` | Emits search term on enter/button |
| `CategoryFilterComponent` | Dropdown filter |
| `ProductListComponent` | Table display, edit/delete events |
| `ProductFormComponent` | Reactive form for add/edit |
| `CategoryTreeNodeComponent` | Recursive tree rendering |

**Trade-off:** Small, focused components increase file count but map cleanly to assignment requirements and are easy to test in isolation.

### Testing

`ProductService` unit tests use `HttpClientTestingModule` to verify query params and delete calls without a running API.

**Trade-off:** Component tests are minimal (AppComponent smoke test only). Deeper UI tests would use `ComponentFixture` with mocked services.

---

## 10. What Was Deliberately Skipped

| Item | Reason |
|------|--------|
| Authentication / authorization | Out of scope per guidelines |
| Real database / migrations | EF InMemory sufficient for demo |
| FluentValidation / AutoMapper | Assignment targets core C# skills |
| Global error middleware | Per-action error responses kept explicit |
| Optimistic UI / websockets | Inventory changes are request-response |

---

## 11. Evolution Path

If this were moving toward production:

1. **Single database** for products, categories, and inventory transactions with EF migrations
2. **Search index** (SQL full-text or Elasticsearch) replacing in-memory scan
3. **Structured logging + health checks** replacing console middleware output
4. **Fine-grained cache invalidation** (by category or product, with TTL)
5. **Integration tests** for API endpoints and Angular e2e (Playwright/Cypress)
6. **Auth** (JWT or Entra ID) with role-based access to inventory adjustments

The current design prioritizes **demonstrating language and framework fundamentals** over operational completeness — a deliberate trade-off for the assignment context.
