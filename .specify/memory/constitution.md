<!--
Sync Impact Report
Version: (none) → 1.0.0 | INITIAL ratification replacing template placeholders
Principles: N/A → I. Clean Architecture, II. API Contracts & Errors, III. Persistence & Migrations,
  IV. Observability & Audit, V. Simplicity (No MediatR)
Sections added: Technology & Platform Constraints; Spec Kit & Delivery Workflow
Sections removed: none (placeholders replaced)
Templates: plan-template.md ✅ Constitution Check gates updated | spec-template.md ✅ no change required |
  tasks-template.md ✅ no change required
Follow-up: none
-->

# ServiceCatalog.API Constitution

## Core Principles

### I. Clean Architecture & Dependency Rule

The solution MUST follow Clean Architecture boundaries: Domain MUST NOT depend on Application,
Infrastructure, or host projects. Application depends on Domain only. Infrastructure implements
Application and Domain abstractions. The API host wires composition only. Cross-layer shortcuts
(for example, controllers querying EF Core directly when a use case exists) are NOT allowed
unless explicitly justified in the feature plan Complexity Tracking table.

**Rationale**: Preserves testability, keeps business rules centralized, and limits regression blast
radius when persistence or frameworks change.

### II. API Contracts, Validation & Errors

Public HTTP APIs MUST use explicit versioning (for example URL or header strategy as defined per
feature) and stable route naming under a documented prefix (for example `/api/v{version}/...`).
Input validation MUST use FluentValidation (or a documented equivalent) for commands and DTOs
accepted from HTTP. Failures MUST be expressed as RFC 7807 Problem Details with consistent types
and correlation identifiers where the host supports it.

**Rationale**: Predictable integration for the Service Catalog frontend and operators; reduces
ambiguous 400/500 behavior.

### III. Persistence, Migrations & Schema Truth

PostgreSQL is the primary relational store. Schema changes MUST go through versioned migrations
(EF Core migrations or an approved alternative documented in the feature plan). The implemented
model MUST remain reconcilable with the approved catalog schema documentation for the feature
(data-model.md and migrations MUST NOT silently diverge from spec).

**Rationale**: Service catalog data is long-lived; drift between docs, ORM models, and DB is a
production incident class.

### IV. Observability, Logging & Audit Trail

Services MUST emit structured logs (Serilog or successor documented in plan) suitable for
correlation and troubleshooting. Where the feature specification includes audit persistence (for
example MongoDB), writes MUST be non-blocking to core business transactions unless the spec
explicitly requires strong consistency and records the tradeoff in Complexity Tracking.

**Rationale**: Operating a catalog API without traceability fails compliance and incident response
needs.

### V. Simplicity — Explicit Dispatch Over MediatR

Application use cases MUST use the project's explicit `IRequest` / `IRequestHandler` /
`IRequestDispatcher` pattern with decorator-style cross-cutting (validation, logging). MediatR
MUST NOT be introduced without a constitution amendment and ADR-level justification.

**Rationale**: Keeps the stack small, makes pipelines obvious in DI, and matches the approved
architecture direction for this repository.

## Technology & Platform Constraints

- **Runtime**: .NET 10 (`net10.0` or newer TFMs as adopted by the repo). Language features MUST
  remain compatible with the repo-wide SDK pinned for CI.
- **Data**: PostgreSQL for primary storage. MongoDB or other stores appear only when specified in
  the feature spec and plan for audit or ancillary telemetry.
- **Auth**: Authentication and authorization schemes (JWT, OIDC, etc.) MUST be specified per
  feature; default for new endpoints is "no auth" only when the spec explicitly allows public
  access and threat model is documented.
- **Client integration**: Breaking API or schema changes require a MAJOR bump in API versioning
  policy or a documented migration window in the spec and release notes section of the plan.

## Spec Kit & Delivery Workflow

- Features MUST progress through Spec Kit artifacts in order unless waived in writing in the
  spec: **specify → (clarify if needed) → plan → tasks → analyze → implement**.
- Every implementation plan MUST include a **Constitution Check** gate before Phase 0 research and
  re-check after Phase 1 design; unjustified violations MUST block `/speckit-implement`.
- Tasks MUST be traceable to user stories and requirements in `spec.md`; orphan tasks are not
  allowed without updating the spec.
- **Testing**: New features SHOULD add automated tests when the spec marks testing as in scope;
  when tests are deferred, the spec MUST state rationale and risk acceptance.

## Governance

This constitution supersedes ad-hoc coding conventions for `ServiceCatalog.API` and related
projects in this repository when they conflict.

- **Amendments**: Proposed edits MUST be made via `/speckit-constitution` (or a PR that updates this
  file through the same content rules), including version bump and Sync Impact Report update.
- **Versioning**: Semantic versioning for the constitution document. MAJOR: removed or redefined
  principles that invalidate prior plans. MINOR: new principle, section, or materially expanded
  rule. PATCH: clarifications and non-semantic wording.
- **Compliance**: Reviewers MUST verify features comply with Core Principles; violations require
  an entry in plan.md Complexity Tracking with owner and mitigation.

**Version**: 1.0.0 | **Ratified**: 2026-05-04 | **Last Amended**: 2026-05-04
