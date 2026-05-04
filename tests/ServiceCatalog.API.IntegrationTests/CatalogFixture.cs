using DotNet.Testcontainers.Builders;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ServiceCatalog.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace ServiceCatalog.API.IntegrationTests;

/// <summary>
/// Integration host: uses <c>INTEGRATION_TEST_PG</c> connection string when set, otherwise Testcontainers PostgreSQL (Docker).
/// </summary>
public sealed class CatalogFixture : IAsyncLifetime
{
    private PostgreSqlContainer? _container;

    public WebApplicationFactory<Program>? Factory { get; private set; }

    /// <summary>False when Docker is unavailable and no explicit connection string was provided.</summary>
    public bool IsEnabled { get; private set; }

    public async Task InitializeAsync()
    {
        var explicitCs = Environment.GetEnvironmentVariable("INTEGRATION_TEST_PG");
        if (!string.IsNullOrWhiteSpace(explicitCs))
        {
            Environment.SetEnvironmentVariable("ConnectionStrings__Catalog", explicitCs);
            IsEnabled = true;
        }
        else
        {
            try
            {
                _container = new PostgreSqlBuilder().Build();
                await _container.StartAsync();
                Environment.SetEnvironmentVariable("ConnectionStrings__Catalog", _container.GetConnectionString());
                IsEnabled = true;
            }
            catch (DockerUnavailableException)
            {
                IsEnabled = false;
                return;
            }
        }

        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting(WebHostDefaults.EnvironmentKey, Environments.Development);
        });

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (Factory is not null)
            await Factory.DisposeAsync();

        if (_container is not null)
            await _container.DisposeAsync();

        Environment.SetEnvironmentVariable("ConnectionStrings__Catalog", null);
    }
}

[CollectionDefinition("catalog")]
public sealed class CatalogCollection : ICollectionFixture<CatalogFixture>
{
}
