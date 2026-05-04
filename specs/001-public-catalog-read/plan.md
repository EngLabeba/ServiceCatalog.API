# Implementation Plan: Public catalog read access

**Branch**: `001-public-catalog-read` | **Date**: 2026-05-04 | **Spec**: [spec.md](./spec.md)  
**Input**: Feature specification from `/specs/001-public-catalog-read/spec.md`

## Summary

Deliver anonymous, read-only HTTP access to the digital services **catalog**: list active **main
classifications**, page **published** services per classification, and fetch a **single service
aggregate** (steps, channels, requirements, documents, FAQs, contacts, beneficiaries, fees, SLAs)
while **excluding** unpublished, inactive (`is_active` = false), or soft-deleted services. Align
persistence with **PostgreSQL** schema v3 (`service_main_classification`, `service_details`, and
child tables). Restructure the solution toward **Clean Architecture** with an explicit
**dispatcher/handler** pipeline (no MediatR), **FluentValidation**, **Problem Details**, and
**Serilog**, per repository constitution.

## Technical Context

**Language/Version**: C# / .NET 10 (`net10.0`)  
**Primary Dependencies**: ASP.NET Core 10, EF Core 10 + Npgsql, FluentValidation, Serilog,
Swashbuckle or built-in OpenAPI (host choice during implement)  
**Storage**: PostgreSQL (primary); MongoDB **not** used in this feature  
**Testing**: xUnit + FluentAssertions (suggested); integration tests via WebApplicationFactory +
PostgreSQL (Testcontainers recommended)  
**Target Platform**: Linux or Windows hosts / containers (ASP.NET Core Kestrel)  
**Project Type**: Web API (REST)  
**Performance Goals**: Browse list p95 **under 500 ms** with 20-item pages on warm DB for dev
hardware (baseline; tune under load later)  
**Constraints**: Public endpoints remain **unauthenticated**; pagination **max 100** rows; no
admin mutations; Problem Details for all failures  
**Scale/Scope**: Initial catalog size assumed **≤ 50k** published services total; revisit keyset
pagination if exceeded

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Verify against `.specify/memory/constitution.md` (ServiceCatalog.API Constitution):

- **I. Clean Architecture**: **PASS** — Plan introduces `Domain`, `Application`, `Infrastructure`,
  host separation under `src/` (see Project Structure). Controllers delegate to dispatcher only.
- **II. API contracts**: **PASS** — URL versioning `/api/v1/...`; FluentValidation on list query
  DTOs; RFC 7807 Problem Details for 400/404/500 (documented in OpenAPI).
- **III. Persistence**: **PASS** — EF Core migrations against PostgreSQL; `data-model.md` maps to
  schema v3; drift requires Complexity Tracking entry.
- **IV. Observability**: **PASS** — Serilog structured logging on host + handlers; no MongoDB audit
  in this feature.
- **V. Simplicity**: **PASS** — Explicit `IRequest` / `IRequestHandler` / `IRequestDispatcher`; **no
  MediatR**.

### Post-Phase 1 verification

Design artifacts (`research.md`, `data-model.md`, `contracts/openapi.yaml`, `quickstart.md`)
reinforce the same gates: versioning and Problem Details in contract; visibility predicate
documented; layering and testing strategy explicit. **No new violations.**

## Project Structure

### Documentation (this feature)

```text
specs/001-public-catalog-read/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── openapi.yaml
└── tasks.md             # produced by /speckit-tasks (not this command)
```

### Source Code (repository root)

**Baseline today**: single host project at `ServiceCatalog.API/` (repository root folder).

**Target layout** (apply during implementation; update `ServiceCatalog.API.slnx` accordingly):

```text
src/
├── ServiceCatalog.Domain/
├── ServiceCatalog.Application/
├── ServiceCatalog.Infrastructure/
└── ServiceCatalog.API/
tests/
├── ServiceCatalog.Application.UnitTests/
└── ServiceCatalog.API.IntegrationTests/
```

**Structure Decision**: Adopt **four-project Clean Architecture** under `src/` to satisfy
constitution I–V. The existing template host moves under `src/ServiceCatalog.API`; new class
libraries hold entities, use cases, and EF Core/Migrations. Until migration completes, quickstart
commands may temporarily reference the legacy path—**tasks.md** should include “move host into
`src/`” as an explicit early task.

## Complexity Tracking

No unjustified constitution violations. Introducing four projects is **required alignment** with the
constitution, not an expedient exception.

## Phase 0 & Phase 1 outputs (this run)

| Artifact | Path |
|----------|------|
| Research | `specs/001-public-catalog-read/research.md` |
| Data model | `specs/001-public-catalog-read/data-model.md` |
| Contracts | `specs/001-public-catalog-read/contracts/openapi.yaml` |
| Quickstart | `specs/001-public-catalog-read/quickstart.md` |

## Notes

- **404 policy**: Ineligible services (unpublished / inactive / deleted) return **404** on public
  GET by id to avoid information disclosure (see `data-model.md`).
- **OpenAPI** field casing uses camelCase for JSON DTOs; EF physical columns remain snake_case per
  DB—map explicitly in Infrastructure.
- **Agent context**: `.cursor/rules/specify-rules.mdc` updated to reference this plan for IDE
  guidance.
