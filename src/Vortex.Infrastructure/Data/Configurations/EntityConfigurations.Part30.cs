using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ElectronicTollBoothConfiguration : IEntityTypeConfiguration<ElectronicTollBooth>
{
    public void Configure(EntityTypeBuilder<ElectronicTollBooth> entity)
    {
        entity.ToTable("ElectronicTollBooths", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SctName).HasMaxLength(150);
        entity.Property(e => e.ProviderName).HasMaxLength(100);
        entity.Property(e => e.RouteType).HasMaxLength(50);
        entity.Property(e => e.StandardAxleClass).HasMaxLength(20);
        entity.Property(e => e.Rate2Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate3Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate4Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate5Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate6Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate7Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate8Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Rate9Axles).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TaxRate).HasColumnType("decimal(5,4)");
        entity.Property(e => e.Latitude).HasColumnType("decimal(11,8)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(11,8)");
    }
}

internal sealed class TollAuditDeviceTagConfiguration : IEntityTypeConfiguration<TollAuditDeviceTag>
{
    public void Configure(EntityTypeBuilder<TollAuditDeviceTag> entity)
    {
        entity.ToTable("TollAuditDeviceTags", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TagNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Provider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
    }
}

internal sealed class VehicleTagAssignmentConfiguration : IEntityTypeConfiguration<VehicleTagAssignment>
{
    public void Configure(EntityTypeBuilder<VehicleTagAssignment> entity)
    {
        entity.ToTable("VehicleTagAssignments", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VehiclePlate).HasMaxLength(20);
        entity.Property(e => e.TagNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TagProvider).HasMaxLength(50);
        entity.Property(e => e.AssignedBy).HasMaxLength(100);
    }
}

internal sealed class TollCrossingEventConfiguration : IEntityTypeConfiguration<TollCrossingEvent>
{
    public void Configure(EntityTypeBuilder<TollCrossingEvent> entity)
    {
        entity.ToTable("TollCrossingEvents", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CrossingFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(150);
        entity.Property(e => e.TripFolio).HasMaxLength(50);
        entity.Property(e => e.BoothCode).HasMaxLength(50);
        entity.Property(e => e.BoothName).HasMaxLength(150);
        entity.Property(e => e.LaneNumber).HasMaxLength(20);
        entity.Property(e => e.BilledAxleClass).HasMaxLength(20);
        entity.Property(e => e.AuthorizedAxleClass).HasMaxLength(20);
        entity.Property(e => e.ChargedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ExpectedAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DifferenceAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.VerificationSource).HasMaxLength(50);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(36);
        entity.Property(e => e.AuditSignatureSha256).HasMaxLength(64);
    }
}

internal sealed class TollConcessionaireStatementConfiguration : IEntityTypeConfiguration<TollConcessionaireStatement>
{
    public void Configure(EntityTypeBuilder<TollConcessionaireStatement> entity)
    {
        entity.ToTable("TollConcessionaireStatements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProviderName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.StatementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceUuid).HasMaxLength(36);
        entity.Property(e => e.TotalGrossAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalVatAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalNetAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class TollDiscrepancyAuditConfiguration : IEntityTypeConfiguration<TollDiscrepancyAudit>
{
    public void Configure(EntityTypeBuilder<TollDiscrepancyAudit> entity)
    {
        entity.ToTable("TollDiscrepancyAudits", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CrossingFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExpectedValue).HasMaxLength(100);
        entity.Property(e => e.BilledValue).HasMaxLength(100);
        entity.Property(e => e.FinancialImpact).HasColumnType("decimal(18,2)");
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.CarrierName).HasMaxLength(150);
        entity.Property(e => e.ResolvedBy).HasMaxLength(100);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50);
    }
}

internal sealed class MasterRouteConfiguration : IEntityTypeConfiguration<MasterRoute>
{
    public void Configure(EntityTypeBuilder<MasterRoute> entity)
    {
        entity.ToTable("MasterRoutes", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RouteCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TotalDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedTollCostSingle).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EstimatedTollCostFull).HasColumnType("decimal(18,2)");
        entity.Property(e => e.ApprovedByUser).HasMaxLength(100);
        entity.Property(e => e.AuditSignatureSha256).HasMaxLength(64);
    }
}

internal sealed class RouteLegConfiguration : IEntityTypeConfiguration<RouteLeg>
{
    public void Configure(EntityTypeBuilder<RouteLeg> entity)
    {
        entity.ToTable("RouteLegs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LegCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LegName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationLocationName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SingleFuelEfficiencyKmpl).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FullFuelEfficiencyKmpl).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RoadType).HasMaxLength(50);
    }
}

internal sealed class RouteLegSequenceConfiguration : IEntityTypeConfiguration<RouteLegSequence>
{
    public void Configure(EntityTypeBuilder<RouteLegSequence> entity)
    {
        entity.ToTable("RouteLegSequences", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CumulativeDistanceKm).HasColumnType("decimal(18,2)");
    }
}

internal sealed class ClientCommercialRouteConfiguration : IEntityTypeConfiguration<ClientCommercialRoute>
{
    public void Configure(EntityTypeBuilder<ClientCommercialRoute> entity)
    {
        entity.ToTable("ClientCommercialRoutes", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AgreementFolio).HasMaxLength(50);
        entity.Property(e => e.RatePerKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerTrip).HasColumnType("decimal(18,2)");
        entity.Property(e => e.RatePerPassenger).HasColumnType("decimal(18,2)");
        entity.Property(e => e.AdditionalChargeAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class RouteOperationalParameterConfiguration : IEntityTypeConfiguration<RouteOperationalParameter>
{
    public void Configure(EntityTypeBuilder<RouteOperationalParameter> entity)
    {
        entity.ToTable("RouteOperationalParameters", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ParameterType).HasMaxLength(50);
        entity.Property(e => e.VehicleAssetType).HasMaxLength(50);
    }
}

internal sealed class RouteLegExecutionLogConfiguration : IEntityTypeConfiguration<RouteLegExecutionLog>
{
    public void Configure(EntityTypeBuilder<RouteLegExecutionLog> entity)
    {
        entity.ToTable("RouteLegExecutionLogs", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RecordedDistanceKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.FuelConsumedLiters).HasColumnType("decimal(18,2)");
        entity.Property(e => e.CalculatedEfficiencyKmpl).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DriverName).HasMaxLength(150);
        entity.Property(e => e.VehicleEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DeviationReason).HasMaxLength(500);
        entity.Property(e => e.LogSignatureSha256).HasMaxLength(64);
    }
}

internal sealed class YardFacilityConfiguration : IEntityTypeConfiguration<YardFacility>
{
    public void Configure(EntityTypeBuilder<YardFacility> entity)
    {
        entity.ToTable("YardFacilities", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.YardCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.YardName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BaseLocationName).HasMaxLength(150);
        entity.Property(e => e.Latitude).HasColumnType("decimal(9,6)");
        entity.Property(e => e.Longitude).HasColumnType("decimal(9,6)");
        entity.Property(e => e.Address).HasMaxLength(300);
        entity.Property(e => e.SecurityContactPhone).HasMaxLength(50);
        entity.Property(e => e.YardSignatureSha256).HasMaxLength(64);
    }
}

internal sealed class YardVehicleCheckInConfiguration : IEntityTypeConfiguration<YardVehicleCheckIn>
{
    public void Configure(EntityTypeBuilder<YardVehicleCheckIn> entity)
    {
        entity.ToTable("YardVehicleCheckIns", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.GatePassFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50);
        entity.Property(e => e.LicensePlate).HasMaxLength(20);
        entity.Property(e => e.Trailer1Number).HasMaxLength(50);
        entity.Property(e => e.Trailer2Number).HasMaxLength(50);
        entity.Property(e => e.DollyNumber).HasMaxLength(50);
        entity.Property(e => e.DriverName).HasMaxLength(150);
        entity.Property(e => e.CarrierCompany).HasMaxLength(150);
        entity.Property(e => e.OdometerKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SecuritySealNumber).HasMaxLength(50);
        entity.Property(e => e.GateGuardUser).HasMaxLength(100);
        entity.Property(e => e.CheckInSignatureSha256).HasMaxLength(64);
    }
}

internal sealed class YardShuntMovementConfiguration : IEntityTypeConfiguration<YardShuntMovement>
{
    public void Configure(EntityTypeBuilder<YardShuntMovement> entity)
    {
        entity.ToTable("YardShuntMovements", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MovementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(50);
        entity.Property(e => e.TargetEquipmentNumber).HasMaxLength(50);
        entity.Property(e => e.OriginNode).HasMaxLength(100);
        entity.Property(e => e.DestinationNode).HasMaxLength(100);
        entity.Property(e => e.HostlerDriverName).HasMaxLength(150);
        entity.Property(e => e.HostlerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.MovementSignatureSha256).HasMaxLength(64);
    }
}

internal sealed class YardMovementTrackingConfiguration : IEntityTypeConfiguration<YardMovementTracking>
{
    public void Configure(EntityTypeBuilder<YardMovementTracking> entity)
    {
        entity.ToTable("YardMovementTrackings", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.HandoverType).HasMaxLength(50);
        entity.Property(e => e.UnitNumber).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.StartKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EndKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.DistanceCoveredKm).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SettlementRateAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class YardParkingSlotConfiguration : IEntityTypeConfiguration<YardParkingSlot>
{
    public void Configure(EntityTypeBuilder<YardParkingSlot> entity)
    {
        entity.ToTable("YardParkingSlots", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BlockZone).HasMaxLength(50);
        entity.Property(e => e.SlotName).HasMaxLength(50);
        entity.Property(e => e.OccupyingEquipmentNumber).HasMaxLength(50);
        entity.Property(e => e.OccupyingVin).HasMaxLength(17);
        entity.Property(e => e.AssignedCustomerName).HasMaxLength(150);
    }
}
