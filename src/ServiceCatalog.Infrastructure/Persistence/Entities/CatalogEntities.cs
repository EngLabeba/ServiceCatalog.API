namespace ServiceCatalog.Infrastructure.Persistence.Entities;

public sealed class ServiceMainClassification
{
    public decimal Code { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal ServiceOrder { get; set; }
    public decimal IsGeneral { get; set; }
    public bool IsActive { get; set; }
}

public sealed class ServiceDetail
{
    public decimal Id { get; set; }
    public decimal MainCode { get; set; }
    public decimal SubCode { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? ShortDescriptionAr { get; set; }
    public string? ShortDescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? IconUrl { get; set; }
    public bool RequireLocation { get; set; }
    public bool IsNew { get; set; }
    public string? Url { get; set; }
    public string? EntryServiceUrl { get; set; }
    public bool IsPublished { get; set; }
    public decimal OrderDisplay { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }

    public ICollection<ServiceStep> Steps { get; set; } = new List<ServiceStep>();
    public ICollection<ServiceDeliveryChannel> DeliveryChannels { get; set; } = new List<ServiceDeliveryChannel>();
    public ICollection<ServiceRequirement> Requirements { get; set; } = new List<ServiceRequirement>();
    public ICollection<ServiceDocument> Documents { get; set; } = new List<ServiceDocument>();
    public ICollection<ServiceFaq> Faqs { get; set; } = new List<ServiceFaq>();
    public ICollection<ServiceContact> Contacts { get; set; } = new List<ServiceContact>();
    public ICollection<ServiceBeneficiary> Beneficiaries { get; set; } = new List<ServiceBeneficiary>();
    public ICollection<ServiceFee> Fees { get; set; } = new List<ServiceFee>();
    public ICollection<ServiceSla> Slas { get; set; } = new List<ServiceSla>();
}

public sealed class ServiceStep
{
    public decimal Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string? StepAr { get; set; }
    public string? StepEn { get; set; }
    public decimal? OrderDisplay { get; set; }
}

public sealed class ServiceDeliveryChannel
{
    public decimal Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public string? MapUrl { get; set; }
    public DateTimeOffset? ActivatedOn { get; set; }
}

public sealed class ServiceRequirement
{
    public decimal Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string? RequirementAr { get; set; }
    public string? RequirementEn { get; set; }
    public decimal? OrderDisplay { get; set; }
}

public sealed class ServiceDocument
{
    public decimal Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string? DocumentNameAr { get; set; }
    public string? DocumentNameEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public bool IsMandatory { get; set; }
    public decimal? OrderDisplay { get; set; }
}

public sealed class ServiceFaq
{
    public decimal Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string? QuestionAr { get; set; }
    public string? QuestionEn { get; set; }
    public string? AnswerAr { get; set; }
    public string? AnswerEn { get; set; }
    public decimal? OrderDisplay { get; set; }
}

public sealed class ServiceContact
{
    public decimal Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string? ContactType { get; set; }
    public string? ContactValue { get; set; }
    public string? DisplayNameAr { get; set; }
    public string? DisplayNameEn { get; set; }
}

public sealed class ServiceBeneficiary
{
    public Guid Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public string BeneficiaryTypeAr { get; set; } = string.Empty;
    public string BeneficiaryTypeEn { get; set; } = string.Empty;
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public decimal? OrderDisplay { get; set; }
}

public sealed class ServiceFee
{
    public Guid Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public decimal? FeeAmount { get; set; }
    public string? Currency { get; set; }
    public string FeeDescriptionAr { get; set; } = string.Empty;
    public string FeeDescriptionEn { get; set; } = string.Empty;
    public decimal? OrderDisplay { get; set; }
}

public sealed class ServiceSla
{
    public Guid Id { get; set; }
    public decimal ServiceId { get; set; }
    public ServiceDetail? Service { get; set; }
    public decimal? DurationValue { get; set; }
    public string? DurationUnitAr { get; set; }
    public string? DurationUnitEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? DescriptionEn { get; set; }
    public decimal? OrderDisplay { get; set; }
}
