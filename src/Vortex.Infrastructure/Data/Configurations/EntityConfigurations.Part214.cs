using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class KpiChartGroupPermissionRecordConfiguration : IEntityTypeConfiguration<KpiChartGroupPermissionRecord>
{
    public void Configure(EntityTypeBuilder<KpiChartGroupPermissionRecord> entity)
    {
        entity.ToTable("KpiChartGroupPermissionRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_KpiChartGroupPermissionRecords");
        entity.Property(e => e.GroupName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.KpiChartCode).HasMaxLength(100).IsRequired();
        entity.Property(e => e.KpiChartTitle).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.GroupId }).HasDatabaseName("IX_KpiChartGroupPermissionRecords_CompanyUserGroup");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AssignedToolLoanRecordConfiguration : IEntityTypeConfiguration<AssignedToolLoanRecord>
{
    public void Configure(EntityTypeBuilder<AssignedToolLoanRecord> entity)
    {
        entity.ToTable("AssignedToolLoanRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_AssignedToolLoanRecords");
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ToolName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60);
        entity.Property(e => e.TrailerNumber).HasMaxLength(40);
        entity.Property(e => e.AssignedQty).HasPrecision(18, 4);
        entity.Property(e => e.PendingReturnQty).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.ToolId }).HasDatabaseName("IX_AssignedToolLoanRecords_CompanyWorkerTool");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripLogTrackingHistoryRecordConfiguration : IEntityTypeConfiguration<TripLogTrackingHistoryRecord>
{
    public void Configure(EntityTypeBuilder<TripLogTrackingHistoryRecord> entity)
    {
        entity.ToTable("TripLogTrackingHistoryRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_TripLogTrackingHistoryRecords");
        entity.Property(e => e.ChannelMode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(40);
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CorridorName).HasMaxLength(80);
        entity.Property(e => e.ContainerNumber).HasMaxLength(60);
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(60);
        entity.Property(e => e.MovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ChannelMode, e.BitacoraFolio }).HasDatabaseName("IX_TripLogTrackingHistoryRecords_CompanyChannelFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class YardMovementHistoryRecordConfiguration : IEntityTypeConfiguration<YardMovementHistoryRecord>
{
    public void Configure(EntityTypeBuilder<YardMovementHistoryRecord> entity)
    {
        entity.ToTable("YardMovementHistoryRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_YardMovementHistoryRecords");
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DestinationLocation).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ContainerNumber).HasMaxLength(60);
        entity.Property(e => e.MovementType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.BusinessUnit).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc, e.BusinessUnit }).HasDatabaseName("IX_YardMovementHistoryRecords_CompanyDateBu");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class GpsUnitPositionHistoryRecordConfiguration : IEntityTypeConfiguration<GpsUnitPositionHistoryRecord>
{
    public void Configure(EntityTypeBuilder<GpsUnitPositionHistoryRecord> entity)
    {
        entity.ToTable("GpsUnitPositionHistoryRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_GpsUnitPositionHistoryRecords");
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.BitacoraFolio).HasMaxLength(60);
        entity.Property(e => e.Latitude).HasPrecision(18, 4);
        entity.Property(e => e.Longitude).HasPrecision(18, 4);
        entity.Property(e => e.IgnitionStatus).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SpeedKmh).HasPrecision(18, 4);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.PositionTimeUtc }).HasDatabaseName("IX_GpsUnitPositionHistoryRecords_CompanyUnitTime");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
