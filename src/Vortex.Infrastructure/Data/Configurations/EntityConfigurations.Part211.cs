using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CrmCompanyDirectoryRecordConfiguration : IEntityTypeConfiguration<CrmCompanyDirectoryRecord>
{
    public void Configure(EntityTypeBuilder<CrmCompanyDirectoryRecord> entity)
    {
        entity.ToTable("CrmCompanyDirectoryRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CrmCompanyDirectoryRecords");
        entity.Property(e => e.CommercialName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.LegalName).HasMaxLength(200);
        entity.Property(e => e.TaxRfc).HasMaxLength(20);
        entity.Property(e => e.CompanyTypeName).HasMaxLength(80).IsRequired();
        entity.Property(e => e.IndustryName).HasMaxLength(100);
        entity.Property(e => e.Phone).HasMaxLength(40);
        entity.Property(e => e.Email).HasMaxLength(140);
        entity.Property(e => e.Website).HasMaxLength(180);
        entity.Property(e => e.ReferralChannelName).HasMaxLength(100);
        entity.Property(e => e.ReferralDetails).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AssignedExecutiveNames).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CommercialName }).HasDatabaseName("IX_CrmCompanyDirectoryRecords_CompanyCommercial");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehousePurchaseEntryMonitorRecordConfiguration : IEntityTypeConfiguration<WarehousePurchaseEntryMonitorRecord>
{
    public void Configure(EntityTypeBuilder<WarehousePurchaseEntryMonitorRecord> entity)
    {
        entity.ToTable("WarehousePurchaseEntryMonitorRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehousePurchaseEntryMonitorRecords");
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PartDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DestinationUnit).HasMaxLength(80);
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60);
        entity.Property(e => e.OrderedQty).HasPrecision(18, 4);
        entity.Property(e => e.ReceivedQty).HasPrecision(18, 4);
        entity.Property(e => e.PendingDiffQty).HasPrecision(18, 4);
        entity.Property(e => e.EntryStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.PurchaseOrderFolio, e.ProductCode }).HasDatabaseName("IX_WarehousePurchaseEntryMonitorRecords_CompanyOrderProduct");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SettlementReceiptEmailDispatchRecordConfiguration : IEntityTypeConfiguration<SettlementReceiptEmailDispatchRecord>
{
    public void Configure(EntityTypeBuilder<SettlementReceiptEmailDispatchRecord> entity)
    {
        entity.ToTable("SettlementReceiptEmailDispatchRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SettlementReceiptEmailDispatchRecords");
        entity.Property(e => e.SettlementFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.WorkerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.WorkerEmail).HasMaxLength(150);
        entity.Property(e => e.PdfAttachmentName).HasMaxLength(160);
        entity.Property(e => e.SentBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementId }).HasDatabaseName("IX_SettlementReceiptEmailDispatchRecords_CompanySettlement");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PermitCarrierEquipmentRosterRecordConfiguration : IEntityTypeConfiguration<PermitCarrierEquipmentRosterRecord>
{
    public void Configure(EntityTypeBuilder<PermitCarrierEquipmentRosterRecord> entity)
    {
        entity.ToTable("PermitCarrierEquipmentRosterRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PermitCarrierEquipmentRosterRecords");
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.LicensePlate).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VehicleYear).HasMaxLength(10).IsRequired();
        entity.Property(e => e.VehicleConfiguration).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DriverLicenseNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Trailer1Plate).HasMaxLength(30);
        entity.Property(e => e.InsuranceCarrier).HasMaxLength(120).IsRequired();
        entity.Property(e => e.InsurancePolicyNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber }).HasDatabaseName("IX_PermitCarrierEquipmentRosterRecords_CompanyUnit");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CostCenterSpecificationDetailRecordConfiguration : IEntityTypeConfiguration<CostCenterSpecificationDetailRecord>
{
    public void Configure(EntityTypeBuilder<CostCenterSpecificationDetailRecord> entity)
    {
        entity.ToTable("CostCenterSpecificationDetailRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_CostCenterSpecificationDetailRecords");
        entity.Property(e => e.SpecCategory).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EntityName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CostCenterCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SpecCategory, e.CostCenterCode }).HasDatabaseName("IX_CostCenterSpecificationDetailRecords_CompanyCatCenter");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class IncomeStatementReportLineRecordConfiguration : IEntityTypeConfiguration<IncomeStatementReportLineRecord>
{
    public void Configure(EntityTypeBuilder<IncomeStatementReportLineRecord> entity)
    {
        entity.ToTable("IncomeStatementReportLineRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_IncomeStatementReportLineRecords");
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.SubtitleGroup).HasMaxLength(120).IsRequired();
        entity.Property(e => e.StatementType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ActualAmount).HasPrecision(18, 4);
        entity.Property(e => e.BudgetAmount).HasPrecision(18, 4);
        entity.Property(e => e.KilometersTotal).HasPrecision(18, 4);
        entity.Property(e => e.DrilldownToken).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ReportConfigId, e.PeriodYear, e.PeriodMonth }).HasDatabaseName("IX_IncomeStatementReportLineRecords_CompanyConfigPeriod");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
