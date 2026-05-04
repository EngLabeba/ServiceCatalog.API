# ServiceCatalog.API

.NET **10** solution for the **public read catalog** surface (feature `001-public-catalog-read`): active classifications, paged published services per classification, and published service aggregates with nested collections.

## Repository layout

| Path | Role |
|------|------|
| `src/ServiceCatalog.Domain` | Domain types |
| `src/ServiceCatalog.Application` | Queries, FluentValidation, request dispatching |
| `src/ServiceCatalog.Infrastructure` | EF Core + Npgsql, migrations, read store |
| `src/ServiceCatalog.API` | ASP.NET Core host, controllers, Serilog, Problem Details |
| `tests/ServiceCatalog.API.IntegrationTests` | Integration tests (Testcontainers PostgreSQL or explicit connection string) |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **PostgreSQL** 14+ for local runs and for `dotnet ef database update`

Configure the catalog database with **`ConnectionStrings:Catalog`** (see [quickstart](specs/001-public-catalog-read/quickstart.md) for `dotnet user-secrets` and EF commands).

## Build and test

```bash
dotnet build
dotnet test
```

Integration tests start a disposable PostgreSQL container when **Docker** is available. If not, set environment variable **`INTEGRATION_TEST_PG`** to a PostgreSQL connection string; otherwise catalog tests are **skipped** and `dotnet test` still succeeds.

## Specification

Design and contract artifacts live under `specs/001-public-catalog-read/` (including `contracts/openapi.yaml` and `quickstart.md`).
