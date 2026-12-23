using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TraineeOperatorPayrollPeriodConfiguration : IEntityTypeConfiguration<TraineeOperatorPayrollPeriod>
{
    public void Configure(EntityTypeBuilder<TraineeOperatorPayrollPeriod> entity)
    {
        entity.ToTable("TraineeOperatorPayrollPeriods", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PeriodCode });
        entity.Property(e => e.TotalDisbursedPayrollMxn).HasPrecision(18, 2);
        entity.Property(e => e.AverageGraduationGrade).HasPrecision(18, 2);
    }
}

internal sealed class OperationalIncidentReportConfiguration : IEntityTypeConfiguration<OperationalIncidentReport>
{
    public void Configure(EntityTypeBuilder<OperationalIncidentReport> entity)
    {
        entity.ToTable("OperationalIncidentReports", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.IncidentFolio });
        entity.Property(e => e.EstimatedDamageCostMxn).HasPrecision(18, 2);
    }
}

internal sealed class VehicleInspectionChecklistConfiguration : IEntityTypeConfiguration<VehicleInspectionChecklist>
{
    public void Configure(EntityTypeBuilder<VehicleInspectionChecklist> entity)
    {
        entity.ToTable("VehicleInspectionChecklists", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ChecklistFolio });
        entity.Property(e => e.CurrentOdometerKm).HasPrecision(18, 2);
    }
}

internal sealed class InspectionChecklistItemConfiguration : IEntityTypeConfiguration<InspectionChecklistItem>
{
    public void Configure(EntityTypeBuilder<InspectionChecklistItem> entity)
    {
        entity.ToTable("InspectionChecklistItems", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ChecklistId });
    }
}

internal sealed class DigitalEvidenceAttachmentConfiguration : IEntityTypeConfiguration<DigitalEvidenceAttachment>
{
    public void Configure(EntityTypeBuilder<DigitalEvidenceAttachment> entity)
    {
        entity.ToTable("DigitalEvidenceAttachments", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ModuleName, e.AssociatedRecordFolio });
    }
}

internal sealed class UnitOfMeasurementSatConfiguration : IEntityTypeConfiguration<UnitOfMeasurementSat>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasurementSat> entity)
    {
        entity.ToTable("UnitsOfMeasurementSat", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SatCode });
    }
}

internal sealed class HazmatPackagingSatCatalogConfiguration : IEntityTypeConfiguration<HazmatPackagingSatCatalog>
{
    public void Configure(EntityTypeBuilder<HazmatPackagingSatCatalog> entity)
    {
        entity.ToTable("HazmatPackagingSatCatalogs", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SatHazmatCode });
    }
}

internal sealed class SavingsFundPeriodEnrollmentConfiguration : IEntityTypeConfiguration<SavingsFundPeriodEnrollment>
{
    public void Configure(EntityTypeBuilder<SavingsFundPeriodEnrollment> entity)
    {
        entity.ToTable("SavingsFundPeriodEnrollments", "Payroll");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SavingsPeriodYear, e.EmployeeId });
        entity.Property(e => e.BiweeklyContributionAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.CompanyMatchingPercentage).HasPrecision(18, 2);
        entity.Property(e => e.TotalAccumulatedBalanceMxn).HasPrecision(18, 2);
    }
}

internal sealed class TravelAdvanceConsolidationConfiguration : IEntityTypeConfiguration<TravelAdvanceConsolidation>
{
    public void Configure(EntityTypeBuilder<TravelAdvanceConsolidation> entity)
    {
        entity.ToTable("TravelAdvanceConsolidations", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ConsolidationFolio });
        entity.Property(e => e.TotalUnifiedAmountMxn).HasPrecision(18, 2);
    }
}

internal sealed class CommercialAgreementSupplementConfiguration : IEntityTypeConfiguration<CommercialAgreementSupplement>
{
    public void Configure(EntityTypeBuilder<CommercialAgreementSupplement> entity)
    {
        entity.ToTable("CommercialAgreementSupplements", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BaseAgreementId, e.SupplementFolio });
        entity.Property(e => e.AdjustedRateMxn).HasPrecision(18, 2);
    }
}

internal sealed class SystemChangelogAndHelpArticleConfiguration : IEntityTypeConfiguration<SystemChangelogAndHelpArticle>
{
    public void Configure(EntityTypeBuilder<SystemChangelogAndHelpArticle> entity)
    {
        entity.ToTable("SystemChangelogAndHelpArticles", "Core");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ArticleCode });
    }
}

internal sealed class ScreenValidationTelemetryConfiguration : IEntityTypeConfiguration<ScreenValidationTelemetry>
{
    public void Configure(EntityTypeBuilder<ScreenValidationTelemetry> entity)
    {
        entity.ToTable("ScreenValidationTelemetries", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScreenKey, e.FieldName }).HasDatabaseName("IX_ScreenValidationTelemetries_CompanyId_ScreenKey_FieldName");
    }
}

internal sealed class ScreenKnowledgeEntryConfiguration : IEntityTypeConfiguration<ScreenKnowledgeEntry>
{
    public void Configure(EntityTypeBuilder<ScreenKnowledgeEntry> entity)
    {
        entity.ToTable("ScreenKnowledgeEntries", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScreenKey, e.TopicCode }).HasDatabaseName("IX_ScreenKnowledgeEntries_CompanyId_ScreenKey_TopicCode");
        entity.Property(e => e.OfficialGuidanceEs).HasMaxLength(2400).IsRequired();
    }
}

internal sealed class SupportChatSessionConfiguration : IEntityTypeConfiguration<SupportChatSession>
{
    public void Configure(EntityTypeBuilder<SupportChatSession> entity)
    {
        entity.ToTable("SupportChatSessions", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.Status }).HasDatabaseName("IX_SupportChatSessions_CompanyId_UserId_Status");
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.Priority }).HasDatabaseName("IX_SupportChatSessions_CompanyId_Status_Priority");
    }
}

internal sealed class SupportChatMessageConfiguration : IEntityTypeConfiguration<SupportChatMessage>
{
    public void Configure(EntityTypeBuilder<SupportChatMessage> entity)
    {
        entity.ToTable("SupportChatMessages", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SessionId, e.SentAtUtc }).HasDatabaseName("IX_SupportChatMessages_CompanyId_SessionId_SentAtUtc");
        entity.Property(e => e.AiConfidenceScore).HasPrecision(18, 4);
    }
}

internal sealed class TenantCopilotSettingsConfiguration : IEntityTypeConfiguration<TenantCopilotSettings>
{
    public void Configure(EntityTypeBuilder<TenantCopilotSettings> entity)
    {
        entity.ToTable("TenantCopilotSettings", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => e.CompanyId).IsUnique().HasDatabaseName("IX_TenantCopilotSettings_CompanyId");
        entity.Property(e => e.ConfidenceThreshold).HasPrecision(18, 4);
    }
}

internal sealed class OrderClassificationConfiguration : IEntityTypeConfiguration<OrderClassification>
{
    public void Configure(EntityTypeBuilder<OrderClassification> entity)
    {
        entity.ToTable("OrderClassifications", "Operations");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class CustomerTransferClientConfiguration : IEntityTypeConfiguration<CustomerTransferClient>
{
    public void Configure(EntityTypeBuilder<CustomerTransferClient> entity)
    {
        entity.ToTable("CustomerTransferClients", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
        entity.Property(e => e.Code).HasMaxLength(50);
        entity.Property(e => e.Name).HasMaxLength(200);
        entity.Property(e => e.TaxId).HasMaxLength(20);
    }
}

internal sealed class ProductCodeSequenceConfigurationConfiguration : IEntityTypeConfiguration<ProductCodeSequenceConfiguration>
{
    public void Configure(EntityTypeBuilder<ProductCodeSequenceConfiguration> entity)
    {
        entity.ToTable("ProductCodeSequenceConfigurations", "Commercial");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CodeType });
        entity.Property(e => e.CodeType).HasMaxLength(20);
        entity.Property(e => e.PrefixSeries).HasMaxLength(50);
    }
}

internal sealed class TravelExpenseProofTaxItemConfiguration : IEntityTypeConfiguration<TravelExpenseProofTaxItem>
{
    public void Configure(EntityTypeBuilder<TravelExpenseProofTaxItem> entity)
    {
        entity.ToTable("TravelExpenseProofTaxItems", "Expenses");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TravelExpenseProofId });
        entity.Property(e => e.TaxType).HasMaxLength(50);
        entity.Property(e => e.RatePercentage).HasPrecision(18, 4);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
    }
}

internal sealed class BillingConceptExternalSystemMappingConfiguration : IEntityTypeConfiguration<BillingConceptExternalSystemMapping>
{
    public void Configure(EntityTypeBuilder<BillingConceptExternalSystemMapping> entity)
    {
        entity.ToTable("BillingConceptExternalSystemMappings", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BillingConceptCatalogItemId, e.ExternalSystemId });
        entity.Property(e => e.ExternalCode).HasMaxLength(100);
    }
}
