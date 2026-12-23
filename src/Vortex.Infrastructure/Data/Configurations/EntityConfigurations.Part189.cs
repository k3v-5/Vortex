using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class InvoiceCancellationWorkflowV2RecordConfiguration : IEntityTypeConfiguration<InvoiceCancellationWorkflowV2Record>
{
    public void Configure(EntityTypeBuilder<InvoiceCancellationWorkflowV2Record> entity)
    {
        entity.ToTable("InvoiceCancellationWorkflowV2Records", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_InvoiceCancellationWorkflowV2Records");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Series).HasMaxLength(20).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SubstituteFolio).HasMaxLength(50);
        entity.Property(e => e.SubstituteUuid).HasMaxLength(100);
        entity.Property(e => e.CancellationReasonCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatResponseCode).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid }).HasDatabaseName("IX_InvoiceCancellationWorkflowV2_Company_Uuid");
        entity.HasIndex(e => new { e.CompanyId, e.Status }).HasDatabaseName("IX_InvoiceCancellationWorkflowV2_Company_Status");
    }
}

internal sealed class FileMetadataVaultUploadRecordConfiguration : IEntityTypeConfiguration<FileMetadataVaultUploadRecord>
{
    public void Configure(EntityTypeBuilder<FileMetadataVaultUploadRecord> entity)
    {
        entity.ToTable("FileMetadataVaultUploadRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_FileMetadataVaultUploadRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.OriginalFileName).HasMaxLength(255).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ChecksumSha256).HasMaxLength(128).IsRequired();
        entity.Property(e => e.VaultStoragePath).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Category }).HasDatabaseName("IX_FileMetadataVaultUpload_Company_Category");
        entity.HasIndex(e => new { e.CompanyId, e.ChecksumSha256 }).HasDatabaseName("IX_FileMetadataVaultUpload_Company_Checksum");
    }
}

internal sealed class FuelDieselDispatchTrackingRecordConfiguration : IEntityTypeConfiguration<FuelDieselDispatchTrackingRecord>
{
    public void Configure(EntityTypeBuilder<FuelDieselDispatchTrackingRecord> entity)
    {
        entity.ToTable("FuelDieselDispatchTrackingRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_FuelDieselDispatchTrackingRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.StationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VolumeLiters).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TotalCost).HasPrecision(18, 4);
        entity.Property(e => e.OdometerReading).HasPrecision(18, 4);
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitCode, e.DispatchDate }).HasDatabaseName("IX_FuelDieselDispatchTracking_Company_Unit_Date");
        entity.HasIndex(e => new { e.CompanyId, e.Status }).HasDatabaseName("IX_FuelDieselDispatchTracking_Company_Status");
    }
}

internal sealed class FuelDieselSettlementPendingRecordConfiguration : IEntityTypeConfiguration<FuelDieselSettlementPendingRecord>
{
    public void Configure(EntityTypeBuilder<FuelDieselSettlementPendingRecord> entity)
    {
        entity.ToTable("FuelDieselSettlementPendingRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_FuelDieselSettlementPendingRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50);
        entity.Property(e => e.VolumeLiters).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.SettlementStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettleUser).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.SettlementStatus }).HasDatabaseName("IX_FuelDieselSettlementPending_Company_Status");
        entity.HasIndex(e => new { e.CompanyId, e.FuelChargeId }).HasDatabaseName("IX_FuelDieselSettlementPending_Company_Charge");
    }
}

internal sealed class FuelDieselMasterControlRecordConfiguration : IEntityTypeConfiguration<FuelDieselMasterControlRecord>
{
    public void Configure(EntityTypeBuilder<FuelDieselMasterControlRecord> entity)
    {
        entity.ToTable("FuelDieselMasterControlRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_FuelDieselMasterControlRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripLogFolio).HasMaxLength(50);
        entity.Property(e => e.ExternalTicketFolio).HasMaxLength(50);
        entity.Property(e => e.LitersPump).HasPrecision(18, 4);
        entity.Property(e => e.LitersEcm).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.OdometerStart).HasPrecision(18, 4);
        entity.Property(e => e.OdometerEnd).HasPrecision(18, 4);
        entity.Property(e => e.EfficiencyKmPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.EcmDownloadSyncStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ChargeDate }).HasDatabaseName("IX_FuelDieselMasterControl_Company_Date");
        entity.HasIndex(e => new { e.CompanyId, e.UnitCode }).HasDatabaseName("IX_FuelDieselMasterControl_Company_Unit");
    }
}

internal sealed class CartaPorteCancellationAuditRecordConfiguration : IEntityTypeConfiguration<CartaPorteCancellationAuditRecord>
{
    public void Configure(EntityTypeBuilder<CartaPorteCancellationAuditRecord> entity)
    {
        entity.ToTable("CartaPorteCancellationAuditRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_CartaPorteCancellationAuditRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CancellationReasonSat).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SubstituteUuid).HasMaxLength(100);
        entity.Property(e => e.SatStatusCode).HasMaxLength(50);
        entity.Property(e => e.SatStatusMessage).HasMaxLength(500);
        entity.Property(e => e.CancellationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid }).HasDatabaseName("IX_CartaPorteCancellationAudit_Company_Uuid");
        entity.HasIndex(e => new { e.CompanyId, e.CancellationStatus }).HasDatabaseName("IX_CartaPorteCancellationAudit_Company_Status");
    }
}
