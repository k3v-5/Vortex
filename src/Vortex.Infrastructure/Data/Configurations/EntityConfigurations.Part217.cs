using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrailerAirBrakeInspectionLegacyRecordConfiguration : IEntityTypeConfiguration<TrailerAirBrakeInspectionLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TrailerAirBrakeInspectionLegacyRecord> entity)
    {
        entity.ToTable("TrailerAirBrakeInspectionLegacyRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_TrailerAirBrakeInspectionLegacyRecords");
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.StrokeMeasurementMmAxle1).HasPrecision(18, 4);
        entity.Property(e => e.StrokeMeasurementMmAxle2).HasPrecision(18, 4);
        entity.Property(e => e.LiningThicknessMmAxle1).HasPrecision(18, 4);
        entity.Property(e => e.LiningThicknessMmAxle2).HasPrecision(18, 4);
        entity.Property(e => e.AirPressureLeakPsiPerMin).HasPrecision(18, 4);
        entity.Property(e => e.Verdict).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber, e.InspectionDateUtc })
            .HasDatabaseName("IX_TrailerAirBrakeInspectionLegacyRecords_CompanyTrailerDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ChecklistInspectionSummaryRecordConfiguration : IEntityTypeConfiguration<ChecklistInspectionSummaryRecord>
{
    public void Configure(EntityTypeBuilder<ChecklistInspectionSummaryRecord> entity)
    {
        entity.ToTable("ChecklistInspectionSummaryRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_ChecklistInspectionSummaryRecords");
        entity.Property(e => e.InspectionFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.OverallVerdict).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(400);
        entity.HasIndex(e => new { e.CompanyId, e.UnitNumber, e.InspectionDateUtc })
            .HasDatabaseName("IX_ChecklistInspectionSummaryRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PreTripInspectionFollowUpOrderRecordConfiguration : IEntityTypeConfiguration<PreTripInspectionFollowUpOrderRecord>
{
    public void Configure(EntityTypeBuilder<PreTripInspectionFollowUpOrderRecord> entity)
    {
        entity.ToTable("PreTripInspectionFollowUpOrderRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PreTripInspectionFollowUpOrderRecords");
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OrderType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SelectedConceptHeaders).HasMaxLength(500);
        entity.Property(e => e.GeneratedMaintenanceOrderFolio).HasMaxLength(50);
        entity.Property(e => e.OrderStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.InspectionId, e.EconomicNumber })
            .HasDatabaseName("IX_PreTripInspectionFollowUpOrderRecords_CompanyInspUnit");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ReeferThermographInventoryRecordConfiguration : IEntityTypeConfiguration<ReeferThermographInventoryRecord>
{
    public void Configure(EntityTypeBuilder<ReeferThermographInventoryRecord> entity)
    {
        entity.ToTable("ReeferThermographInventoryRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_ReeferThermographInventoryRecords");
        entity.Property(e => e.EquipmentCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(80);
        entity.Property(e => e.AssignedTrailerEconomicNumber).HasMaxLength(40);
        entity.Property(e => e.EngineHoursAccumulated).HasPrecision(18, 4);
        entity.Property(e => e.AuxiliaryTankCapacityLiters).HasPrecision(18, 4);
        entity.Property(e => e.OperationalStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Brand, e.OperationalStatus })
            .HasDatabaseName("IX_ReeferThermographInventoryRecords_CompanyBrandStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class YardUniformInventoryRecordConfiguration : IEntityTypeConfiguration<YardUniformInventoryRecord>
{
    public void Configure(EntityTypeBuilder<YardUniformInventoryRecord> entity)
    {
        entity.ToTable("YardUniformInventoryRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_YardUniformInventoryRecords");
        entity.Property(e => e.ItemCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(160).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(60).IsRequired();
        entity.Property(e => e.StandardNorm).HasMaxLength(60);
        entity.Property(e => e.YardLocation).HasMaxLength(120).IsRequired();
        entity.Property(e => e.StockQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ReorderPoint).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Category, e.ItemCode })
            .HasDatabaseName("IX_YardUniformInventoryRecords_CompanyCatItem");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WarehouseProductKardexRecordConfiguration : IEntityTypeConfiguration<WarehouseProductKardexRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseProductKardexRecord> entity)
    {
        entity.ToTable("WarehouseProductKardexRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_WarehouseProductKardexRecords");
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.StockBefore).HasPrecision(18, 4);
        entity.Property(e => e.QuantityDelta).HasPrecision(18, 4);
        entity.Property(e => e.StockAfter).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 4);
        entity.Property(e => e.ReferenceFolio).HasMaxLength(60);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.ProductId, e.MovementDateUtc })
            .HasDatabaseName("IX_WarehouseProductKardexRecords_CompanyWhProdDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
