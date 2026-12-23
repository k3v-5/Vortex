using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class MonitoringPanelV3IndicatorRecordConfiguration : IEntityTypeConfiguration<MonitoringPanelV3IndicatorRecord>
{
    public void Configure(EntityTypeBuilder<MonitoringPanelV3IndicatorRecord> entity)
    {
        entity.ToTable("MonitoringPanelV3IndicatorRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_MonitoringPanelV3IndicatorRecords");
        entity.Property(e => e.SectionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SlotTitle1).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotValue1).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotTitle2).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotValue2).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotTitle3).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotValue3).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotTitle4).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SlotValue4).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SummaryCategory).HasMaxLength(120).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SectionType, e.SortOrder }).HasDatabaseName("IX_MonitoringPanelV3Indicator_Company_Section_Sort");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AccountingParameterConfigLegacyRecordConfiguration : IEntityTypeConfiguration<AccountingParameterConfigLegacyRecord>
{
    public void Configure(EntityTypeBuilder<AccountingParameterConfigLegacyRecord> entity)
    {
        entity.ToTable("AccountingParameterConfigLegacyRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_AccountingParameterConfigLegacyRecords");
        entity.Property(e => e.GroupName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ParameterKey).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(240).IsRequired();
        entity.Property(e => e.PossibleValuesCsv).HasMaxLength(400).IsRequired();
        entity.Property(e => e.SelectedValue).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AccountCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AccountName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.AccountStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.GroupName, e.ParameterKey }).HasDatabaseName("IX_AccountingParamConfigLegacy_Company_Group_Key");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VolumetricControlParameterRecordConfiguration : IEntityTypeConfiguration<VolumetricControlParameterRecord>
{
    public void Configure(EntityTypeBuilder<VolumetricControlParameterRecord> entity)
    {
        entity.ToTable("VolumetricControlParameterRecords", "ExecutiveBi");
        entity.HasKey(e => e.Id).HasName("PK_VolumetricControlParameterRecords");
        entity.Property(e => e.AverageUnitFreightCostPerKm).HasPrecision(18, 4);
        entity.Property(e => e.ContemplatedDestinationValue).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UpdatedByUser).HasMaxLength(80).IsRequired();
        entity.HasIndex(e => e.CompanyId).HasDatabaseName("IX_VolumetricControlParam_Company");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VolumetricControlSatProductRecordConfiguration : IEntityTypeConfiguration<VolumetricControlSatProductRecord>
{
    public void Configure(EntityTypeBuilder<VolumetricControlSatProductRecord> entity)
    {
        entity.ToTable("VolumetricControlSatProductRecords", "ExecutiveBi");
        entity.HasKey(e => e.Id).HasName("PK_VolumetricControlSatProductRecords");
        entity.Property(e => e.SatProductCode).HasMaxLength(15).IsRequired();
        entity.Property(e => e.ProductDescription).HasMaxLength(160).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ParameterId, e.SatProductCode }).HasDatabaseName("IX_VolumetricControlSatProd_Company_Param_Code");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CxpInvoiceInstallmentLegacyRecordConfiguration : IEntityTypeConfiguration<CxpInvoiceInstallmentLegacyRecord>
{
    public void Configure(EntityTypeBuilder<CxpInvoiceInstallmentLegacyRecord> entity)
    {
        entity.ToTable("CxpInvoiceInstallmentLegacyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_CxpInvoiceInstallmentLegacyRecords");
        entity.Property(e => e.DeferredAmount).HasPrecision(18, 4);
        entity.Property(e => e.DebitAccountCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CreditAccountCode).HasMaxLength(60).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CxpInvoiceId, e.InstallmentNumber }).HasDatabaseName("IX_CxpInstallmentLegacy_Company_CxpId_Num");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PurchaseOrderLineReportLegacyRecordConfiguration : IEntityTypeConfiguration<PurchaseOrderLineReportLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderLineReportLegacyRecord> entity)
    {
        entity.ToTable("PurchaseOrderLineReportLegacyRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_PurchaseOrderLineReportLegacyRecords");
        entity.Property(e => e.SupplierName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OrderInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EntryInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.LineAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OrderNumber, e.OrderDateUtc }).HasDatabaseName("IX_PurchaseOrderLineReport_Company_Order_Date");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
