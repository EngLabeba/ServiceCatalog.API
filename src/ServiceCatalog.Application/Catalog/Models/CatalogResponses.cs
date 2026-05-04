namespace ServiceCatalog.Application.Catalog.Models;

public sealed record MainClassificationResponse(
    string Code,
    string? NameAr,
    string? NameEn,
    string? Description,
    decimal Order,
    bool IsGeneral);

public sealed record ServiceSummaryDto(
    string Id,
    string MainCode,
    string SubCode,
    string? NameAr,
    string? NameEn,
    string? ShortDescriptionAr,
    string? ShortDescriptionEn,
    bool IsNew,
    decimal OrderDisplay);

public sealed record ListServicesPage(
    bool MainClassificationExists,
    IReadOnlyList<ServiceSummaryDto> Items,
    int TotalCount);

public sealed record ServiceStepDto(decimal Order, string? TextAr, string? TextEn);

public sealed record DeliveryChannelDto(string? NameAr, string? NameEn, string? MapUrl, DateTimeOffset? ActivatedOn);

public sealed record RequirementDto(decimal Order, string? TextAr, string? TextEn);

public sealed record DocumentDto(
    decimal Order,
    string? NameAr,
    string? NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    bool IsMandatory);

public sealed record FaqDto(
    decimal Order,
    string? QuestionAr,
    string? QuestionEn,
    string? AnswerAr,
    string? AnswerEn);

public sealed record ContactDto(string? ContactType, string? ContactValue, string? DisplayNameAr, string? DisplayNameEn);

public sealed record BeneficiaryDto(
    decimal Order,
    string? TypeAr,
    string? TypeEn,
    string? DescriptionAr,
    string? DescriptionEn);

public sealed record FeeDto(
    decimal Order,
    decimal? Amount,
    string? Currency,
    string? DescriptionAr,
    string? DescriptionEn);

public sealed record SlaDto(
    decimal? DurationValue,
    string? DurationUnitAr,
    string? DurationUnitEn,
    string? DescriptionAr,
    string? DescriptionEn);

public sealed record ServiceDetailDto(
    string Id,
    string MainCode,
    string SubCode,
    string? NameAr,
    string? NameEn,
    string? ShortDescriptionAr,
    string? ShortDescriptionEn,
    bool IsNew,
    decimal OrderDisplay,
    string? DescriptionAr,
    string? DescriptionEn,
    string? IconUrl,
    string? PublicUrl,
    string? EntryServiceUrl,
    IReadOnlyList<ServiceStepDto> Steps,
    IReadOnlyList<DeliveryChannelDto> Channels,
    IReadOnlyList<RequirementDto> Requirements,
    IReadOnlyList<DocumentDto> Documents,
    IReadOnlyList<FaqDto> Faqs,
    IReadOnlyList<ContactDto> Contacts,
    IReadOnlyList<BeneficiaryDto> Beneficiaries,
    IReadOnlyList<FeeDto> Fees,
    IReadOnlyList<SlaDto> Slas);
