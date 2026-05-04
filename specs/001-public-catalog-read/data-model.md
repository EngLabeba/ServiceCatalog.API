# Data model: 001-public-catalog-read

Logical model for **read-only public catalog** aligned to `ServiceCatalog_Database_Schema_v3`
(physical PostgreSQL names shown **bold**). Standard audit columns apply on all tables per schema
documentation (`is_active`, `created_on`, `created_by`, `modified_on`, `updated_by`).

## Visibility predicate (canonical)

**`ServicePubliclyVisible(service_row)`** is true when:

- `service_details.is_published` = true  
- `service_details.is_deleted` = false  
- `service_details.is_active` = true (standard audit column on **`service_details`**)  

All public queries for services MUST include this predicate. Child rows are returned **only** when
their parent service satisfies `ServicePubliclyVisible`.

**Classifications** returned by public APIs MUST be **`service_main_classification`** rows with
`is_active` = true (standard column). Whether a classification is shown when it has zero visible
services is **implementation choice** documented in API contract (default: still list empty
groups per spec edge case).

---

## Entities

### Main classification

| Logical field | Physical (`service_main_classification`) | Notes |
|---------------|------------------------------------------|-------|
| Code | `code` (NUMERIC PK) | Public identifier in routes |
| Name (AR/EN) | `name_ar`, `name_en` | |
| Description | `service_description` | |
| Sort | `service_order` | |
| General flag | `is_general` | Expose if needed for UI filtering |

### Service (aggregate root)

| Logical field | Physical (`service_details`) | Notes |
|---------------|------------------------------|-------|
| Id | `id` (NUMERIC PK) | |
| Main classification | `main_code` → `service_main_classification.code` | Browse filter |
| Sub grouping code | `sub_code` | Stored; no dedicated public sub-class resource in v1 |
| Names / descriptions | `name_ar`, `name_en`, `short_description_*`, `description_*` | FR-004 |
| Icons / URLs | `icon_url`, `url`, `entry_service_url` | |
| Flags | `require_location`, `is_new`, `is_general`, `electronic_service`, `proactive` | Map to DTO booleans/enums |
| Maturity | `maturity_ar`, `maturity_en` | |
| Publishing | `is_published`, `published_at` | Filter |
| Lifecycle | `is_deleted`, `deleted_at`, `is_recovered`, activation fields | Filter + optional DTO subset |
| Ordering | `order_display` | |
| Org code | `dir_code` | |
| Tags / metadata | `tags`, `metadata`, `key_ar`, `key_en` | Return raw strings as stored |

### Child collections (1..* from service)

| Logical | Physical table | FK | Ordering |
|---------|----------------|-----|----------|
| Steps | `service_steps` | `service_id` → `service_details.id` | `order_display` |
| Delivery channels | `service_delivery_channel` | `service_id` | `order_display` if present |
| Requirements | `service_requirements` | `service_id` | `order_display` |
| Documents | `service_documents` | `service_id` | `order_display` |
| FAQs | `service_faq` | `service_id` | `order_display` |
| Contacts | `service_contact` | `service_id` | stable sort by `id` if no order column |
| Beneficiaries | `service_beneficiaries` | `service_id` | `order_display` |
| Fees | `service_fees` | `service_id` | `order_display` |
| SLAs | `service_slas` | `service_id` | `order_display` |

**Out of scope tables** for this feature (not returned unless spec expands): `service_guides`,
`service_languages`, `service_related`, `service_rating`, `service_escalations`.

---

## Relationships (diagram)

```mermaid
erDiagram
  SERVICE_MAIN_CLASSIFICATION ||--o{ SERVICE_DETAILS : "main_code"
  SERVICE_DETAILS ||--o{ SERVICE_STEPS : service_id
  SERVICE_DETAILS ||--o{ SERVICE_DELIVERY_CHANNEL : service_id
  SERVICE_DETAILS ||--o{ SERVICE_REQUIREMENTS : service_id
  SERVICE_DETAILS ||--o{ SERVICE_DOCUMENTS : service_id
  SERVICE_DETAILS ||--o{ SERVICE_FAQ : service_id
  SERVICE_DETAILS ||--o{ SERVICE_CONTACT : service_id
  SERVICE_DETAILS ||--o{ SERVICE_BENEFICIARIES : service_id
  SERVICE_DETAILS ||--o{ SERVICE_FEES : service_id
  SERVICE_DETAILS ||--o{ SERVICE_SLAS : service_id
```

---

## Validation rules (application)

- Pagination: `page` ≥ 1, `pageSize` between 1 and **100** (inclusive), enforced by FluentValidation.
- `mainCode` / service `id` path parameters: required, numeric, must exist or return **404** with
  Problem Details (no information leak for ineligible service ids—treat as not found for public
  API per acceptance Story 3).

---

## Migrations

Initial migration MUST create or align to the v3 tables listed above. Any intentional deviation
from `ServiceCatalog_Database_Schema_v3.md` MUST be recorded in `plan.md` Complexity Tracking with
owner sign-off.
