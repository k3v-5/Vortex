using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TripLogConfiguration : IEntityTypeConfiguration<TripLog>
{
    public void Configure(EntityTypeBuilder<TripLog> entity)
    {
        entity.ToTable("TripLogs", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.DriverFullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Origin).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Destination).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(200);
        entity.Property(e => e.RouteDistanceKm).HasPrecision(10, 2);
        entity.Property(e => e.CurrentLocationName).HasMaxLength(200);
        entity.Property(e => e.LastLatitude).HasPrecision(10, 7);
        entity.Property(e => e.LastLongitude).HasPrecision(10, 7);
        entity.Property(e => e.TargetTemperatureCelsius).HasPrecision(5, 2);
        entity.Property(e => e.CurrentTemperatureCelsius).HasPrecision(5, 2);
        entity.Property(e => e.ThermoFuelLevelPercent).HasPrecision(5, 2);
        entity.Property(e => e.ThermoStatusAlarmCode).HasMaxLength(50);
        entity.Property(e => e.RouteFinishedBy).HasMaxLength(100);
        entity.Property(e => e.TruncatedReason).HasMaxLength(300);

        entity.HasMany(e => e.Checkpoints)
        .WithOne(c => c.TripLog)
        .HasForeignKey(c => c.TripLogId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Observations)
        .WithOne(o => o.TripLog)
        .HasForeignKey(o => o.TripLogId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.RouteDeviations)
        .WithOne(d => d.TripLog)
        .HasForeignKey(d => d.TripLogId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.TemperatureReadings)
        .WithOne(t => t.TripLog)
        .HasForeignKey(t => t.TripLogId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId, e.CurrentStatus });
    }
}

internal sealed class TripLogCheckpointConfiguration : IEntityTypeConfiguration<TripLogCheckpoint>
{
    public void Configure(EntityTypeBuilder<TripLogCheckpoint> entity)
    {
        entity.ToTable("TripLogCheckpoints", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EventDescription).HasMaxLength(250);
        entity.Property(e => e.LocationName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Latitude).HasPrecision(10, 7);
        entity.Property(e => e.Longitude).HasPrecision(10, 7);
        entity.Property(e => e.TemperatureCelsius).HasPrecision(5, 2);
        entity.Property(e => e.ThermoFuelLevelPercent).HasPrecision(5, 2);
        entity.Property(e => e.ThermoAlarmCode).HasMaxLength(50);
        entity.Property(e => e.StatusIndicator).HasMaxLength(20).HasDefaultValue("OK");
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.ReportedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.TripLogId, e.EventTimestampUtc });
    }
}

internal sealed class TripLogObservationConfiguration : IEntityTypeConfiguration<TripLogObservation>
{
    public void Configure(EntityTypeBuilder<TripLogObservation> entity)
    {
        entity.ToTable("TripLogObservations", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Category).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Title).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.RecordedBy).HasMaxLength(100);
        entity.Property(e => e.ResolutionNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.TripLogId, e.IsResolved });
    }
}

internal sealed class TripRouteDeviationConfiguration : IEntityTypeConfiguration<TripRouteDeviation>
{
    public void Configure(EntityTypeBuilder<TripRouteDeviation> entity)
    {
        entity.ToTable("TripRouteDeviations", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginalRouteName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DeviatedRouteName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Reason).HasMaxLength(300).IsRequired();
        entity.Property(e => e.AdditionalDistanceKm).HasPrecision(10, 2);
        entity.Property(e => e.AdditionalTollCost).HasPrecision(10, 2);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => e.TripLogId);
    }
}

internal sealed class TripTruncatedReasonConfiguration : IEntityTypeConfiguration<TripTruncatedReason>
{
    public void Configure(EntityTypeBuilder<TripTruncatedReason> entity)
    {
        entity.ToTable("TripTruncatedReasons", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReasonCategory).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.SalvageAction).HasMaxLength(300);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.HasIndex(e => e.TripLogId);
    }
}

internal sealed class TripTemperatureReadingConfiguration : IEntityTypeConfiguration<TripTemperatureReading>
{
    public void Configure(EntityTypeBuilder<TripTemperatureReading> entity)
    {
        entity.ToTable("TripTemperatureReadings", "Tracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SensorChannel).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TemperatureCelsius).HasPrecision(5, 2);
        entity.Property(e => e.HumidityPercent).HasPrecision(5, 2);
        entity.Property(e => e.SetpointCelsius).HasPrecision(5, 2);
        entity.HasIndex(e => new { e.TripLogId, e.RecordedAtUtc });
    }
}
internal sealed class DriverTravelAdvanceConfiguration : IEntityTypeConfiguration<DriverTravelAdvance>
{
    public void Configure(EntityTypeBuilder<DriverTravelAdvance> entity)
    {
        entity.ToTable("DriverTravelAdvances", "Expenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(250);
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 2);
        entity.Property(e => e.DisbursedAmount).HasPrecision(18, 2);
        entity.Property(e => e.VerifiedAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceAmount).HasPrecision(18, 2);
        entity.Property(e => e.OriginalAmountBeforeSplit).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });

        entity.HasMany(e => e.ExpenseProofs)
        .WithOne(p => p.DriverTravelAdvance)
        .HasForeignKey(p => p.DriverTravelAdvanceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TravelExpenseProofConfiguration : IEntityTypeConfiguration<TravelExpenseProof>
{
    public void Configure(EntityTypeBuilder<TravelExpenseProof> entity)
    {
        entity.ToTable("TravelExpenseProofs", "Expenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentFolio).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SupplierRfc).HasMaxLength(20);
        entity.Property(e => e.SupplierName).HasMaxLength(200);
        entity.Property(e => e.FiscalUuid).HasMaxLength(50);
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 2);
        entity.Property(e => e.IvaRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.OtherTaxesAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.DriverTravelAdvanceId });
        entity.HasIndex(e => e.FiscalUuid);
    }
}

internal sealed class TravelExpenseConceptConfiguration : IEntityTypeConfiguration<TravelExpenseConcept>
{
    public void Configure(EntityTypeBuilder<TravelExpenseConcept> entity)
    {
        entity.ToTable("TravelExpenseConcepts", "Expenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DefaultDailyLimit).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode });
    }
}

internal sealed class DriverTravelAllowanceRateConfiguration : IEntityTypeConfiguration<DriverTravelAllowanceRate>
{
    public void Configure(EntityTypeBuilder<DriverTravelAllowanceRate> entity)
    {
        entity.ToTable("DriverTravelAllowanceRates", "Expenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DailyFoodAllowance).HasPrecision(18, 2);
        entity.Property(e => e.DailyLodgingAllowance).HasPrecision(18, 2);
        entity.Property(e => e.DailyManeuverAllowance).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.RateType, e.UnitType });
    }
}

internal sealed class PartnerExpenseDeductionConfiguration : IEntityTypeConfiguration<PartnerExpenseDeduction>
{
    public void Configure(EntityTypeBuilder<PartnerExpenseDeduction> entity)
    {
        entity.ToTable("PartnerExpenseDeductions", "Expenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.DeductionAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.PartnerOwnerId });
    }
}

internal sealed class DriverTravelExpenseLookupItemConfiguration : IEntityTypeConfiguration<DriverTravelExpenseLookupItem>
{
    public void Configure(EntityTypeBuilder<DriverTravelExpenseLookupItem> entity)
    {
        entity.ToTable("DriverTravelExpenseLookupItems", "Expenses");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CatalogType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CatalogType, e.Code });
    }
}

internal sealed class YardDockFacilityConfiguration : IEntityTypeConfiguration<YardDockFacility>
{
    public void Configure(EntityTypeBuilder<YardDockFacility> entity)
    {
        entity.ToTable("YardDockFacilities", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.City).HasMaxLength(100);
        entity.Property(e => e.State).HasMaxLength(100);
        entity.Property(e => e.Latitude).HasPrecision(10, 6);
        entity.Property(e => e.Longitude).HasPrecision(10, 6);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class YardDockBayConfiguration : IEntityTypeConfiguration<YardDockBay>
{
    public void Configure(EntityTypeBuilder<YardDockBay> entity)
    {
        entity.ToTable("YardDockBays", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BayNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Section).HasMaxLength(50);
        entity.HasOne(e => e.YardDockFacility)
        .WithMany(y => y.DockBays)
        .HasForeignKey(e => e.YardDockFacilityId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.YardDockFacilityId, e.BayNumber });
    }
}

internal sealed class GateAccessLogConfiguration : IEntityTypeConfiguration<GateAccessLog>
{
    public void Configure(EntityTypeBuilder<GateAccessLog> entity)
    {
        entity.ToTable("GateAccessLogs", "YardControl");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitPlate).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.GuardName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.FuelLevelPercentage).HasPrecision(5, 2);
        entity.HasOne(e => e.YardDockFacility)
        .WithMany()
        .HasForeignKey(e => e.YardDockFacilityId)
        .OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.Folio });
        entity.HasIndex(e => new { e.CompanyId, e.UnitEconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.AccessTimestampUtc });
    }
}
