using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceCatalog.Infrastructure.Persistence;
using ServiceCatalog.Infrastructure.Persistence.Entities;
using Xunit;

namespace ServiceCatalog.API.IntegrationTests;

[Collection("catalog")]
public sealed class CatalogBrowseTests(CatalogFixture fixture)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [SkippableFact]
    public async Task List_classifications_returns_active_rows_ordered()
    {
        Skip.If(!fixture.IsEnabled, "Set INTEGRATION_TEST_PG or start Docker for integration tests.");
        await SeedAsync(fixture);
        var client = fixture.Factory!.CreateClient();

        var response = await client.GetAsync(new Uri("/api/v1/catalog/classifications", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<List<ClassificationJson>>(JsonOptions);
        Assert.NotNull(data);
        Assert.True(data.Count >= 1);
        Assert.Equal("1", data[0].Code);
    }

    [SkippableFact]
    public async Task List_services_hides_unpublished_and_inactive()
    {
        Skip.If(!fixture.IsEnabled, "Set INTEGRATION_TEST_PG or start Docker for integration tests.");
        await SeedAsync(fixture);
        var client = fixture.Factory!.CreateClient();

        var response = await client
            .GetAsync(new Uri("/api/v1/catalog/classifications/1/services?page=1&pageSize=20", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        var envelope = await response.Content.ReadFromJsonAsync<PagedJson>(JsonOptions);
        Assert.NotNull(envelope);
        Assert.Equal(1, envelope.TotalCount);
        Assert.Single(envelope.Items);
        Assert.Equal("10", envelope.Items[0].Id);
    }

    [SkippableFact]
    public async Task Get_service_returns_404_for_ineligible()
    {
        Skip.If(!fixture.IsEnabled, "Set INTEGRATION_TEST_PG or start Docker for integration tests.");
        await SeedAsync(fixture);
        var client = fixture.Factory!.CreateClient();

        var hidden = await client.GetAsync(new Uri("/api/v1/catalog/services/20", UriKind.Relative));
        Assert.Equal(System.Net.HttpStatusCode.NotFound, hidden.StatusCode);
    }

    private static async Task SeedAsync(CatalogFixture fixture)
    {
        using var scope = fixture.Factory!.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        db.ServiceDetails.RemoveRange(await db.ServiceDetails.ToListAsync());
        db.ServiceMainClassifications.RemoveRange(await db.ServiceMainClassifications.ToListAsync());
        await db.SaveChangesAsync();

        db.ServiceMainClassifications.Add(new ServiceMainClassification
        {
            Code = 1,
            NameAr = "تصنيف",
            NameEn = "Classification",
            ServiceDescription = "desc",
            ServiceOrder = 1,
            IsGeneral = 0,
            IsActive = true
        });

        db.ServiceDetails.AddRange(
            new ServiceDetail
            {
                Id = 10,
                MainCode = 1,
                SubCode = 0,
                NameAr = "منشور",
                NameEn = "Published",
                IsPublished = true,
                IsDeleted = false,
                IsActive = true,
                OrderDisplay = 1,
                IsNew = false,
                RequireLocation = false
            },
            new ServiceDetail
            {
                Id = 20,
                MainCode = 1,
                SubCode = 0,
                NameAr = "مسودة",
                NameEn = "Draft",
                IsPublished = false,
                IsDeleted = false,
                IsActive = true,
                OrderDisplay = 2,
                IsNew = false,
                RequireLocation = false
            });

        await db.SaveChangesAsync();
    }

    private sealed record ClassificationJson(string Code, string? NameAr, string? NameEn);

    private sealed record PagedJson(int Page, int PageSize, int TotalCount, List<ServiceItemJson> Items);

    private sealed record ServiceItemJson(string Id);
}
