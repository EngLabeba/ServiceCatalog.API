using Microsoft.EntityFrameworkCore;
using ServiceCatalog.Infrastructure.Persistence.Entities;

namespace ServiceCatalog.Infrastructure.Persistence;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<ServiceMainClassification> ServiceMainClassifications => Set<ServiceMainClassification>();
    public DbSet<ServiceDetail> ServiceDetails => Set<ServiceDetail>();
    public DbSet<ServiceStep> ServiceSteps => Set<ServiceStep>();
    public DbSet<ServiceDeliveryChannel> ServiceDeliveryChannels => Set<ServiceDeliveryChannel>();
    public DbSet<ServiceRequirement> ServiceRequirements => Set<ServiceRequirement>();
    public DbSet<ServiceDocument> ServiceDocuments => Set<ServiceDocument>();
    public DbSet<ServiceFaq> ServiceFaqs => Set<ServiceFaq>();
    public DbSet<ServiceContact> ServiceContacts => Set<ServiceContact>();
    public DbSet<ServiceBeneficiary> ServiceBeneficiaries => Set<ServiceBeneficiary>();
    public DbSet<ServiceFee> ServiceFees => Set<ServiceFee>();
    public DbSet<ServiceSla> ServiceSlas => Set<ServiceSla>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");

        modelBuilder.Entity<ServiceMainClassification>(e =>
        {
            e.ToTable("service_main_classification");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasColumnName("code");
            e.Property(x => x.NameAr).HasColumnName("name_ar");
            e.Property(x => x.NameEn).HasColumnName("name_en");
            e.Property(x => x.ServiceDescription).HasColumnName("service_description");
            e.Property(x => x.ServiceOrder).HasColumnName("service_order");
            e.Property(x => x.IsGeneral).HasColumnName("is_general");
            e.Property(x => x.IsActive).HasColumnName("is_active");
        });

        modelBuilder.Entity<ServiceDetail>(e =>
        {
            e.ToTable("service_details");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MainCode).HasColumnName("main_code");
            e.Property(x => x.SubCode).HasColumnName("sub_code");
            e.Property(x => x.NameAr).HasColumnName("name_ar");
            e.Property(x => x.NameEn).HasColumnName("name_en");
            e.Property(x => x.ShortDescriptionAr).HasColumnName("short_description_ar");
            e.Property(x => x.ShortDescriptionEn).HasColumnName("short_description_en");
            e.Property(x => x.DescriptionAr).HasColumnName("description_ar");
            e.Property(x => x.DescriptionEn).HasColumnName("description_en");
            e.Property(x => x.IconUrl).HasColumnName("icon_url");
            e.Property(x => x.RequireLocation).HasColumnName("require_location");
            e.Property(x => x.IsNew).HasColumnName("is_new");
            e.Property(x => x.Url).HasColumnName("url");
            e.Property(x => x.EntryServiceUrl).HasColumnName("entry_service_url");
            e.Property(x => x.IsPublished).HasColumnName("is_published");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.IsActive).HasColumnName("is_active");
        });

        modelBuilder.Entity<ServiceStep>(e =>
        {
            e.ToTable("service_steps");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.StepAr).HasColumnName("step_ar");
            e.Property(x => x.StepEn).HasColumnName("step_en");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Steps).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceDeliveryChannel>(e =>
        {
            e.ToTable("service_delivery_channel");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.NameAr).HasColumnName("name_ar");
            e.Property(x => x.NameEn).HasColumnName("name_en");
            e.Property(x => x.MapUrl).HasColumnName("map_url");
            e.Property(x => x.ActivatedOn).HasColumnName("activated_on");
            e.HasOne(x => x.Service).WithMany(s => s.DeliveryChannels).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceRequirement>(e =>
        {
            e.ToTable("service_requirements");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.RequirementAr).HasColumnName("requirement_ar");
            e.Property(x => x.RequirementEn).HasColumnName("requirement_en");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Requirements).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceDocument>(e =>
        {
            e.ToTable("service_documents");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.DocumentNameAr).HasColumnName("document_name_ar");
            e.Property(x => x.DocumentNameEn).HasColumnName("document_name_en");
            e.Property(x => x.DescriptionAr).HasColumnName("description_ar");
            e.Property(x => x.DescriptionEn).HasColumnName("description_en");
            e.Property(x => x.IsMandatory).HasColumnName("is_mandatory");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Documents).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceFaq>(e =>
        {
            e.ToTable("service_faq");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.QuestionAr).HasColumnName("question_ar");
            e.Property(x => x.QuestionEn).HasColumnName("question_en");
            e.Property(x => x.AnswerAr).HasColumnName("answer_ar");
            e.Property(x => x.AnswerEn).HasColumnName("answer_en");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Faqs).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceContact>(e =>
        {
            e.ToTable("service_contact");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.ContactType).HasColumnName("contact_type");
            e.Property(x => x.ContactValue).HasColumnName("contact_value");
            e.Property(x => x.DisplayNameAr).HasColumnName("display_name_ar");
            e.Property(x => x.DisplayNameEn).HasColumnName("display_name_en");
            e.HasOne(x => x.Service).WithMany(s => s.Contacts).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceBeneficiary>(e =>
        {
            e.ToTable("service_beneficiaries");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.BeneficiaryTypeAr).HasColumnName("beneficiary_type_ar");
            e.Property(x => x.BeneficiaryTypeEn).HasColumnName("beneficiary_type_en");
            e.Property(x => x.DescriptionAr).HasColumnName("description_ar");
            e.Property(x => x.DescriptionEn).HasColumnName("description_en");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Beneficiaries).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceFee>(e =>
        {
            e.ToTable("service_fees");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.FeeAmount).HasColumnName("fee_amount");
            e.Property(x => x.Currency).HasColumnName("currency");
            e.Property(x => x.FeeDescriptionAr).HasColumnName("fee_description_ar");
            e.Property(x => x.FeeDescriptionEn).HasColumnName("fee_description_en");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Fees).HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<ServiceSla>(e =>
        {
            e.ToTable("service_slas");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ServiceId).HasColumnName("service_id");
            e.Property(x => x.DurationValue).HasColumnName("duration_value");
            e.Property(x => x.DurationUnitAr).HasColumnName("duration_unit_ar");
            e.Property(x => x.DurationUnitEn).HasColumnName("duration_unit_en");
            e.Property(x => x.DescriptionAr).HasColumnName("description_ar");
            e.Property(x => x.DescriptionEn).HasColumnName("description_en");
            e.Property(x => x.OrderDisplay).HasColumnName("order_display");
            e.HasOne(x => x.Service).WithMany(s => s.Slas).HasForeignKey(x => x.ServiceId);
        });
    }
}
