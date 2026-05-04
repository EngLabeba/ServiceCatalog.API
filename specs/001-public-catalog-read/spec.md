# Feature Specification: Public catalog read access

**Feature Branch**: `001-public-catalog-read`  
**Created**: 2026-05-04  
**Status**: Draft  
**Input**: User description: "Public users and API clients can read the digital services catalog: main classifications and published services, with related details (steps, delivery channels, requirements, documents, FAQs, contacts, beneficiaries, fees, SLAs). Unpublished, inactive, or soft-deleted services must not appear in public listings. Arabic and English names and descriptions where the business defines both. Out of scope: admin create/update/delete, authentication, and rate limits unless added in a later spec."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Browse published catalog by classification (Priority: P1)

A visitor opens the catalog and sees the main service groupings (classifications). They choose a grouping and see only services that are published, active, and not removed from the catalog, with names and short descriptions available in Arabic and/or English according to what the catalog holds for each item.

**Why this priority**: Without trustworthy browse and filtering of published work, nothing else in the catalog experience is reliable.

**Independent Test**: Seed classifications and a mix of published/unpublished and active/inactive services; confirm only eligible services appear in browse results and labels match available languages.

**Acceptance Scenarios**:

1. **Given** at least one published active service under a classification, **When** the visitor views that classification’s offerings, **Then** they see that service with correct names/descriptions for each language the catalog stores for it.
2. **Given** a service is unpublished, inactive, or soft-deleted, **When** the visitor browses any public listing, **Then** that service does not appear.

---

### User Story 2 - View full published service details (Priority: P2)

A visitor selects a published service and sees its full public detail: steps to complete the service, delivery channels, prerequisites, required documents, FAQs, contact options, who may benefit, fees, and stated processing times or service levels, each in Arabic and/or English when the catalog provides them.

**Why this priority**: Detail content drives whether someone can realistically use the service without calling support.

**Independent Test**: For one published service with populated related records, open the detail view and verify each related section appears in order and respects the same publication and language rules as browse.

**Acceptance Scenarios**:

1. **Given** a published service with related steps, channels, requirements, documents, FAQs, contacts, beneficiaries, fees, and SLAs, **When** the visitor opens its detail view, **Then** each populated section is shown with correct ordering within that section and correct language variants when present.
2. **Given** an optional related item is missing for a service, **When** the visitor opens its detail view, **Then** the page still succeeds and simply omits empty sections without errors.

---

### User Story 3 - Other systems consume the same read-only catalog (Priority: P3)

Partner or internal digital channels need the same published catalog information (listings and details) as the public sees, without admin capabilities.

**Why this priority**: Consistent data across channels reduces mismatch complaints and duplicate data entry.

**Independent Test**: Using the same eligibility rules as Story 1, an integrating channel obtains catalog listings and detail for a known published service and sees the same factual content a visitor would see for names, flags, and related sections.

**Acceptance Scenarios**:

1. **Given** a published service, **When** an integrating channel obtains its public catalog record, **Then** the material excludes unpublished, inactive, or soft-deleted items and includes bilingual fields when the catalog defines them.
2. **Given** a service is not eligible for public display, **When** an integrating channel tries to obtain it by identifier, **Then** the outcome clearly shows the record is not available for public catalog use (without exposing admin-only internals).

### Edge Cases

- A classification exists but has no published active services: visitors see an empty list for that grouping without errors.
- Only one language is stored for a field: visitors see the available language; the experience does not fail.
- Related child rows exist but parent service becomes ineligible: children are not exposed without an eligible parent.
- Very large numbers of services under one classification: visitors can still complete primary browse without unacceptable wait (exact performance targets deferred to planning; see Assumptions).

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST expose read-only access to main classifications and their ordering as defined by the catalog administrators elsewhere.
- **FR-002**: The system MUST expose read-only access to published services and MUST exclude services that are unpublished, inactive, or soft-deleted from every public catalog listing and public detail retrieval.
- **FR-003**: For each published service made available, the system MUST expose, when present in the catalog: procedural steps, delivery channels, prerequisites, required documents, FAQs, contacts, beneficiary types, fees, and service-level or duration commitments, consistent with the same eligibility and language rules as the service itself.
- **FR-004**: For user-visible text that exists in Arabic and/or English in the catalog, the system MUST make all stored language variants supplied for that record available so channels can render appropriately.
- **FR-005**: The system MUST NOT expose administrative create, update, or delete capabilities for catalog content through this feature.
- **FR-006**: The system MUST NOT depend on caller authentication for eligibility decisions in this feature; access control for who may call integrating channels is explicitly out of scope here and may be layered later without changing published-vs-not rules.

### Key Entities *(include if feature involves data)*

- **Main classification**: Top-level grouping for services; names and descriptions; display order; whether it is general-purpose.
- **Published service**: Public-facing service record with bilingual names and descriptions, maturity, URLs, flags (for example “new”), publication state, and links to owning organization codes as defined in the catalog.
- **Service step**: Ordered instructions to complete the service.
- **Delivery channel**: How or where the service is offered (for example portal or partner channel), including any location link when relevant.
- **Requirement / document / FAQ / contact / beneficiary / fee / SLA**: Child information tied to a service, each with ordering where applicable and bilingual text fields where the catalog defines them.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In acceptance tests with mixed catalog seed data, 100% of public listing and detail results exclude services that are unpublished, inactive, or soft-deleted.
- **SC-002**: For at least ten representative services with bilingual fields populated in both languages, 100% of returned records include both language variants; for ten services with only one language populated, 100% of returned records include that single variant with no failure.
- **SC-003**: In moderated usability sessions, at least 90% of first-time participants successfully locate a named published service from the home or entry browse flow within three minutes.
- **SC-004**: Integrating channels report zero mismatches between “publicly visible” flags in this feature and what their channel displays in parallel pilot checks (binary pass/fail per release candidate).

## Assumptions

- Administrative workflows, authentication, authorization for operators, and traffic shaping (rate limits) are handled in other features or environments unless explicitly added later.
- “Inactive” and “soft-deleted” follow catalog business definitions already maintained outside this feature; this feature only enforces exclusion on read paths.
- Pagination or progressive loading for very large result sets may be introduced during planning; this specification requires correctness and completeness of visible eligibility rules first.
- Audit logging of read access is not required for this feature unless a later non-functional spec mandates it.
