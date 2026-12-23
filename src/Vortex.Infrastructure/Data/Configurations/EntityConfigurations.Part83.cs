using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CustomerAccountStatementItemConfiguration : IEntityTypeConfiguration<CustomerAccountStatementItem>
{
    public void Configure(EntityTypeBuilder<CustomerAccountStatementItem> entity)
    {
        entity.ToTable("CustomerAccountStatementItems", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class CustomerPaymentReceiptConfiguration : IEntityTypeConfiguration<CustomerPaymentReceipt>
{
    public void Configure(EntityTypeBuilder<CustomerPaymentReceipt> entity)
    {
        entity.ToTable("CustomerPaymentReceipts", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.PaymentFolio });
    }
}

internal sealed class CustomerGeofenceLocationConfiguration : IEntityTypeConfiguration<CustomerGeofenceLocation>
{
    public void Configure(EntityTypeBuilder<CustomerGeofenceLocation> entity)
    {
        entity.ToTable("CustomerGeofenceLocations", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.LocationType });
    }
}

internal sealed class CustomerPortalAuditSessionConfiguration : IEntityTypeConfiguration<CustomerPortalAuditSession>
{
    public void Configure(EntityTypeBuilder<CustomerPortalAuditSession> entity)
    {
        entity.ToTable("CustomerPortalAuditSessions", "CustomerPortal");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PortalAccountId });
        entity.HasIndex(e => new { e.CompanyId, e.SessionTimestampUtc });
    }
}

internal sealed class CommercialFreightAgreementConfiguration : IEntityTypeConfiguration<CommercialFreightAgreement>
{
    public void Configure(EntityTypeBuilder<CommercialFreightAgreement> entity)
    {
        entity.ToTable("CommercialFreightAgreements", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AgreementFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class AgreementRouteTariffItemConfiguration : IEntityTypeConfiguration<AgreementRouteTariffItem>
{
    public void Configure(EntityTypeBuilder<AgreementRouteTariffItem> entity)
    {
        entity.ToTable("AgreementRouteTariffItems", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialFreightAgreementId });
        entity.HasIndex(e => new { e.CompanyId, e.OriginCity, e.DestinationCity });
    }
}

internal sealed class FreightPricingQuoteConfiguration : IEntityTypeConfiguration<FreightPricingQuote>
{
    public void Configure(EntityTypeBuilder<FreightPricingQuote> entity)
    {
        entity.ToTable("FreightPricingQuotes", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.QuoteFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class FreightPricingSimulationConfiguration : IEntityTypeConfiguration<FreightPricingSimulation>
{
    public void Configure(EntityTypeBuilder<FreightPricingSimulation> entity)
    {
        entity.ToTable("FreightPricingSimulations", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FreightPricingQuoteId });
        entity.HasIndex(e => new { e.CompanyId, e.SimulationFolio }).IsUnique();
    }
}

internal sealed class DynamicKmTariffMatrixConfiguration : IEntityTypeConfiguration<DynamicKmTariffMatrix>
{
    public void Configure(EntityTypeBuilder<DynamicKmTariffMatrix> entity)
    {
        entity.ToTable("DynamicKmTariffMatrices", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.VehicleType });
        entity.HasIndex(e => new { e.CompanyId, e.MinKmRange, e.MaxKmRange });
    }
}

internal sealed class ManueverChargeTariffConfiguration : IEntityTypeConfiguration<ManueverChargeTariff>
{
    public void Configure(EntityTypeBuilder<ManueverChargeTariff> entity)
    {
        entity.ToTable("ManueverChargeTariffs", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ManueverCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ServiceType });
    }
}

internal sealed class FreightQuoteClauseConfiguration : IEntityTypeConfiguration<FreightQuoteClause>
{
    public void Configure(EntityTypeBuilder<FreightQuoteClause> entity)
    {
        entity.ToTable("FreightQuoteClauses", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ClauseCode }).IsUnique();
    }
}

internal sealed class PricingSystemParameterConfiguration : IEntityTypeConfiguration<PricingSystemParameter>
{
    public void Configure(EntityTypeBuilder<PricingSystemParameter> entity)
    {
        entity.ToTable("PricingSystemParameters", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ParameterKey }).IsUnique();
    }
}

internal sealed class PricingAgreementApprovalLogConfiguration : IEntityTypeConfiguration<PricingAgreementApprovalLog>
{
    public void Configure(EntityTypeBuilder<PricingAgreementApprovalLog> entity)
    {
        entity.ToTable("PricingAgreementApprovalLogs", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialFreightAgreementId });
        entity.HasIndex(e => new { e.CompanyId, e.ApprovalLevel });
    }
}

internal sealed class FreightQuoteNotificationLogConfiguration : IEntityTypeConfiguration<FreightQuoteNotificationLog>
{
    public void Configure(EntityTypeBuilder<FreightQuoteNotificationLog> entity)
    {
        entity.ToTable("FreightQuoteNotificationLogs", "Pricing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FreightPricingQuoteId });
    }
}

internal sealed class SystemModuleHierarchyItemConfiguration : IEntityTypeConfiguration<SystemModuleHierarchyItem>
{
    public void Configure(EntityTypeBuilder<SystemModuleHierarchyItem> entity)
    {
        entity.ToTable("SystemModuleHierarchyItems", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ModuleCode });
        entity.HasIndex(e => new { e.CompanyId, e.ParentModuleId });
    }
}

internal sealed class SecurityProfileRoleConfiguration : IEntityTypeConfiguration<SecurityProfileRole>
{
    public void Configure(EntityTypeBuilder<SecurityProfileRole> entity)
    {
        entity.ToTable("SecurityProfileRoles", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ProfileCode });
    }
}

internal sealed class ScreenPonderationWeightConfiguration : IEntityTypeConfiguration<ScreenPonderationWeight>
{
    public void Configure(EntityTypeBuilder<ScreenPonderationWeight> entity)
    {
        entity.ToTable("ScreenPonderationWeights", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScreenReference });
    }
}

internal sealed class SystemBroadcastNoticeConfiguration : IEntityTypeConfiguration<SystemBroadcastNotice>
{
    public void Configure(EntityTypeBuilder<SystemBroadcastNotice> entity)
    {
        entity.ToTable("SystemBroadcastNotices", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.NoticeCode });
        entity.HasIndex(e => new { e.CompanyId, e.IsActive });
    }
}

internal sealed class TechnicalModuleDocumentationConfiguration : IEntityTypeConfiguration<TechnicalModuleDocumentation>
{
    public void Configure(EntityTypeBuilder<TechnicalModuleDocumentation> entity)
    {
        entity.ToTable("TechnicalModuleDocumentations", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ModuleCode });
    }
}

internal sealed class SystemPageVisitAuditLogConfiguration : IEntityTypeConfiguration<SystemPageVisitAuditLog>
{
    public void Configure(EntityTypeBuilder<SystemPageVisitAuditLog> entity)
    {
        entity.ToTable("SystemPageVisitAuditLogs", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ScreenReference });
        entity.HasIndex(e => new { e.CompanyId, e.Username });
        entity.HasIndex(e => new { e.CompanyId, e.AccessTimestampUtc });
    }
}

internal sealed class CompanySystemConfigurationParameterConfiguration : IEntityTypeConfiguration<CompanySystemConfigurationParameter>
{
    public void Configure(EntityTypeBuilder<CompanySystemConfigurationParameter> entity)
    {
        entity.ToTable("CompanySystemConfigurationParameters", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ParameterKey });
    }
}

internal sealed class WorkflowActiveValidationRuleConfiguration : IEntityTypeConfiguration<WorkflowActiveValidationRule>
{
    public void Configure(EntityTypeBuilder<WorkflowActiveValidationRule> entity)
    {
        entity.ToTable("WorkflowActiveValidationRules", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.WorkflowArea });
        entity.HasIndex(e => new { e.CompanyId, e.ValidationRuleCode });
    }
}

internal sealed class StatusColorPaletteSchemeConfiguration : IEntityTypeConfiguration<StatusColorPaletteScheme>
{
    public void Configure(EntityTypeBuilder<StatusColorPaletteScheme> entity)
    {
        entity.ToTable("StatusColorPaletteSchemes", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.ContextCategory, e.StatusCode });
    }
}

internal sealed class UserCredentialRecoveryAuditConfiguration : IEntityTypeConfiguration<UserCredentialRecoveryAudit>
{
    public void Configure(EntityTypeBuilder<UserCredentialRecoveryAudit> entity)
    {
        entity.ToTable("UserCredentialRecoveryAudits", "Administration");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Username });
        entity.HasIndex(e => new { e.CompanyId, e.ResetTokenHash });
    }
}

internal sealed class AdvancedBillingMasterInvoiceConfiguration : IEntityTypeConfiguration<AdvancedBillingMasterInvoice>
{
    public void Configure(EntityTypeBuilder<AdvancedBillingMasterInvoice> entity)
    {
        entity.ToTable("AdvancedBillingMasterInvoices", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.SatUuid });
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceStatus });
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TransferredIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.OutstandingBalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
    }
}

internal sealed class AdvancedBillingInvoiceLineItemConfiguration : IEntityTypeConfiguration<AdvancedBillingInvoiceLineItem>
{
    public void Configure(EntityTypeBuilder<AdvancedBillingInvoiceLineItem> entity)
    {
        entity.ToTable("AdvancedBillingInvoiceLineItems", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.MasterInvoiceId });
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TransferredIvaRate).HasPrecision(6, 4);
        entity.Property(e => e.TransferredIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetainedIvaRate).HasPrecision(6, 4);
        entity.Property(e => e.RetainedIvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
    }
}

internal sealed class XmlIngestionBatchPackageConfiguration : IEntityTypeConfiguration<XmlIngestionBatchPackage>
{
    public void Configure(EntityTypeBuilder<XmlIngestionBatchPackage> entity)
    {
        entity.ToTable("XmlIngestionBatchPackages", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio });
        entity.Property(e => e.TotalBatchAmount).HasPrecision(18, 2);
    }
}

internal sealed class XmlIngestionParsedRecordConfiguration : IEntityTypeConfiguration<XmlIngestionParsedRecord>
{
    public void Configure(EntityTypeBuilder<XmlIngestionParsedRecord> entity)
    {
        entity.ToTable("XmlIngestionParsedRecords", "Billing");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.BatchPackageId });
        entity.HasIndex(e => new { e.CompanyId, e.SatUuid });
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
    }
}

internal sealed class TrainingCourseModuleRelationConfiguration : IEntityTypeConfiguration<TrainingCourseModuleRelation>
{
    public void Configure(EntityTypeBuilder<TrainingCourseModuleRelation> entity)
    {
        entity.ToTable("TrainingCourseModuleRelations", "Administration");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CorrelationToken).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.TrainingCourseId, e.SystemModuleId });
        entity.HasOne<TrainingCourse>().WithMany().HasForeignKey(e => e.TrainingCourseId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<SystemModuleHierarchyItem>().WithMany().HasForeignKey(e => e.SystemModuleId).OnDelete(DeleteBehavior.Restrict);
    }
}
