using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class RouteSafetyRestrictionConfiguration : IEntityTypeConfiguration<RouteSafetyRestriction>
{
    public void Configure(EntityTypeBuilder<RouteSafetyRestriction> entity)
    {
        entity.ToTable("RouteSafetyRestrictions", "Operations");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RestrictionCode).HasMaxLength(50);
        entity.Property(e => e.RestrictionType).HasMaxLength(50);
        entity.Property(e => e.SeverityLevel).HasMaxLength(50);
        entity.Property(e => e.Description).HasMaxLength(1000);
        entity.HasOne(e => e.Route)
        .WithMany(r => r.SafetyRestrictions)
        .HasForeignKey(e => e.RouteId)
        .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.RouteId });
    }
}

internal sealed class TowingEquipmentConfiguration : IEntityTypeConfiguration<TowingEquipment>
{
    public void Configure(EntityTypeBuilder<TowingEquipment> entity)
    {
        entity.ToTable("TowingEquipments", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EquipmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(100);
        entity.Property(e => e.ModelYear).HasMaxLength(20);
        entity.Property(e => e.SerialNumber).HasMaxLength(100);
        entity.Property(e => e.LicensePlate).HasMaxLength(50);
        entity.Property(e => e.SctPermitNumber).HasMaxLength(100);
        entity.Property(e => e.SuspensionType).HasMaxLength(50);
        entity.Property(e => e.MinimumTireTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.ReeferModel).HasMaxLength(100);
        entity.Property(e => e.ReeferSerialNumber).HasMaxLength(100);
        entity.Property(e => e.TargetSetPointTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CurrentLocationYard).HasMaxLength(150);
        entity.Property(e => e.OwnershipType).HasMaxLength(50);
        entity.Property(e => e.OwnerPartnerName).HasMaxLength(200);
        entity.Property(e => e.SecurityDigitalSealSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.EquipmentCode }).IsUnique();
    }
}

internal sealed class DollyCouplingAssignmentConfiguration : IEntityTypeConfiguration<DollyCouplingAssignment>
{
    public void Configure(EntityTypeBuilder<DollyCouplingAssignment> entity)
    {
        entity.ToTable("DollyCouplingAssignments", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DollyCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LeadTrailerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailingTrailerCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignedTractorCode).HasMaxLength(50);
        entity.Property(e => e.AssignedOperatorName).HasMaxLength(150);
        entity.Property(e => e.YardLocation).HasMaxLength(150);
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.DollyId, e.IsActiveCoupling });
    }
}

internal sealed class EquipmentMaintenanceOrderConfiguration : IEntityTypeConfiguration<EquipmentMaintenanceOrder>
{
    public void Configure(EntityTypeBuilder<EquipmentMaintenanceOrder> entity)
    {
        entity.ToTable("EquipmentMaintenanceOrders", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(50);
        entity.Property(e => e.WorkshopType).HasMaxLength(50);
        entity.Property(e => e.WorkshopLocation).HasMaxLength(150);
        entity.Property(e => e.ExternalVendorName).HasMaxLength(200);
        entity.Property(e => e.ExternalInvoiceNumber).HasMaxLength(100);
        entity.Property(e => e.EstimatedCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.ActualLaborCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.ActualSparePartsCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.ActualTiresCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.TotalActualCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.ReportedDefectDescription).HasMaxLength(1000);
        entity.Property(e => e.WorkPerformedSummary).HasMaxLength(1000);
        entity.Property(e => e.AssignedTechnicianName).HasMaxLength(150);
        entity.Property(e => e.SupervisorApprovedBy).HasMaxLength(150);
        entity.Property(e => e.CertificationDigitalSealSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EquipmentId });
    }
}

internal sealed class MaintenanceTaskItemConfiguration : IEntityTypeConfiguration<MaintenanceTaskItem>
{
    public void Configure(EntityTypeBuilder<MaintenanceTaskItem> entity)
    {
        entity.ToTable("MaintenanceTaskItems", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaskCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TaskName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TaskCategory).HasMaxLength(50);
        entity.Property(e => e.CostLaborMxn).HasPrecision(18, 2);
        entity.Property(e => e.CostPartsMxn).HasPrecision(18, 2);
        entity.Property(e => e.TechnicianNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.MaintenanceOrderId });
    }
}

internal sealed class ReeferTelemetryLogConfiguration : IEntityTypeConfiguration<ReeferTelemetryLog>
{
    public void Configure(EntityTypeBuilder<ReeferTelemetryLog> entity)
    {
        entity.ToTable("ReeferTelemetryLogs", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EquipmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CurrentTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.SetPointTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.SupplyAirTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.ReturnAirTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.AmbientTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.OperatingMode).HasMaxLength(50);
        entity.Property(e => e.FuelLevelPercent).HasPrecision(18, 2);
        entity.Property(e => e.AlarmCode).HasMaxLength(100);
        entity.Property(e => e.GpsLatitude).HasPrecision(18, 6);
        entity.Property(e => e.GpsLongitude).HasPrecision(18, 6);
        entity.HasIndex(e => new { e.CompanyId, e.EquipmentId, e.ReadingTimestampUtc });
    }
}

internal sealed class EquipmentInspectionRecordConfiguration : IEntityTypeConfiguration<EquipmentInspectionRecord>
{
    public void Configure(EntityTypeBuilder<EquipmentInspectionRecord> entity)
    {
        entity.ToTable("EquipmentInspectionRecords", "Maintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EquipmentCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.YardLocation).HasMaxLength(150);
        entity.Property(e => e.MinTreadDepthMeasuredMm).HasPrecision(18, 2);
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.HasIndex(e => new { e.CompanyId, e.InspectionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EquipmentId });
    }
}

internal sealed class BulkFuelStorageTankConfiguration : IEntityTypeConfiguration<BulkFuelStorageTank>
{
    public void Configure(EntityTypeBuilder<BulkFuelStorageTank> entity)
    {
        entity.ToTable("BulkFuelStorageTanks", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TankName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.YardLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FuelType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NominalCapacityLiters).HasPrecision(18, 2);
        entity.Property(e => e.SafeOperationalCapacityLiters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentVolumeLiters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentVolumeCompensated15CLiters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentWaterLevelMm).HasPrecision(18, 2);
        entity.Property(e => e.CurrentTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CriticalLowLevelThresholdLiters).HasPrecision(18, 2);
        entity.Property(e => e.HighLevelAlarmThresholdLiters).HasPrecision(18, 2);
        entity.Property(e => e.TelemetryProbeModel).HasMaxLength(100);
        entity.Property(e => e.TelemetryProbeSerialNumber).HasMaxLength(100);
        entity.Property(e => e.AforoCertificateFolio).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TankCode }).IsUnique();
    }
}

internal sealed class BulkFuelReceptionConfiguration : IEntityTypeConfiguration<BulkFuelReception>
{
    public void Configure(EntityTypeBuilder<BulkFuelReception> entity)
    {
        entity.ToTable("BulkFuelReceptions", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReceptionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.RemisionFolio).HasMaxLength(100);
        entity.Property(e => e.SupplierInvoiceUuid).HasMaxLength(50);
        entity.Property(e => e.InvoicedLiters).HasPrecision(18, 2);
        entity.Property(e => e.InvoicedUnitPriceMxn).HasPrecision(18, 4);
        entity.Property(e => e.TotalInvoicedAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.CarrierTruckPlates).HasMaxLength(50);
        entity.Property(e => e.PipaEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.PipaDriverName).HasMaxLength(150);
        entity.Property(e => e.GrossWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.TareWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.NetWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.CalculatedDensityKgPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.ProbeVolumeBeforeDischargeLiters).HasPrecision(18, 2);
        entity.Property(e => e.ProbeVolumeAfterDischargeLiters).HasPrecision(18, 2);
        entity.Property(e => e.PhysicalLitersReceived).HasPrecision(18, 2);
        entity.Property(e => e.DischargeTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.VolumeCorrectionFactorVcf).HasPrecision(18, 6);
        entity.Property(e => e.CompensatedLiters15C).HasPrecision(18, 2);
        entity.Property(e => e.VolumeDiscrepancyLiters).HasPrecision(18, 2);
        entity.Property(e => e.DiscrepancyPercentage).HasPrecision(18, 4);
        entity.Property(e => e.MeasuredWaterMm).HasPrecision(18, 2);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ReceptionFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.StorageTankId });
    }
}

internal sealed class FuelDispensaryPumpConfiguration : IEntityTypeConfiguration<FuelDispensaryPump>
{
    public void Configure(EntityTypeBuilder<FuelDispensaryPump> entity)
    {
        entity.ToTable("FuelDispensaryPumps", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DispensaryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispensaryName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BrandModel).HasMaxLength(100);
        entity.Property(e => e.PumpSerialNumber).HasMaxLength(100);
        entity.Property(e => e.CurrentMechanicalTotalizerLiters).HasPrecision(18, 2);
        entity.Property(e => e.CurrentElectronicTotalizerLiters).HasPrecision(18, 2);
        entity.Property(e => e.FlowRateLitersPerMinute).HasPrecision(18, 2);
        entity.Property(e => e.CalibrationCertificateFolio).HasMaxLength(100);
        entity.Property(e => e.VolumetricErrorPercentage).HasPrecision(18, 4);
        entity.Property(e => e.CalibrationLeadSealFolio).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DispensaryCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.StorageTankId });
    }
}

internal sealed class YardFuelDispensationConfiguration : IEntityTypeConfiguration<YardFuelDispensation>
{
    public void Configure(EntityTypeBuilder<YardFuelDispensation> entity)
    {
        entity.ToTable("YardFuelDispensations", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DispensationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispensaryCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TractorLicensePlate).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RfidTagOrVoucherCode).HasMaxLength(100);
        entity.Property(e => e.WorkOrderOrTripFolio).HasMaxLength(100);
        entity.Property(e => e.StartTotalizerLiters).HasPrecision(18, 2);
        entity.Property(e => e.EndTotalizerLiters).HasPrecision(18, 2);
        entity.Property(e => e.LitersDispensed).HasPrecision(18, 2);
        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.EngineHours).HasPrecision(18, 2);
        entity.Property(e => e.UnitCostMxn).HasPrecision(18, 4);
        entity.Property(e => e.TotalCostMxn).HasPrecision(18, 2);
        entity.Property(e => e.FuelTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.DigitalSignatureSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DispensationFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.StorageTankId });
        entity.HasIndex(e => new { e.CompanyId, e.TractorId });
    }
}

internal sealed class BulkFuelTransferConfiguration : IEntityTypeConfiguration<BulkFuelTransfer>
{
    public void Configure(EntityTypeBuilder<BulkFuelTransfer> entity)
    {
        entity.ToTable("BulkFuelTransfers", "Fuel");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransferFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceTankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SourceYardLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TargetTankCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TargetYardLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TransferredLitersSent).HasPrecision(18, 2);
        entity.Property(e => e.TransferredLitersReceived).HasPrecision(18, 2);
        entity.Property(e => e.InTransitLossLiters).HasPrecision(18, 2);
        entity.Property(e => e.LossPercentage).HasPrecision(18, 4);
        entity.Property(e => e.SourceTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.TargetTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.UnitCostMxn).HasPrecision(18, 4);
        entity.Property(e => e.TotalTransferAmountMxn).HasPrecision(18, 2);
        entity.Property(e => e.TransportVehiclePlate).HasMaxLength(50);
        entity.Property(e => e.DriverName).HasMaxLength(150);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(150);
        entity.Property(e => e.ConfirmedBy).HasMaxLength(150);
        entity.Property(e => e.RejectionReason).HasMaxLength(500);
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.TransferFolio }).IsUnique();
    }
}
