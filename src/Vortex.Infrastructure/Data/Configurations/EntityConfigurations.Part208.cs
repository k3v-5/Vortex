using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UvaVerificationDictamenRecordConfiguration : IEntityTypeConfiguration<UvaVerificationDictamenRecord>
{
    public void Configure(EntityTypeBuilder<UvaVerificationDictamenRecord> entity)
    {
        entity.ToTable("UvaVerificationDictamenRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_UvaVerificationDictamenRecords");
        entity.Property(e => e.InspectionFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UvaDictamenFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UvaVerificationCenter).HasMaxLength(160).IsRequired();
        entity.Property(e => e.UvaHologramNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OverallResult).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InspectionType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber, e.UvaDictamenFolio }).HasDatabaseName("IX_UvaVerificationDictamenRecords_CompanyUnitFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class YardFuelDispenserAuditRecordConfiguration : IEntityTypeConfiguration<YardFuelDispenserAuditRecord>
{
    public void Configure(EntityTypeBuilder<YardFuelDispenserAuditRecord> entity)
    {
        entity.ToTable("YardFuelDispenserAuditRecords", "Fuel");
        entity.HasKey(e => e.Id).HasName("PK_YardFuelDispenserAuditRecords");
        entity.Property(e => e.TransactionFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TankCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DispenserHoseCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LitersDispensed).HasPrecision(18, 4);
        entity.Property(e => e.OdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.EcmOdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.PreviousOdometerKm).HasPrecision(18, 4);
        entity.Property(e => e.CalculatedEfficiencyKmpl).HasPrecision(18, 4);
        entity.Property(e => e.ExpectedEfficiencyKmpl).HasPrecision(18, 4);
        entity.Property(e => e.EfficiencyStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber, e.DispensedAtUtc }).HasDatabaseName("IX_YardFuelDispenserAuditRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TripDispersionOrderRecordConfiguration : IEntityTypeConfiguration<TripDispersionOrderRecord>
{
    public void Configure(EntityTypeBuilder<TripDispersionOrderRecord> entity)
    {
        entity.ToTable("TripDispersionOrderRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_TripDispersionOrderRecords");
        entity.Property(e => e.LoadNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.AgreementName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.NetRateAmount).HasPrecision(18, 4);
        entity.Property(e => e.OriginCity).HasMaxLength(120).IsRequired();
        entity.Property(e => e.DestinationCity).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AssignedProviderName).HasMaxLength(160);
        entity.Property(e => e.AssignedPowerUnitCode).HasMaxLength(50);
        entity.Property(e => e.DispersionStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AssignedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OrderId }).HasDatabaseName("IX_TripDispersionOrderRecords_CompanyOrder");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FleetUnitGroupMonitoringRecordConfiguration : IEntityTypeConfiguration<FleetUnitGroupMonitoringRecord>
{
    public void Configure(EntityTypeBuilder<FleetUnitGroupMonitoringRecord> entity)
    {
        entity.ToTable("FleetUnitGroupMonitoringRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_FleetUnitGroupMonitoringRecords");
        entity.Property(e => e.UnitGroupName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UnitCategory).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ClassificationOrType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.ClientName).HasMaxLength(180);
        entity.Property(e => e.RouteName).HasMaxLength(160);
        entity.Property(e => e.OriginLocation).HasMaxLength(120);
        entity.Property(e => e.DestinationLocation).HasMaxLength(120);
        entity.Property(e => e.RowColorHex).HasMaxLength(20);
        entity.Property(e => e.MonitoringStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.UnitCategory, e.UnitGroupId, e.EconomicNumber }).HasDatabaseName("IX_FleetUnitGroupMonitoringRecords_CategoryGroupUnit");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UnitAvailabilityYardRecordConfiguration : IEntityTypeConfiguration<UnitAvailabilityYardRecord>
{
    public void Configure(EntityTypeBuilder<UnitAvailabilityYardRecord> entity)
    {
        entity.ToTable("UnitAvailabilityYardRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAvailabilityYardRecords");
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CoordinatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ZoneName).HasMaxLength(100);
        entity.Property(e => e.CommentText).HasMaxLength(500);
        entity.Property(e => e.FollowUpStatusStart).HasMaxLength(80);
        entity.Property(e => e.FollowUpStatusFinal).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber, e.AvailabilityDateUtc }).HasDatabaseName("IX_UnitAvailabilityYardRecords_CompanyUnitDate");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UnitAvailabilityFollowUpWindowConfigConfiguration : IEntityTypeConfiguration<UnitAvailabilityFollowUpWindowConfig>
{
    public void Configure(EntityTypeBuilder<UnitAvailabilityFollowUpWindowConfig> entity)
    {
        entity.ToTable("UnitAvailabilityFollowUpWindowConfigs", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAvailabilityFollowUpWindowConfigs");
        entity.Property(e => e.StartWindowFromHm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.StartWindowToHm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.FinalWindowFromHm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.FinalWindowToHm).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => e.CompanyId).HasDatabaseName("IX_UnitAvailabilityFollowUpWindowConfigs_CompanyId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
