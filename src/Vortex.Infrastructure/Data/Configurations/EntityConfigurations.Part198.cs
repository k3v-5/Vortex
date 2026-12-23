using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ModuleDynamicGridColumnConfigRecordConfiguration : IEntityTypeConfiguration<ModuleDynamicGridColumnConfigRecord>
{
    public void Configure(EntityTypeBuilder<ModuleDynamicGridColumnConfigRecord> entity)
    {
        entity.ToTable("ModuleDynamicGridColumnConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_ModuleDynamicGridColumnConfigRecords");
        entity.Property(e => e.ModuleName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ColumnKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ComponentNameText).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.ModuleName, e.ColumnKey })
            .HasDatabaseName("IX_ModuleDynamicGridColumnConfigRecords_Company_Module_Col");
    }
}

internal sealed class DispatchDocumentVisibilityConfigRecordConfiguration : IEntityTypeConfiguration<DispatchDocumentVisibilityConfigRecord>
{
    public void Configure(EntityTypeBuilder<DispatchDocumentVisibilityConfigRecord> entity)
    {
        entity.ToTable("DispatchDocumentVisibilityConfigRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_DispatchDocumentVisibilityConfigRecords");
        entity.Property(e => e.DocumentCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DocumentName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.DocumentCode })
            .HasDatabaseName("IX_DispatchDocumentVisibilityConfigRecords_Company_DocCode");
    }
}

internal sealed class CompanyPaymentCutoffDayRecordConfiguration : IEntityTypeConfiguration<CompanyPaymentCutoffDayRecord>
{
    public void Configure(EntityTypeBuilder<CompanyPaymentCutoffDayRecord> entity)
    {
        entity.ToTable("CompanyPaymentCutoffDayRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyPaymentCutoffDayRecords");
        entity.Property(e => e.CutoffDayName).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RuleName).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.CutoffDayName })
            .HasDatabaseName("IX_CompanyPaymentCutoffDayRecords_Company_Day");
    }
}

internal sealed class CompanyUnitMileageTypeConfigRecordConfiguration : IEntityTypeConfiguration<CompanyUnitMileageTypeConfigRecord>
{
    public void Configure(EntityTypeBuilder<CompanyUnitMileageTypeConfigRecord> entity)
    {
        entity.ToTable("CompanyUnitMileageTypeConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyUnitMileageTypeConfigRecords");
        entity.Property(e => e.MileageType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.UnitSubtype).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.UnitType, e.MileageType })
            .HasDatabaseName("IX_CompanyUnitMileageTypeConfigRecords_Company_Unit_Km");
    }
}

internal sealed class CompanySettlementRuleActivationRecordConfiguration : IEntityTypeConfiguration<CompanySettlementRuleActivationRecord>
{
    public void Configure(EntityTypeBuilder<CompanySettlementRuleActivationRecord> entity)
    {
        entity.ToTable("CompanySettlementRuleActivationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_CompanySettlementRuleActivationRecords");
        entity.Property(e => e.RuleCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RuleName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RuleCategory).HasMaxLength(60).IsRequired();
        entity.Property(e => e.LastModifiedReason).HasMaxLength(250);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.RuleCode })
            .HasDatabaseName("IX_CompanySettlementRuleActivationRecords_Company_Rule");
    }
}

internal sealed class CompanyPayrollConfigSettingRecordConfiguration : IEntityTypeConfiguration<CompanyPayrollConfigSettingRecord>
{
    public void Configure(EntityTypeBuilder<CompanyPayrollConfigSettingRecord> entity)
    {
        entity.ToTable("CompanyPayrollConfigSettingRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_CompanyPayrollConfigSettingRecords");
        entity.Property(e => e.ConfigType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ItemCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ItemName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.ConfigType, e.ItemCode })
            .HasDatabaseName("IX_CompanyPayrollConfigSettingRecords_Company_Type_Code");
    }
}

internal sealed class MaintenanceOrderPdfTemplateLinkRecordConfiguration : IEntityTypeConfiguration<MaintenanceOrderPdfTemplateLinkRecord>
{
    public void Configure(EntityTypeBuilder<MaintenanceOrderPdfTemplateLinkRecord> entity)
    {
        entity.ToTable("MaintenanceOrderPdfTemplateLinkRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_MaintenanceOrderPdfTemplateLinkRecords");
        entity.Property(e => e.OrderTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.TemplateType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.TemplateCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OriginModule).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.OrderTypeId, e.TemplateId })
            .HasDatabaseName("IX_MaintenanceOrderPdfTemplateLinkRecords_Company_Order_Tpl");
    }
}
