using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ServiceCatalog.Application.Catalog;
using ServiceCatalog.Application.Catalog.Models;
using ServiceCatalog.Infrastructure.Persistence;
using ServiceCatalog.Infrastructure.Persistence.Entities;
using ServiceCatalog.Infrastructure.Persistence.Queries;

namespace ServiceCatalog.Infrastructure.Catalog;

public sealed class EfCatalogReadStore(CatalogDbContext db) : ICatalogReadStore
{
    public async Task<IReadOnlyList<MainClassificationResponse>> ListMainClassificationsAsync(
        CancellationToken cancellationToken)
    {
        var rows = await db.ServiceMainClassifications.AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.ServiceOrder)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return rows.Select(c => new MainClassificationResponse(
                FormatCode(c.Code),
                c.NameAr,
                c.NameEn,
                c.ServiceDescription,
                c.ServiceOrder,
                c.IsGeneral != 0))
            .ToList();
    }

    public async Task<ListServicesPage> ListPublishedServicesAsync(
        decimal mainCode,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var classificationExists = await db.ServiceMainClassifications.AsNoTracking()
            .AnyAsync(c => c.Code == mainCode && c.IsActive, cancellationToken)
            .ConfigureAwait(false);

        if (!classificationExists)
            return new ListServicesPage(false, Array.Empty<ServiceSummaryDto>(), 0);

        var query = db.ServiceDetails.AsNoTracking()
            .PubliclyVisible()
            .Where(s => s.MainCode == mainCode)
            .OrderBy(s => s.OrderDisplay)
            .ThenBy(s => s.Id);

        var total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new ServiceSummaryDto(
                FormatCode(s.Id),
                FormatCode(s.MainCode),
                FormatCode(s.SubCode),
                s.NameAr,
                s.NameEn,
                s.ShortDescriptionAr,
                s.ShortDescriptionEn,
                s.IsNew,
                s.OrderDisplay))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new ListServicesPage(true, items, total);
    }

    public async Task<ServiceDetailDto?> GetPublishedServiceAsync(
        decimal serviceId,
        CancellationToken cancellationToken)
    {
        var service = await db.ServiceDetails.AsNoTracking()
            .AsSplitQuery()
            .Include(s => s.Steps)
            .Include(s => s.DeliveryChannels)
            .Include(s => s.Requirements)
            .Include(s => s.Documents)
            .Include(s => s.Faqs)
            .Include(s => s.Contacts)
            .Include(s => s.Beneficiaries)
            .Include(s => s.Fees)
            .Include(s => s.Slas)
            .PubliclyVisible()
            .FirstOrDefaultAsync(s => s.Id == serviceId, cancellationToken)
            .ConfigureAwait(false);

        if (service is null)
            return null;

        return new ServiceDetailDto(
            FormatCode(service.Id),
            FormatCode(service.MainCode),
            FormatCode(service.SubCode),
            service.NameAr,
            service.NameEn,
            service.ShortDescriptionAr,
            service.ShortDescriptionEn,
            service.IsNew,
            service.OrderDisplay,
            service.DescriptionAr,
            service.DescriptionEn,
            service.IconUrl,
            service.Url,
            service.EntryServiceUrl,
            service.Steps.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new ServiceStepDto(x.OrderDisplay ?? 0, x.StepAr, x.StepEn)).ToList(),
            service.DeliveryChannels.OrderBy(x => x.Id)
                .Select(x => new DeliveryChannelDto(x.NameAr, x.NameEn, x.MapUrl, x.ActivatedOn)).ToList(),
            service.Requirements.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new RequirementDto(x.OrderDisplay ?? 0, x.RequirementAr, x.RequirementEn)).ToList(),
            service.Documents.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new DocumentDto(
                    x.OrderDisplay ?? 0,
                    x.DocumentNameAr,
                    x.DocumentNameEn,
                    x.DescriptionAr,
                    x.DescriptionEn,
                    x.IsMandatory)).ToList(),
            service.Faqs.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new FaqDto(
                    x.OrderDisplay ?? 0,
                    x.QuestionAr,
                    x.QuestionEn,
                    x.AnswerAr,
                    x.AnswerEn)).ToList(),
            service.Contacts.OrderBy(x => x.Id)
                .Select(x => new ContactDto(x.ContactType, x.ContactValue, x.DisplayNameAr, x.DisplayNameEn)).ToList(),
            service.Beneficiaries.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new BeneficiaryDto(
                    x.OrderDisplay ?? 0,
                    x.BeneficiaryTypeAr,
                    x.BeneficiaryTypeEn,
                    x.DescriptionAr,
                    x.DescriptionEn)).ToList(),
            service.Fees.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new FeeDto(
                    x.OrderDisplay ?? 0,
                    x.FeeAmount,
                    x.Currency,
                    x.FeeDescriptionAr,
                    x.FeeDescriptionEn)).ToList(),
            service.Slas.OrderBy(x => x.OrderDisplay).ThenBy(x => x.Id)
                .Select(x => new SlaDto(
                    x.DurationValue,
                    x.DurationUnitAr,
                    x.DurationUnitEn,
                    x.DescriptionAr,
                    x.DescriptionEn)).ToList());
    }

    private static string FormatCode(decimal value) =>
        value.ToString("0.################", CultureInfo.InvariantCulture);
}
