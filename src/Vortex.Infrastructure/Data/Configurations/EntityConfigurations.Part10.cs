using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TollCrossingTransactionConfiguration : IEntityTypeConfiguration<TollCrossingTransaction>
{
    public void Configure(EntityTypeBuilder<TollCrossingTransaction> entity)
    {
        entity.ToTable("TollCrossingTransactions", "TollAndManeuver");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TransactionFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagCardNumber).HasMaxLength(100).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BoothCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LaneNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PaymentMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuditStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.ExpectedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ChargedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.CrossingTimestampUtc });
        entity.HasIndex(e => new { e.CompanyId, e.TagCardNumber, e.AuditStatus });
    }
}

internal sealed class LoadingUnloadingManeuverVoucherConfiguration : IEntityTypeConfiguration<LoadingUnloadingManeuverVoucher>
{
    public void Configure(EntityTypeBuilder<LoadingUnloadingManeuverVoucher> entity)
    {
        entity.ToTable("LoadingUnloadingManeuverVouchers", "TollAndManeuver");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ManeuverType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LocationFacilityName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatWithholdingAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio });
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.Status });
    }
}

internal sealed class TollInvoiceReconciliationConfiguration : IEntityTypeConfiguration<TollInvoiceReconciliation>
{
    public void Configure(EntityTypeBuilder<TollInvoiceReconciliation> entity)
    {
        entity.ToTable("TollInvoiceReconciliations", "TollAndManeuver");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReconciliationFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TagProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierInvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SupplierInvoiceUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.TotalExpectedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalInvoiceAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TagProvider, e.PeriodStartDateUtc });
    }
}

internal sealed class MaintenanceWorkshopConfiguration : IEntityTypeConfiguration<MaintenanceWorkshop>
{
    public void Configure(EntityTypeBuilder<MaintenanceWorkshop> entity)
    {
        entity.ToTable("MaintenanceWorkshops", "PredictiveMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkshopCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.WorkshopType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.YardLocation).HasMaxLength(150);
        entity.Property(e => e.ContactPhone).HasMaxLength(50);
        entity.Property(e => e.ManagerName).HasMaxLength(100);
        entity.Property(e => e.HourlyLaborRate).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.WorkshopCode });
    }
}

internal sealed class DiagnosticTroubleCodeConfiguration : IEntityTypeConfiguration<DiagnosticTroubleCode>
{
    public void Configure(EntityTypeBuilder<DiagnosticTroubleCode> entity)
    {
        entity.ToTable("DiagnosticTroubleCodes", "PredictiveMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DtcFormattedCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SystemCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.DashLamp).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RecommendedAction).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => new { e.CompanyId, e.SpnCode, e.FmiCode });
    }
}

internal sealed class EcmTelematicsIngestionConfiguration : IEntityTypeConfiguration<EcmTelematicsIngestion>
{
    public void Configure(EntityTypeBuilder<EcmTelematicsIngestion> entity)
    {
        entity.ToTable("EcmTelematicsIngestions", "PredictiveMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TelematicsProvider).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.OdometerKm).HasPrecision(18, 2);
        entity.Property(e => e.EngineHours).HasPrecision(18, 2);
        entity.Property(e => e.FuelConsumedTotalLiters).HasPrecision(18, 2);
        entity.Property(e => e.InstantFuelEconomyKmPerLiter).HasPrecision(18, 2);
        entity.Property(e => e.DefLevelPercentage).HasPrecision(18, 2);
        entity.Property(e => e.DefConsumedTotalLiters).HasPrecision(18, 2);
        entity.Property(e => e.EngineCoolantTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.EngineOilPressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.IngestionTimestampUtc });
    }
}

internal sealed class WorkshopMaintenanceIncidentConfiguration : IEntityTypeConfiguration<WorkshopMaintenanceIncident>
{
    public void Configure(EntityTypeBuilder<WorkshopMaintenanceIncident> entity)
    {
        entity.ToTable("WorkshopMaintenanceIncidents", "PredictiveMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.SpnFmiCode).HasMaxLength(50);
        entity.Property(e => e.SystemCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SeverityLevel).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DashLamp).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IncidentDescription).HasMaxLength(500).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(150);
        entity.Property(e => e.AssignedWorkOrderFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.Property(e => e.EstimatedLaborCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedPartsCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTowingCost).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedTotalCost).HasPrecision(18, 2);
        entity.Property(e => e.DriverChargeAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.IncidentFolio });
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.Status });
    }
}

internal sealed class PredictiveMaintenancePlanConfiguration : IEntityTypeConfiguration<PredictiveMaintenancePlan>
{
    public void Configure(EntityTypeBuilder<PredictiveMaintenancePlan> entity)
    {
        entity.ToTable("PredictiveMaintenancePlans", "PredictiveMaintenance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PlanCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PlanName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.VehicleModelFamily).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ServiceType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ChecklistSummary).HasMaxLength(1000);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.IntervalKm).HasPrecision(18, 2);
        entity.Property(e => e.IntervalHours).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceWarningKm).HasPrecision(18, 2);
        entity.Property(e => e.AdvanceWarningHours).HasPrecision(18, 2);
        entity.Property(e => e.GraceExcessKmAllowed).HasPrecision(18, 2);
        entity.Property(e => e.EstimatedDurationHours).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.PlanCode });
    }
}

internal sealed class VehicleTireAssetConfiguration : IEntityTypeConfiguration<VehicleTireAsset>
{
    public void Configure(EntityTypeBuilder<VehicleTireAsset> entity)
    {
        entity.ToTable("VehicleTireAssets", "TireManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(60).IsRequired();
        entity.Property(e => e.SizeSpecification).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RecommendedAxleType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AttachedTpmsSensorMac).HasMaxLength(50);

        entity.Property(e => e.PurchaseCost).HasPrecision(18, 2);
        entity.Property(e => e.OriginalTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CurrentTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CostPerKm).HasPrecision(18, 4);
        entity.Property(e => e.LastKnownPressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.LastKnownTemperatureCelsius).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TireCode });
        entity.HasIndex(e => new { e.CompanyId, e.DotSerialNumber });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class TirePositionAssignmentConfiguration : IEntityTypeConfiguration<TirePositionAssignment>
{
    public void Configure(EntityTypeBuilder<TirePositionAssignment> entity)
    {
        entity.ToTable("TirePositionAssignments", "TireManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PositionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AxleType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.MountedByTechnician).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DismountReason).HasMaxLength(100);
        entity.Property(e => e.DismountedByTechnician).HasMaxLength(150);

        entity.Property(e => e.MountTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.DismountTreadDepthMm).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TireAssetId });
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.IsActive });
    }
}

internal sealed class TireInspectionLogConfiguration : IEntityTypeConfiguration<TireInspectionLog>
{
    public void Configure(EntityTypeBuilder<TireInspectionLog> entity)
    {
        entity.ToTable("TireInspectionLogs", "TireManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50);
        entity.Property(e => e.PositionCode).HasMaxLength(50);
        entity.Property(e => e.InspectorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InspectionYardLocation).HasMaxLength(100).IsRequired();
        entity.Property(e => e.WearPattern).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DetectedDamageType).HasMaxLength(100);
        entity.Property(e => e.ActionRecommended).HasMaxLength(100).IsRequired();
        entity.Property(e => e.WearSeverityLamp).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);

        entity.Property(e => e.OuterTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.CenterTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.InnerTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.AverageTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.MeasuredPressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.RecommendedPressurePsi).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TireAssetId });
        entity.HasIndex(e => new { e.CompanyId, e.InspectionDateUtc });
    }
}

internal sealed class TireRetreadOrderConfiguration : IEntityTypeConfiguration<TireRetreadOrder>
{
    public void Configure(EntityTypeBuilder<TireRetreadOrder> entity)
    {
        entity.ToTable("TireRetreadOrders", "TireManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RetreadFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DotSerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RetreadSupplierName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TreadPatternName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SupplierCertificateFolio).HasMaxLength(50);
        entity.Property(e => e.WarrantyNotes).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RejectionReason).HasMaxLength(250);

        entity.Property(e => e.TargetTreadDepthMm).HasPrecision(18, 2);
        entity.Property(e => e.RetreadCost).HasPrecision(18, 2);
        entity.Property(e => e.ScrappedCasqueCreditAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.RetreadFolio });
        entity.HasIndex(e => new { e.CompanyId, e.TireAssetId });
    }
}
