using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class OwnerPayTripDispatchOrderRecordConfiguration : IEntityTypeConfiguration<OwnerPayTripDispatchOrderRecord>
{
    public void Configure(EntityTypeBuilder<OwnerPayTripDispatchOrderRecord> entity)
    {
        entity.ToTable("OwnerPayTripDispatchOrderRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_OwnerPayTripDispatchOrderRecords");
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OrderStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(60);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(60);
        entity.Property(e => e.LinkedBaseError).HasMaxLength(200);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId }).HasDatabaseName("IX_OwnerPayTripDispatchOrderRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripAttachmentDossierLegacyRecordConfiguration : IEntityTypeConfiguration<TripAttachmentDossierLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TripAttachmentDossierLegacyRecord> entity)
    {
        entity.ToTable("TripAttachmentDossierLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripAttachmentDossierLegacyRecords");
        entity.Property(e => e.DossierFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TractorNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AttachmentTypeCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AttachmentTypeName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.EmployeeSubType).HasMaxLength(60);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DocumentNotes).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio, e.DossierFolio }).HasDatabaseName("IX_TripAttachmentDossierLegacyRecords_CompanyTrip");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripDispatchDocumentPacketRecordConfiguration : IEntityTypeConfiguration<TripDispatchDocumentPacketRecord>
{
    public void Configure(EntityTypeBuilder<TripDispatchDocumentPacketRecord> entity)
    {
        entity.ToTable("TripDispatchDocumentPacketRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripDispatchDocumentPacketRecords");
        entity.Property(e => e.DispatchFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DocumentCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DocumentName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ClientGroupName).HasMaxLength(120);
        entity.Property(e => e.VehicleVin).HasMaxLength(40);
        entity.Property(e => e.VerifiedByUser).HasMaxLength(100);
        entity.Property(e => e.ApiFilesToken).HasMaxLength(180);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DispatchFolio, e.DocumentCode }).HasDatabaseName("IX_TripDispatchDocumentPacketRecords_CompanyFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class OperatorUniformEndowmentRecordConfiguration : IEntityTypeConfiguration<OperatorUniformEndowmentRecord>
{
    public void Configure(EntityTypeBuilder<OperatorUniformEndowmentRecord> entity)
    {
        entity.ToTable("OperatorUniformEndowmentRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_OperatorUniformEndowmentRecords");
        entity.Property(e => e.EndowmentFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorEmployeeNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ItemCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ItemDescription).HasMaxLength(160).IsRequired();
        entity.Property(e => e.SizeCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitCostAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalCostAmount).HasPrecision(18, 4);
        entity.Property(e => e.EndowmentStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeNumber, e.EndowmentFolio }).HasDatabaseName("IX_OperatorUniformEndowmentRecords_CompanyOperator");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class EcmPositionHistoryLegacyRecordConfiguration : IEntityTypeConfiguration<EcmPositionHistoryLegacyRecord>
{
    public void Configure(EntityTypeBuilder<EcmPositionHistoryLegacyRecord> entity)
    {
        entity.ToTable("EcmPositionHistoryLegacyRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_EcmPositionHistoryLegacyRecords");
        entity.Property(e => e.HistoryVersion).HasMaxLength(10).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SpeedKmh).HasPrecision(18, 4);
        entity.Property(e => e.OdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.CumulativeDieselLiters).HasPrecision(18, 4);
        entity.Property(e => e.LoadedEfficiencyKmpl).HasPrecision(18, 4);
        entity.Property(e => e.EmptyEfficiencyKmpl).HasPrecision(18, 4);
        entity.Property(e => e.Latitude).HasPrecision(18, 4);
        entity.Property(e => e.Longitude).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitCode, e.RecordedAtUtc }).HasDatabaseName("IX_EcmPositionHistoryLegacyRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
