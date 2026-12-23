using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PendingDeliverySupportDocMonitorRecordConfiguration : IEntityTypeConfiguration<PendingDeliverySupportDocMonitorRecord>
{
    public void Configure(EntityTypeBuilder<PendingDeliverySupportDocMonitorRecord> entity)
    {
        entity.ToTable("PendingDeliverySupportDocMonitorRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PendingDeliverySupportDocMonitorRecords");
        entity.Property(e => e.BaseName).HasMaxLength(60);
        entity.Property(e => e.BitacoraFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(140);
        entity.Property(e => e.DocumentTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(80);
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.SupportDocumentId, e.BitacoraFolio })
            .HasDatabaseName("IX_PendingDeliverySupportDocMonitorRecords_CompanyBitacora");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FleetWarrantyClaimMonitorRecordConfiguration : IEntityTypeConfiguration<FleetWarrantyClaimMonitorRecord>
{
    public void Configure(EntityTypeBuilder<FleetWarrantyClaimMonitorRecord> entity)
    {
        entity.ToTable("FleetWarrantyClaimMonitorRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_FleetWarrantyClaimMonitorRecords");
        entity.Property(e => e.ClaimFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CarrierRigCode).HasMaxLength(40);
        entity.Property(e => e.ModelCode).HasMaxLength(60);
        entity.Property(e => e.EngineSerial).HasMaxLength(60);
        entity.Property(e => e.VehicleVin).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OemManufacturer).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CurrentKm).HasPrecision(18, 4);
        entity.Property(e => e.MileageLimitKm).HasPrecision(18, 4);
        entity.Property(e => e.ClaimedAmount).HasPrecision(18, 4);
        entity.Property(e => e.ApprovedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CreditNoteFolio).HasMaxLength(50);
        entity.Property(e => e.AlertReason).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.ClaimFolio })
            .HasDatabaseName("IX_FleetWarrantyClaimMonitorRecords_CompanyClaim");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PurchaseOrderProductMonitorRecordConfiguration : IEntityTypeConfiguration<PurchaseOrderProductMonitorRecord>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderProductMonitorRecord> entity)
    {
        entity.ToTable("PurchaseOrderProductMonitorRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_PurchaseOrderProductMonitorRecords");
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.SupplierName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.RequesterName).HasMaxLength(120);
        entity.Property(e => e.OrderedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ReceivedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitCostAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalCostAmount).HasPrecision(18, 4);
        entity.Property(e => e.OrderItemStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.PurchaseOrderFolio, e.ProductCode })
            .HasDatabaseName("IX_PurchaseOrderProductMonitorRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class YardServiceMonitorLegacyRecordConfiguration : IEntityTypeConfiguration<YardServiceMonitorLegacyRecord>
{
    public void Configure(EntityTypeBuilder<YardServiceMonitorLegacyRecord> entity)
    {
        entity.ToTable("YardServiceMonitorLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_YardServiceMonitorLegacyRecords");
        entity.Property(e => e.YardName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VehicleVin).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.ServiceCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ServiceTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(140);
        entity.Property(e => e.FrequencyKm).HasPrecision(18, 4);
        entity.Property(e => e.CurrentKm).HasPrecision(18, 4);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TotalCost).HasPrecision(18, 4);
        entity.Property(e => e.AlertLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.RowColorHex).HasMaxLength(15).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.YardName, e.VehicleVin, e.ServiceCode })
            .HasDatabaseName("IX_YardServiceMonitorLegacyRecords_CompanyYardVin");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class VendorInvoiceStatusMonitorRecordConfiguration : IEntityTypeConfiguration<VendorInvoiceStatusMonitorRecord>
{
    public void Configure(EntityTypeBuilder<VendorInvoiceStatusMonitorRecord> entity)
    {
        entity.ToTable("VendorInvoiceStatusMonitorRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_VendorInvoiceStatusMonitorRecords");
        entity.Property(e => e.InternalFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(64);
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.VendorLegalName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.ExpenseCategory).HasMaxLength(60);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.OutstandingBalance).HasPrecision(18, 4);
        entity.Property(e => e.ApprovalStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SatStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Blacklist69BStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.RawOrdersCsv).HasMaxLength(500);
        entity.Property(e => e.RawCartasMatrix).HasMaxLength(1000);
        entity.Property(e => e.RawFacturasMatrix).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.InvoiceDateUtc, e.InternalFolio })
            .HasDatabaseName("IX_VendorInvoiceStatusMonitorRecords_CompanyVendorWindow");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
