using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class FleetOwnerAdditionalSettlementConceptConfiguration : IEntityTypeConfiguration<FleetOwnerAdditionalSettlementConcept>
{
    public void Configure(EntityTypeBuilder<FleetOwnerAdditionalSettlementConcept> entity)
    {
        entity.ToTable("FleetOwnerAdditionalSettlementConcepts", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperatorType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.AmountMxn).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId }).HasDatabaseName("IX_FleetOwnerAddConcepts_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithMany(p => p.AdditionalConcepts).HasForeignKey(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerLocalTripRateConfiguration : IEntityTypeConfiguration<FleetOwnerLocalTripRate>
{
    public void Configure(EntityTypeBuilder<FleetOwnerLocalTripRate> entity)
    {
        entity.ToTable("FleetOwnerLocalTripRates", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AmountMxn).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId }).HasDatabaseName("IX_FleetOwnerLocalTrips_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithMany(p => p.LocalTripRates).HasForeignKey(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerBankAccountConfiguration : IEntityTypeConfiguration<FleetOwnerBankAccount>
{
    public void Configure(EntityTypeBuilder<FleetOwnerBankAccount> entity)
    {
        entity.ToTable("FleetOwnerBankAccounts", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BankName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AccountNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Clabe).HasMaxLength(30);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId }).HasDatabaseName("IX_FleetOwnerBankAccounts_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithMany(p => p.BankAccounts).HasForeignKey(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerTemplateLinkConfiguration : IEntityTypeConfiguration<FleetOwnerTemplateLink>
{
    public void Configure(EntityTypeBuilder<FleetOwnerTemplateLink> entity)
    {
        entity.ToTable("FleetOwnerTemplateLinks", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TemplateType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TemplateCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId }).HasDatabaseName("IX_FleetOwnerTemplateLinks_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithMany(p => p.TemplateLinks).HasForeignKey(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerBusinessRuleSettingConfiguration : IEntityTypeConfiguration<FleetOwnerBusinessRuleSetting>
{
    public void Configure(EntityTypeBuilder<FleetOwnerBusinessRuleSetting> entity)
    {
        entity.ToTable("FleetOwnerBusinessRuleSettings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RuleCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.RuleDescription).HasMaxLength(200);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId, e.RuleCode }).HasDatabaseName("IX_FleetOwnerRuleSettings_Company_Owner_Code");
        entity.HasOne(e => e.FleetOwner).WithMany(p => p.RuleSettings).HasForeignKey(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class FleetOwnerDocumentAttachmentConfiguration : IEntityTypeConfiguration<FleetOwnerDocumentAttachment>
{
    public void Configure(EntityTypeBuilder<FleetOwnerDocumentAttachment> entity)
    {
        entity.ToTable("FleetOwnerDocumentAttachments", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FilePath).HasMaxLength(300).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FleetOwnerProfileId }).HasDatabaseName("IX_FleetOwnerAttachments_Company_Owner");
        entity.HasOne(e => e.FleetOwner).WithMany(p => p.Attachments).HasForeignKey(e => e.FleetOwnerProfileId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class WarrantyProviderLegacyExtensionConfiguration : IEntityTypeConfiguration<WarrantyProviderLegacyExtension>
{
    public void Configure(EntityTypeBuilder<WarrantyProviderLegacyExtension> entity)
    {
        entity.ToTable("WarrantyProviderLegacyExtensions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContactName).HasMaxLength(150);
        entity.Property(e => e.Address).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ProcurementWarrantyProviderId }).HasDatabaseName("IX_WarrantyProviderExt_Company_Provider");
        entity.HasOne(e => e.ProcurementWarrantyProvider).WithMany().HasForeignKey(e => e.ProcurementWarrantyProviderId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CorporateJobPositionLegacyExtensionConfiguration : IEntityTypeConfiguration<CorporateJobPositionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<CorporateJobPositionLegacyExtension> entity)
    {
        entity.ToTable("CorporateJobPositionLegacyExtensions", "Governance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LegacyRiskLevelCode).HasMaxLength(60);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CorporateJobPositionId }).HasDatabaseName("IX_JobPositionExt_Company_Pos");
        entity.HasOne(e => e.CorporateJobPosition).WithMany().HasForeignKey(e => e.CorporateJobPositionId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ExpenseSettlementReceiptLegacyExtensionConfiguration : IEntityTypeConfiguration<ExpenseSettlementReceiptLegacyExtension>
{
    public void Configure(EntityTypeBuilder<ExpenseSettlementReceiptLegacyExtension> entity)
    {
        entity.ToTable("ExpenseSettlementReceiptLegacyExtensions", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MarkedForPaymentBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ExpenseSettlementReceiptId }).HasDatabaseName("IX_ExpenseReceiptExt_Company_Receipt");
        entity.HasOne(e => e.ExpenseSettlementReceipt).WithMany().HasForeignKey(e => e.ExpenseSettlementReceiptId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class WorkshopPartRecoveryRequisitionConfiguration : IEntityTypeConfiguration<WorkshopPartRecoveryRequisition>
{
    public void Configure(EntityTypeBuilder<WorkshopPartRecoveryRequisition> entity)
    {
        entity.ToTable("WorkshopPartRecoveryRequisitions", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ArticleName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationArea).HasMaxLength(120);
        entity.Property(e => e.RequestedBy).HasMaxLength(120);
        entity.Property(e => e.Comments).HasMaxLength(400);
        entity.Property(e => e.SuppliedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizationUser).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.ArticleId }).HasDatabaseName("IX_PartRecoveryReq_Company_Wh_Art");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class WorkshopPartRecoveryEntryConfiguration : IEntityTypeConfiguration<WorkshopPartRecoveryEntry>
{
    public void Configure(EntityTypeBuilder<WorkshopPartRecoveryEntry> entity)
    {
        entity.ToTable("WorkshopPartRecoveryEntries", "Warehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DeliveredBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ReceivedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.RecoveredQuantity).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.RecoveryRequisitionId }).HasDatabaseName("IX_PartRecoveryEntries_Company_Req");
        entity.HasOne(e => e.RecoveryRequisition).WithMany(r => r.RecoveryEntries).HasForeignKey(e => e.RecoveryRequisitionId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
    }
}
