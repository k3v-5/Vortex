using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class MinimumWageV2LegacyExtensionConfiguration : IEntityTypeConfiguration<MinimumWageV2LegacyExtension>
{
    public void Configure(EntityTypeBuilder<MinimumWageV2LegacyExtension> entity)
    {
        entity.ToTable("MinimumWageV2LegacyExtensions", "Payroll");
        entity.HasKey(e => e.Id);
        entity.HasOne<MinimumWageScheduleLegacyRecord>().WithMany().HasForeignKey(e => e.MinimumWageScheduleId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<WorkRiskClassCatalog>().WithMany().HasForeignKey(e => e.WorkRiskClassId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DailyUmaAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.DailyUmiAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.ProfessionalDailySalaryAmount).HasColumnType("decimal(18,4)");
        entity.Property(e => e.WorkRiskClassName).HasMaxLength(160);
        entity.HasIndex(e => e.MinimumWageScheduleId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WorkRiskClassId });
    }
}

internal sealed class PayrollWeekLegacyExtensionConfiguration : IEntityTypeConfiguration<PayrollWeekLegacyExtension>
{
    public void Configure(EntityTypeBuilder<PayrollWeekLegacyExtension> entity)
    {
        entity.ToTable("PayrollWeekLegacyExtensions", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasOne<PayrollCalendarWeek>().WithMany().HasForeignKey(e => e.PayrollCalendarWeekId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.WeekTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LegacyStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.PayrollCalendarWeekId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WeekTypeId });
    }
}

internal sealed class WarehouseExpressIssueLegacyRecordConfiguration : IEntityTypeConfiguration<WarehouseExpressIssueLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseExpressIssueLegacyRecord> entity)
    {
        entity.ToTable("WarehouseExpressIssueLegacies", "Inventory");
        entity.HasKey(e => e.Id);
        entity.HasOne<WarehouseLocation>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<WarehousePartItem>().WithMany().HasForeignKey(e => e.PartItemId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Folio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.DestinationType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(200);
        entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitCost).HasColumnType("decimal(18,4)");
        entity.Property(e => e.ExchangeRateDofApplied).HasColumnType("decimal(18,6)");
        entity.Property(e => e.SerialNumber).HasMaxLength(200);
        entity.Property(e => e.RecipientName).HasMaxLength(160);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId, e.Status });
    }
}

internal sealed class WarehouseExpressSerialStagingRecordConfiguration : IEntityTypeConfiguration<WarehouseExpressSerialStagingRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseExpressSerialStagingRecord> entity)
    {
        entity.ToTable("WarehouseExpressSerialStagings", "Inventory");
        entity.HasKey(e => e.Id);
        entity.HasOne<WarehouseLocation>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<WarehousePartItem>().WithMany().HasForeignKey(e => e.PartItemId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.StagingToken).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RequestedQuantity).HasColumnType("decimal(18,4)");
        entity.Property(e => e.SerialNumbersCsv).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.StagingToken }).IsUnique();
    }
}

internal sealed class WarehouseExpressAuthCodeLegacyRecordConfiguration : IEntityTypeConfiguration<WarehouseExpressAuthCodeLegacyRecord>
{
    public void Configure(EntityTypeBuilder<WarehouseExpressAuthCodeLegacyRecord> entity)
    {
        entity.ToTable("WarehouseExpressAuthCodeLegacies", "Inventory");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UserName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CodeSha256Hash).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.UserName, e.CodeSha256Hash }).IsUnique();
    }
}

internal sealed class YardDepartureBatchLegacyRecordConfiguration : IEntityTypeConfiguration<YardDepartureBatchLegacyRecord>
{
    public void Configure(EntityTypeBuilder<YardDepartureBatchLegacyRecord> entity)
    {
        entity.ToTable("YardDepartureBatchLegacies", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.LicensePlates).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperationType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DriverName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TruckEconomicNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(200);
        entity.Property(e => e.DestinationLocation).HasMaxLength(200);
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ParkingTerminalId, e.DepartureDateUtc });
    }
}

internal sealed class YardDepartureDetailLegacyRecordConfiguration : IEntityTypeConfiguration<YardDepartureDetailLegacyRecord>
{
    public void Configure(EntityTypeBuilder<YardDepartureDetailLegacyRecord> entity)
    {
        entity.ToTable("YardDepartureDetailLegacies", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.HasOne<YardDepartureBatchLegacyRecord>().WithMany().HasForeignKey(e => e.YardDepartureBatchId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<YardVehicleMovementRecord>().WithMany().HasForeignKey(e => e.YardVehicleMovementId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Vin).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PreviousEntryStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.YardDepartureBatchId, e.YardVehicleMovementId }).IsUnique();
    }
}

internal sealed class TerminalYardSpottingLegacyExtensionConfiguration : IEntityTypeConfiguration<TerminalYardSpottingLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TerminalYardSpottingLegacyExtension> entity)
    {
        entity.ToTable("TerminalYardSpottingLegacyExtensions", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.HasOne<TerminalYardSpottingMovement>().WithMany().HasForeignKey(e => e.SpottingMovementId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OriginName).HasMaxLength(200);
        entity.Property(e => e.DestinationName).HasMaxLength(200);
        entity.Property(e => e.TripTypeCode).HasMaxLength(60);
        entity.Property(e => e.TripTypeName).HasMaxLength(160);
        entity.Property(e => e.EconomicUnit).HasMaxLength(80);
        entity.Property(e => e.LegacyStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.SpottingMovementId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.MovementDateUtc });
    }
}

internal sealed class TerminalYardMovementOrderLinkConfiguration : IEntityTypeConfiguration<TerminalYardMovementOrderLink>
{
    public void Configure(EntityTypeBuilder<TerminalYardMovementOrderLink> entity)
    {
        entity.ToTable("TerminalYardMovementOrderLinks", "TerminalYard");
        entity.HasKey(e => e.Id);
        entity.HasOne<TerminalYardSpottingMovement>().WithMany().HasForeignKey(e => e.SpottingMovementId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OrderFolio).HasMaxLength(80);
        entity.Property(e => e.ContainerNumber).HasMaxLength(80);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SpottingMovementId, e.OrderId });
    }
}
