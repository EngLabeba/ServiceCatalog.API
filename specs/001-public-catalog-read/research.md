# Research: 001-public-catalog-read

Consolidated decisions for implementation planning. All items below resolved **NEEDS CLARIFICATION**
candidates from the technical context.

---

## API surface & versioning

- **Decision**: Public read endpoints live under **URL path versioning**: `/api/v1/catalog/...`.
- **Rationale**: Matches constitution explicit versioning; simple for integrators and static
  gateways; aligns with common .NET patterns.
- **Alternatives considered**: Header-only versioning (harder to test in browser); unversioned
  paths (risky for breaking changes).

---

## Pagination & large lists

- **Decision**: List services by classification uses **offset pagination** with `page` (1-based)
  and `pageSize` (default 20, max 100), plus **total count** for UI paging.
- **Rationale**: Spec defers exact performance strategy; offset is sufficient for first release and
  maps cleanly to SQL `LIMIT/OFFSET` and EF Core `Skip/Take`.
- **Alternatives considered**: Keyset pagination (better at scale; add when SC-003 monitoring shows
  slow scans).

---

## Published visibility rules (data mapping)

- **Decision**: A service is **publicly listable / detail-visible** when all hold:
  - `service_details.is_published` = true
  - `service_details.is_deleted` = false
  - `service_details.is_recovered` is ignored for the public read filter unless a later business
    rule requires otherwise
  - Standard row flag **`is_active` = true** on `service_details` (per schema standard audit
    columns) for “catalog row is live”
  - Interpret spec **“inactive”** as **`is_active` = false** on the service aggregate root row.
- **Rationale**: Aligns spec language with documented schema (`ServiceCatalog_Database_Schema_v3`)
  without inventing new flags.
- **Alternatives considered**: Treat only `is_published` (rejected: contradicts spec inactive
  exclusion).

---

## Classification browse scope

- **Decision**: **P1 browse** lists `service_main_classification` rows ordered by
  `service_order`, and lists services whose **`main_code`** matches the chosen classification.
  **`sub_code`** remains stored on the service for future sub-classification UX but **no separate
  sub-classification API** in this feature.
- **Rationale**: Spec emphasizes main classifications; schema links services via `main_code` and
  `sub_code` without a required sub-class table in v3 excerpt.
- **Alternatives considered**: Nested sub-class resource (deferred; not in spec FR).

---

## Aggregate read shape for service detail

- **Decision**: **Single GET** for service by id returns one **aggregate DTO** with nested arrays
  for steps, channels, requirements, documents, FAQs, contacts, beneficiaries, fees, SLAs (each
  ordered by `order_display` where present). Optional collections omitted when empty (JSON empty
  array or omitted field—pick one in implementation and document in OpenAPI).
- **Rationale**: Satisfies FR-003 and integrator parity (Story 3) with minimal round-trips.
- **Alternatives considered**: Many fine-grained resources (more chattiness for integrators).

---

## Stack choices (host & data)

- **Decision**: **.NET 10** ASP.NET Core host, **EF Core 10** + **Npgsql** to PostgreSQL, **FluentValidation**
  for query/command DTOs (pagination), **Serilog** for structured logging, **Problem Details** for
  errors.
- **Rationale**: Locked by repository constitution and existing `net10.0` project.
- **Alternatives considered**: Dapper-only (faster for hand-tuned SQL; rejected for migration
  velocity vs EF migrations requirement).

---

## Application layer pattern

- **Decision**: Use **explicit** `IRequest` / `IRequestHandler` / `IRequestDispatcher` pipeline per
  constitution (no MediatR).
- **Rationale**: Constitution V non-negotiable.
- **Alternatives considered**: MediatR (explicitly excluded).

---

## MongoDB / audit

- **Decision**: **No MongoDB** persistence for this feature; structured logs only.
- **Rationale**: Feature spec assumptions exclude read-access audit; constitution IV MongoDB only
  when spec mandates.
- **Alternatives considered**: Async audit writes to Mongo (deferred until non-functional spec).

---

## Authentication

- **Decision**: Endpoints are **anonymous** for catalog read; no JWT validation in this feature.
  Document **threat model note**: public catalog data only; rate limiting out of scope per spec.
- **Rationale**: FR-006; spec out of scope for auth and rate limits.
- **Alternatives considered**: API key for integrators only (future feature).

---

## Testing approach

- **Decision**: Add **integration tests** against PostgreSQL (Testcontainers or dev DB) for
  eligibility filters and pagination; **unit tests** for query handler filter composition.
- **Rationale**: SC-001/SC-002 are data-centric; constitution encourages tests when in scope—spec
  implies acceptance tests.
- **Alternatives considered**: In-memory EF only (weak for SQL-specific filters).
