using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceCatalog.Infrastructure.Persistence;
using ServiceCatalog.Infrastructure.Persistence.Entities;

namespace ServiceCatalog.API.IntegrationTests;

/// <summary>
/// Anonymous HTTP client parity with public catalog visibility (Story 3 / integrators).
/// </summary>
[Collection("catalog")]
public sealed class IntegratorParityTests(CatalogFixture fixture)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [SkippableFact]
    public async Task Anonymous_client_sees_only_published_active_services_for_classification()
    {
        Skip.If(!fixture.IsEnabled, "Set INTEGRATION_TEST_PG or start Docker for integration tests.");
        await SeedBrowseFixtureAsync(fixture);

        using var request = new HttpRequestMessage(HttpMethod.Get,
            new Uri("/api/v1/catalog/classifications/1/services?page=1&pageSize=20", UriKind.Relative));
        // Explicit anonymous integrator client (no Authorization header).
        request.Headers.Remove("Authorization");

        var client = fixture.Factory!.CreateClient();
        var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var envelope = await response.Content.ReadFromJsonAsync<PagedJson>(JsonOptions);
        Assert.NotNull(envelope);
        Assert.Equal(1, envelope.TotalCount);
        Assert.Single(envelope.Items);
        Assert.Equal("10", envelope.Items[0].Id);
    }

    private static async Task SeedBrowseFixtureAsync(CatalogFixture fixture)
    {
        using var scope = fixture.Factory!.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        db.ServiceSteps.RemoveRange(await db.ServiceSteps.ToListAsync());
        db.ServiceDeliveryChannels.RemoveRange(await db.ServiceDeliveryChannels.ToListAsync());
        db.ServiceRequirements.RemoveRange(await db.ServiceRequirements.ToListAsync());
        db.ServiceDocuments.RemoveRange(await db.ServiceDocuments.ToListAsync());
        db.ServiceFaqs.RemoveRange(await db.ServiceFaqs.ToListAsync());
        db.ServiceContacts.RemoveRange(await db.ServiceContacts.ToListAsync());
        db.ServiceBeneficiaries.RemoveRange(await db.ServiceBeneficiaries.ToListAsync());
        db.ServiceFees.RemoveRange(await db.ServiceFees.ToListAsync());
        db.ServiceSlas.RemoveRange(await db.ServiceSlas.ToListAsync());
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

    private sealed record PagedJson(int Page, int PageSize, int TotalCount, List<ServiceItemJson> Items);

    private sealed record ServiceItemJson(string Id);
}
