# Quickstart: 001-public-catalog-read

## Prerequisites

- .NET **10** SDK (matches `src/ServiceCatalog.API/ServiceCatalog.API.csproj`).
- **PostgreSQL** 14+ reachable locally or in CI.
- Repository cloned with branch **`001-public-catalog-read`** checked out.

## Configuration

1. Set connection string (user secrets or environment), for example:

   ```bash
   dotnet user-secrets set "ConnectionStrings:Catalog" "Host=localhost;Port=5432;Database=servicecatalog;Username=...;Password=..." --project src/ServiceCatalog.API
   ```

2. Apply EF Core migrations (requires PostgreSQL reachable with the connection string from step 1):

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

Integration tests use **Testcontainers** PostgreSQL when Docker is running. If Docker is not
available, set **`INTEGRATION_TEST_PG`** to a disposable PostgreSQL connection string so tests
run against that database; otherwise catalog integration tests are **skipped** (exit code 0).
