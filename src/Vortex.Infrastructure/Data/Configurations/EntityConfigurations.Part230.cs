using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VendorPurchaseOrderBrowseRecordConfiguration : IEntityTypeConfiguration<VendorPurchaseOrderBrowseRecord>
{
    public void Configure(EntityTypeBuilder<VendorPurchaseOrderBrowseRecord> entity)
    {
        entity.ToTable("VendorPurchaseOrderBrowseRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_VendorPurchaseOrderBrowseRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AssignedUser).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio }).HasDatabaseName("IX_VendorPurchaseOrderBrowseRecords_Company_Folio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class BillableMaintenanceOrderLegacyRecordConfiguration : IEntityTypeConfiguration<BillableMaintenanceOrderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<BillableMaintenanceOrderLegacyRecord> entity)
    {
        entity.ToTable("BillableMaintenanceOrderLegacyRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_BillableMaintenanceOrderLegacyRecords");
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.BillingStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GeneratedInvoiceFolio).HasMaxLength(40);
        entity.Property(e => e.BillingMode).HasMaxLength(30);
        entity.Property(e => e.LastHoursUpdatedBy).HasMaxLength(80);
        entity.Property(e => e.QuotedHours).HasPrecision(18, 4);
        entity.Property(e => e.LaborAndPartsTotal).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.MaintenanceOrderId }).HasDatabaseName("IX_BillableMaintOrderLegacy_Company_OrderId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MassPaymentCandidateInvoiceRecordConfiguration : IEntityTypeConfiguration<MassPaymentCandidateInvoiceRecord>
{
    public void Configure(EntityTypeBuilder<MassPaymentCandidateInvoiceRecord> entity)
    {
        entity.ToTable("MassPaymentCandidateInvoiceRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_MassPaymentCandidateInvoiceRecords");
        entity.Property(e => e.InvoiceFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SatPaymentForm).HasMaxLength(20);
        entity.Property(e => e.PaymentBatchFolio).HasMaxLength(50);
        entity.Property(e => e.PaymentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.GeneratedByUser).HasMaxLength(80);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.PendingBalance).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.ClientId, e.PaymentStatus }).HasDatabaseName("IX_MassPaymentCandidateInvoices_Company_Client_Status");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class DirectDepositPendingPolicyRecordConfiguration : IEntityTypeConfiguration<DirectDepositPendingPolicyRecord>
{
    public void Configure(EntityTypeBuilder<DirectDepositPendingPolicyRecord> entity)
    {
        entity.ToTable("DirectDepositPendingPolicyRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_DirectDepositPendingPolicyRecords");
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.BeneficiaryName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.BeneficiaryAccount).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OwnAccount).HasMaxLength(60).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PolicyGeneratedBy).HasMaxLength(80);
        entity.Property(e => e.Notes).HasMaxLength(240);
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.DepositId }).HasDatabaseName("IX_DirectDepositPendingPolicy_Company_DepositId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MonitoringPanelIndicatorRecordConfiguration : IEntityTypeConfiguration<MonitoringPanelIndicatorRecord>
{
    public void Configure(EntityTypeBuilder<MonitoringPanelIndicatorRecord> entity)
    {
        entity.ToTable("MonitoringPanelIndicatorRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_MonitoringPanelIndicatorRecords");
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
        entity.HasIndex(e => new { e.CompanyId, e.SectionType, e.SortOrder }).HasDatabaseName("IX_MonitoringPanelIndicator_Company_Section_Sort");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
