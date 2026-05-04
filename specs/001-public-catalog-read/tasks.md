# Tasks: Public catalog read access

**Input**: Design documents from `specs/001-public-catalog-read/`  
**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/openapi.yaml`, `quickstart.md`

**Tests**: Integration tests are included (per `spec.md` success criteria SC-001 / SC-002 and `plan.md` testing approach).

**Organization**: Phases follow user story priority after shared setup and foundation.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Different files, no dependency on incomplete peer tasks
- **[USn]**: Maps to `spec.md` user stories (P1–P3)

---

## Phase 1: Setup (shared infrastructure)

**Purpose**: Clean Architecture layout under `src/` and test host per `plan.md`.

- [X] T001 [P] Create `src/ServiceCatalog.Domain/ServiceCatalog.Domain.csproj` targeting `net10.0` with nullable reference types enabled
- [X] T002 [P] Create `src/ServiceCatalog.Application/ServiceCatalog.Application.csproj` referencing Domain; add NuGet packages `FluentValidation`, `FluentValidation.DependencyInjectionExtensions`, `Microsoft.Extensions.DependencyInjection.Abstractions`
- [X] T003 [P] Create `src/ServiceCatalog.Infrastructure/ServiceCatalog.Infrastructure.csproj` referencing Application and Domain; add `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`
- [X] T004 Scaffold `src/ServiceCatalog.API/` ASP.NET Core Web SDK project and copy `Program.cs`, `appsettings.json`, `appsettings.Development.json`, `Properties/launchSettings.json` from legacy `ServiceCatalog.API/` into `src/ServiceCatalog.API/`
- [X] T005 Add project references in `src/ServiceCatalog.API/ServiceCatalog.API.csproj` to Application and Infrastructure; update `ServiceCatalog.API.slnx` to include Domain, Application, Infrastructure, API under `src/`, and new test projects under `tests/`
- [X] T006 [P] Create `tests/ServiceCatalog.API.IntegrationTests/ServiceCatalog.API.IntegrationTests.csproj` with `Microsoft.NET.Sdk`, `xunit`, `xunit.runner.visualstudio`, `Microsoft.AspNetCore.Mvc.Testing`, and `Testcontainers.PostgreSql` (or document fallback to shared dev PostgreSQL in test `README` snippet)
- [X] T007 Remove legacy root folder `ServiceCatalog.API/` (old template project) after `dotnet build` succeeds for the new `src/ServiceCatalog.API` layout and solution opens cleanly in IDE

**Checkpoint**: `dotnet build` at repo root succeeds.

---

## Phase 2: Foundational (blocking prerequisites)

**Purpose**: Dispatcher pipeline, persistence, logging, errors—required before any user story.

**⚠️ CRITICAL**: No `[USn]` work until this phase completes.

- [X] T008 Add `IRequest`, `IRequestHandler`, `IRequestDispatcher`, and `RequestDispatcher` implementations under `src/ServiceCatalog.Application/Common/Dispatching/`
- [X] T009 Add validation decorator (FluentValidation for requests) under `src/ServiceCatalog.Application/Common/Behaviors/` and register pipeline in `src/ServiceCatalog.Application/DependencyInjection.cs`
- [X] T010 Configure Serilog ASP.NET Core hosting + request logging in `src/ServiceCatalog.API/Program.cs` per `plan.md`
- [X] T011 Configure `AddProblemDetails` and global exception handler mapping to RFC 7807 output in `src/ServiceCatalog.API/Program.cs`
- [X] T012 Add `CatalogDbContext` in `src/ServiceCatalog.Infrastructure/Persistence/CatalogDbContext.cs` with `DbSet` properties for `service_main_classification`, `service_details`, and all child tables listed in `specs/001-public-catalog-read/data-model.md`
- [X] T013 Add EF Core fluent configurations under `src/ServiceCatalog.Infrastructure/Persistence/Configurations/` mapping PostgreSQL snake_case columns to CLR properties for all catalog entities
- [X] T014 Implement shared visibility filter helper (published + not deleted + `is_active`) in `src/ServiceCatalog.Infrastructure/Persistence/Queries/ServiceVisibility.cs` exactly as `specs/001-public-catalog-read/research.md` documents
- [X] T015 Add initial EF Core migration under `src/ServiceCatalog.Infrastructure/Migrations/` aligning tables to `ServiceCatalog_Database_Schema_v3` (note intentional deviations in `plan.md` Complexity Tracking if any)
- [X] T016 Wire `ConnectionStrings:Catalog` in `src/ServiceCatalog.API/appsettings.json` and call `AddDbContext<CatalogDbContext>` with Npgsql in `src/ServiceCatalog.API/Program.cs`
- [X] T017 Add `AddInfrastructure` extension in `src/ServiceCatalog.Infrastructure/DependencyInjection.cs` registering `CatalogDbContext` and query services; invoke from `src/ServiceCatalog.API/Program.cs`

**Checkpoint**: Database update applies; empty API starts with healthy logs and Problem Details on forced errors.

---

## Phase 3: User Story 1 — Browse published catalog (Priority: P1) 🎯 MVP

**Goal**: List active main classifications and page published services per `mainCode` per `spec.md` Story 1.

**Independent Test**: Seed mixed published/unpublished services; call `GET /api/v1/catalog/classifications` and `GET /api/v1/catalog/classifications/{mainCode}/services` and assert exclusions per SC-001.

### Tests (write first, watch fail, then implement)

- [X] T018 [P] [US1] Add failing integration tests in `tests/ServiceCatalog.API.IntegrationTests/CatalogBrowseTests.cs` covering classification listing and paged service listing visibility rules

### Implementation

- [X] T019 [US1] Add `ListMainClassificationsQuery` + handler + DTOs under `src/ServiceCatalog.Application/Catalog/Queries/ListMainClassifications/`
- [X] T020 [US1] Add `ListPublishedServicesByMainCodeQuery`, result DTO, and FluentValidation for pagination bounds under `src/ServiceCatalog.Application/Catalog/Queries/ListPublishedServicesByMainCode/`
- [X] T021 [US1] Implement EF-backed handlers for T019–T020 in `src/ServiceCatalog.Infrastructure/Catalog/QueryHandlers/` using `ServiceVisibility` helper
- [X] T022 [US1] Add `CatalogController` with `GET /api/v1/catalog/classifications` and `GET /api/v1/catalog/classifications/{mainCode}/services` in `src/ServiceCatalog.API/Controllers/CatalogController.cs` dispatching to handlers

**Checkpoint**: Story 1 integration tests pass independently.

---

## Phase 4: User Story 2 — Published service aggregate detail (Priority: P2)

**Goal**: Single public GET returns full nested catalog data per `spec.md` Story 2.

**Independent Test**: Seed service with all child collections; assert order fields and omission of empty sections; assert 404 for ineligible ids per `data-model.md`.

### Tests

- [X] T023 [P] [US2] Add failing integration tests in `tests/ServiceCatalog.API.IntegrationTests/ServiceDetailTests.cs` for aggregate shape, ordering, and 404 behavior

### Implementation

- [X] T024 [US2] Add `GetPublishedServiceByIdQuery`, handler, and aggregate DTOs under `src/ServiceCatalog.Application/Catalog/Queries/GetPublishedServiceById/`
- [X] T025 [US2] Implement EF query/load strategy for aggregate + ordered children in `src/ServiceCatalog.Infrastructure/Catalog/QueryHandlers/GetPublishedServiceByIdHandler.cs` (or dedicated query class colocated)
- [X] T026 [US2] Extend `src/ServiceCatalog.API/Controllers/CatalogController.cs` with `GET /api/v1/catalog/services/{serviceId}` returning Problem Details for malformed ids and **404** for invisible or ineligible services per `data-model.md`

**Checkpoint**: Story 2 tests pass; Story 1 tests still pass.

---

## Phase 5: User Story 3 — Integrator consumption parity (Priority: P3)

**Goal**: Same HTTP surface documented for partner systems per `spec.md` Story 3 and `contracts/openapi.yaml`.

**Independent Test**: Anonymous integration client exercises list + detail endpoints; compare payload rules to Story 1 fixtures.

### Tests

- [X] T027 [P] [US3] Add integration tests in `tests/ServiceCatalog.API.IntegrationTests/IntegratorParityTests.cs` asserting anonymous access and identical visibility outcomes vs Story 1 seeds

### Implementation

- [X] T028 [US3] Add OpenAPI generation (`AddSwaggerGen` / `MapOpenApi` + UI as chosen) in `src/ServiceCatalog.API/Program.cs` and reconcile exported document with `specs/001-public-catalog-read/contracts/openapi.yaml` (update YAML or annotations until paths/schemas match)

**Checkpoint**: Story 3 tests pass; OpenAPI document reflects shipped endpoints.

---

## Phase 6: Polish & cross-cutting

**Purpose**: Docs, quickstart validation, formatting.

- [X] T029 [P] Update repository `README.md` with solution layout, PostgreSQL prerequisite, `ConnectionStrings:Catalog`, and link to `specs/001-public-catalog-read/quickstart.md`
- [X] T030 Execute every command in `specs/001-public-catalog-read/quickstart.md`; edit that file if paths or package names drift during implementation
- [X] T031 Run `dotnet format` (or repo-standard formatter) on `src/` and `tests/` and fix warnings introduced by this feature

---

## Dependencies & execution order

### Phase dependencies

- **Phase 1 → Phase 2 → Phase 3+**: strict waterfall.
- **Phase 3 (US1)** blocks **Phase 4** only for shared files (`CatalogController.cs`, dispatcher registrations)—complete US1 endpoints before adding US2 routes in the same controller, or use partial classes to reduce merge conflicts.

### User story dependencies

- **US1**: starts after Phase 2.
- **US2**: starts after Phase 2; prefers US1 controller skeleton merged to avoid conflicts.
- **US3**: starts after US1+US2 HTTP surface exists (OpenAPI covers all routes).

### Parallel opportunities

- T001–T003, T006 can proceed in parallel early.
- T018 ⊥ T019 prep docs (tests first still sequential to failing before pass).
- T023 can start once T022 exists (controller file present).
- T027 ⊥ T028 after endpoints stable.
- T029–T031 marked `[P]` where independent.

### Parallel example: Phase 1

```text
# After plan review, launch in parallel:
T001 Domain csproj
T002 Application csproj
T003 Infrastructure csproj
T006 Integration test csproj
```

---

## Implementation strategy

### MVP (User Story 1 only)

1. Complete Phase 1 and Phase 2.  
2. Complete Phase 3 (US1) + integration tests.  
3. Stop and demo anonymous browse API.

### Incremental delivery

1. US1 → release/demo.  
2. US2 → release/demo with detail page/integrator consumption.  
3. US3 → finalize OpenAPI contract parity for partners.

---

## Notes

- Each `[USn]` task maps to acceptance criteria in `spec.md`.  
- Keep Problem Details responses consistent with `plan.md` / constitution.  
- Prefer atomic commits per task group.  
- Total tasks: **31** (T001–T031).
