using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UnitTraceabilityMovementRecordConfiguration : IEntityTypeConfiguration<UnitTraceabilityMovementRecord>
{
    public void Configure(EntityTypeBuilder<UnitTraceabilityMovementRecord> entity)
    {
        entity.ToTable("UnitTraceabilityMovementRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitTraceabilityMovementRecords");
        entity.Property(e => e.ActionCategory).HasMaxLength(25).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitCategory).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(120);
        entity.Property(e => e.DestinationLocation).HasMaxLength(120);
        entity.Property(e => e.OperatorName).HasMaxLength(160);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.FollowUpPickerKey).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber, e.MovementDateUtc })
            .HasDatabaseName("IX_UnitTraceabilityMovementRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UnitAccessoryHistoryRecordConfiguration : IEntityTypeConfiguration<UnitAccessoryHistoryRecord>
{
    public void Configure(EntityTypeBuilder<UnitAccessoryHistoryRecord> entity)
    {
        entity.ToTable("UnitAccessoryHistoryRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAccessoryHistoryRecords");
        entity.Property(e => e.TransactionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.AccessoriesSummary).HasMaxLength(400).IsRequired();
        entity.Property(e => e.CreatedByUser).HasMaxLength(80);
        entity.Property(e => e.QrReportKey).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber, e.AssignedDateUtc })
            .HasDatabaseName("IX_UnitAccessoryHistoryRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TravelExpenseReceiptHistoryRecordConfiguration : IEntityTypeConfiguration<TravelExpenseReceiptHistoryRecord>
{
    public void Configure(EntityTypeBuilder<TravelExpenseReceiptHistoryRecord> entity)
    {
        entity.ToTable("TravelExpenseReceiptHistoryRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_TravelExpenseReceiptHistoryRecords");
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Destination).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Concept).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ReceiptAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio, e.ReceiptDateUtc })
            .HasDatabaseName("IX_TravelExpenseReceiptHistoryRecords_CompanyFolioDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseStockEntryHistoryRecordConfiguration : IEntityTypeConfiguration<WarehouseStockEntryHistoryRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseStockEntryHistoryRecord> entity)
    {
        entity.ToTable("WarehouseStockEntryHistoryRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseStockEntryHistoryRecords");
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ItemCode).HasMaxLength(50);
        entity.Property(e => e.ItemName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.StockBefore).HasPrecision(18, 4);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.StockAfter).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.EntryDateUtc })
            .HasDatabaseName("IX_WarehouseStockEntryHistoryRecords_CompanyWhDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TrailerSuspensionHistoryRecordConfiguration : IEntityTypeConfiguration<TrailerSuspensionHistoryRecord>
{
    public void Configure(EntityTypeBuilder<TrailerSuspensionHistoryRecord> entity)
    {
        entity.ToTable("TrailerSuspensionHistoryRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_TrailerSuspensionHistoryRecords");
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SuspensionType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.RideHeightTargetMm).HasPrecision(18, 4);
        entity.Property(e => e.RideHeightActualMm).HasPrecision(18, 4);
        entity.Property(e => e.AirBagCondition).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ShockAbsorberStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.AxleAlignmentDeviationDegrees).HasPrecision(18, 4);
        entity.Property(e => e.CalibratedBy).HasMaxLength(120);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber, e.Status })
            .HasDatabaseName("IX_TrailerSuspensionHistoryRecords_CompanyTrailerStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class HomeOfficeAuthorizationRecordConfiguration : IEntityTypeConfiguration<HomeOfficeAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<HomeOfficeAuthorizationRecord> entity)
    {
        entity.ToTable("HomeOfficeAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_HomeOfficeAuthorizationRecords");
        entity.Property(e => e.PayrollNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WorkerName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.StartTime).HasMaxLength(10).IsRequired();
        entity.Property(e => e.EndTime).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Hours).HasPrecision(18, 4);
        entity.Property(e => e.SupervisorApprovedBy).HasMaxLength(80);
        entity.Property(e => e.HrApprovedBy).HasMaxLength(80);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.RequestDateUtc })
            .HasDatabaseName("IX_HomeOfficeAuthorizationRecords_CompanyWorkerDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
