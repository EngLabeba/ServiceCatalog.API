using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceCatalog.Application.Catalog;
using ServiceCatalog.Infrastructure.Catalog;
using ServiceCatalog.Infrastructure.Persistence;

namespace ServiceCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<CatalogDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(CatalogDbContext).Assembly.GetName().Name)));

        services.AddScoped<ICatalogReadStore, EfCatalogReadStore>();

        return services;
    }
}
