# Quickstart: 001-public-catalog-read

## Prerequisites

- .NET **10** SDK (matches `ServiceCatalog.API.csproj` / planned `src` host).
- **PostgreSQL** 14+ reachable locally or in CI.
- Repository cloned with branch **`001-public-catalog-read`** checked out.

## Configuration

1. Set connection string (user secrets or environment), for example:

   ```bash
   dotnet user-secrets set "ConnectionStrings:Catalog" "Host=localhost;Port=5432;Database=servicecatalog;Username=...;Password=..." --project src/ServiceCatalog.API
   ```

   _(Path assumes post-refactor layout from `plan.md`; adjust if the host project still lives at
   `ServiceCatalog.API/` during migration.)_

2. Apply EF Core migrations (after `dotnet ef` tooling is wired in the Infrastructure project):

   ```bash
   dotnet ef database update --project src/ServiceCatalog.Infrastructure --startup-project src/ServiceCatalog.API
   ```

## Run the API

```bash
dotnet run --project src/ServiceCatalog.API
```

Browse OpenAPI UI if enabled, or call:

- `GET /api/v1/catalog/classifications`
- `GET /api/v1/catalog/classifications/{mainCode}/services?page=1&pageSize=20`
- `GET /api/v1/catalog/services/{id}`

## Seed data (developer)

Use SQL or a seed command (to be added during implementation) that inserts:

- At least one **`service_main_classification`** row with `is_active` = true.
- Mix of **`service_details`** rows: published + unpublished, active + inactive, deleted + not
  deleted, to validate **SC-001** filters.

## Tests

```bash
dotnet test
```

Integration tests should target the same PostgreSQL instance pattern documented in `plan.md`
(Testcontainers or shared dev DB).
