using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceCatalog.Infrastructure.Persistence;
using ServiceCatalog.Infrastructure.Persistence.Entities;

namespace ServiceCatalog.API.IntegrationTests;

[Collection("catalog")]
public sealed class ServiceDetailTests(CatalogFixture fixture)
{
    [SkippableFact]
    public async Task Get_service_returns_steps_ordered_by_order_display()
    {
        Skip.If(!fixture.IsEnabled, "Set INTEGRATION_TEST_PG or start Docker for integration tests.");
        await ClearAndSeedAggregateAsync(fixture);

        var client = fixture.Factory!.CreateClient();
        var response = await client.GetAsync(new Uri("/api/v1/catalog/services/99", UriKind.Relative));
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        var root = doc.RootElement;

        var steps = root.GetProperty("steps");
        Assert.Equal(2, steps.GetArrayLength());
        Assert.True(steps[0].GetProperty("order").GetDecimal() < steps[1].GetProperty("order").GetDecimal());
        Assert.Equal("أول", steps[0].GetProperty("textAr").GetString());
        Assert.Equal(0, root.GetProperty("faqs").GetArrayLength());
        Assert.Equal(1, root.GetProperty("fees").GetArrayLength());
    }

    [SkippableFact]
    public async Task Get_service_returns_404_when_not_publicly_visible()
    {
        Skip.If(!fixture.IsEnabled, "Set INTEGRATION_TEST_PG or start Docker for integration tests.");
        await ClearAndSeedAggregateAsync(fixture);

        var client = fixture.Factory!.CreateClient();
        var hidden = await client.GetAsync(new Uri("/api/v1/catalog/services/20", UriKind.Relative));
        Assert.Equal(System.Net.HttpStatusCode.NotFound, hidden.StatusCode);
    }

    private static async Task ClearAndSeedAggregateAsync(CatalogFixture fixture)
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

        var published = new ServiceDetail
        {
            Id = 99,
            MainCode = 1,
            SubCode = 0,
            NameAr = "خدمة",
            NameEn = "Service",
            IsPublished = true,
            IsDeleted = false,
            IsActive = true,
            OrderDisplay = 1,
            IsNew = false,
            RequireLocation = false
        };

        published.Steps.Add(new ServiceStep
        {
            Id = 901,
            ServiceId = 99,
            StepAr = "ثانٍ",
            StepEn = "Second",
            OrderDisplay = 2
        });
        published.Steps.Add(new ServiceStep
        {
            Id = 902,
            ServiceId = 99,
            StepAr = "أول",
            StepEn = "First",
            OrderDisplay = 1
        });

        published.Fees.Add(new ServiceFee
        {
            Id = Guid.NewGuid(),
            ServiceId = 99,
            FeeAmount = 10,
            Currency = "SAR",
            FeeDescriptionAr = "رسوم",
            FeeDescriptionEn = "Fee",
            OrderDisplay = 1
        });

        db.ServiceDetails.Add(published);

        db.ServiceDetails.Add(new ServiceDetail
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
}
