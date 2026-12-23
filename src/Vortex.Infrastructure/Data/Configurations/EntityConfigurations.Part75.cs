using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class PreconfiguredMaintenanceKitConfiguration : IEntityTypeConfiguration<PreconfiguredMaintenanceKit>
{
    public void Configure(EntityTypeBuilder<PreconfiguredMaintenanceKit> entity)
    {
        entity.ToTable("PreconfiguredMaintenanceKits", "MaintenanceAndWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.KitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.KitName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MaintenanceServiceType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EstimatedLaborHours).HasPrecision(18, 2);
        entity.Property(e => e.StandardKitCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.KitCode }).IsUnique();
    }
}

internal sealed class LogisticsLoadPlanConfiguration : IEntityTypeConfiguration<LogisticsLoadPlan>
{
    public void Configure(EntityTypeBuilder<LogisticsLoadPlan> entity)
    {
        entity.ToTable("LogisticsLoadPlans", "LogisticsAndLoad");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PlanFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200);
        entity.Property(e => e.OriginTerminal).HasMaxLength(100);
        entity.Property(e => e.DestinationTerminal).HasMaxLength(100);
        entity.Property(e => e.AssignedTractorNumber).HasMaxLength(50);
        entity.Property(e => e.AssignedCarHaulerMadrinaNumber).HasMaxLength(50);
        entity.Property(e => e.AssignedOperatorName).HasMaxLength(150);
        entity.Property(e => e.TotalWeightKg).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SupervisorValidationSignature).HasMaxLength(256);
        entity.HasIndex(e => new { e.CompanyId, e.PlanFolio }).IsUnique();
    }
}

internal sealed class TransportOrderRequestConfiguration : IEntityTypeConfiguration<TransportOrderRequest>
{
    public void Configure(EntityTypeBuilder<TransportOrderRequest> entity)
    {
        entity.ToTable("TransportOrderRequests", "LogisticsAndLoad");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(150);
        entity.Property(e => e.PickupAddress).HasMaxLength(100);
        entity.Property(e => e.DeliveryAddress).HasMaxLength(100);
        entity.Property(e => e.AgreedFreightRate).HasPrecision(18, 2);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio }).IsUnique();
    }
}

internal sealed class CarHaulerMadrinaYardItemConfiguration : IEntityTypeConfiguration<CarHaulerMadrinaYardItem>
{
    public void Configure(EntityTypeBuilder<CarHaulerMadrinaYardItem> entity)
    {
        entity.ToTable("CarHaulerMadrinaYardItems", "LogisticsAndLoad");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MadrinaNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LicensePlate).HasMaxLength(50);
        entity.Property(e => e.SerialOrDollyNumber).HasMaxLength(50);
        entity.Property(e => e.CurrentYardLocation).HasMaxLength(100);
        entity.Property(e => e.OperationalStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.MadrinaNumber }).IsUnique();
    }
}

internal sealed class VehicleVinTrackingItemConfiguration : IEntityTypeConfiguration<VehicleVinTrackingItem>
{
    public void Configure(EntityTypeBuilder<VehicleVinTrackingItem> entity)
    {
        entity.ToTable("VehicleVinTrackingItems", "LogisticsAndLoad");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VinNumber).HasMaxLength(17).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(80);
        entity.Property(e => e.Model).HasMaxLength(80);
        entity.Property(e => e.Color).HasMaxLength(50);
        entity.Property(e => e.AssignedCarHaulerNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.VinNumber });
    }
}

internal sealed class CargoRiggingEquipmentAssignmentConfiguration : IEntityTypeConfiguration<CargoRiggingEquipmentAssignment>
{
    public void Configure(EntityTypeBuilder<CargoRiggingEquipmentAssignment> entity)
    {
        entity.ToTable("CargoRiggingEquipmentAssignments", "LogisticsAndLoad");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EquipmentType).HasMaxLength(50);
        entity.Property(e => e.SerialOrCode).HasMaxLength(50);
        entity.Property(e => e.AssignedTractorOrTrailerNumber).HasMaxLength(50);
        entity.Property(e => e.AssignedOperatorName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentFolio });
    }
}

internal sealed class CargoTypeClassificationConfiguration : IEntityTypeConfiguration<CargoTypeClassification>
{
    public void Configure(EntityTypeBuilder<CargoTypeClassification> entity)
    {
        entity.ToTable("CargoTypeClassifications", "LogisticsAndLoad");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CargoCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(50);
        entity.Property(e => e.MaxAllowableWeightKg).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.CargoCode }).IsUnique();
    }
}

internal sealed class CostCenterConfiguration : IEntityTypeConfiguration<CostCenter>
{
    public void Configure(EntityTypeBuilder<CostCenter> entity)
    {
        entity.ToTable("CostCenters", "CostAccountingAndBudget");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.BusinessUnitName).HasMaxLength(100);
        entity.Property(e => e.Address).HasMaxLength(200);
        entity.Property(e => e.CostType).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class AnnualBudgetConfiguration : IEntityTypeConfiguration<AnnualBudget>
{
    public void Configure(EntityTypeBuilder<AnnualBudget> entity)
    {
        entity.ToTable("AnnualBudgets", "CostAccountingAndBudget");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AccountCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AccountDescription).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CostCenterCode).HasMaxLength(100);
        entity.Property(e => e.January).HasPrecision(18, 2);
        entity.Property(e => e.February).HasPrecision(18, 2);
        entity.Property(e => e.March).HasPrecision(18, 2);
        entity.Property(e => e.April).HasPrecision(18, 2);
        entity.Property(e => e.May).HasPrecision(18, 2);
        entity.Property(e => e.June).HasPrecision(18, 2);
        entity.Property(e => e.July).HasPrecision(18, 2);
        entity.Property(e => e.August).HasPrecision(18, 2);
        entity.Property(e => e.September).HasPrecision(18, 2);
        entity.Property(e => e.October).HasPrecision(18, 2);
        entity.Property(e => e.November).HasPrecision(18, 2);
        entity.Property(e => e.December).HasPrecision(18, 2);
        entity.Property(e => e.TotalAnnualBudget).HasPrecision(18, 2);
        entity.Property(e => e.TotalExecutedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.AccountCode });
    }
}

internal sealed class BudgetOperationalGoalConfiguration : IEntityTypeConfiguration<BudgetOperationalGoal>
{
    public void Configure(EntityTypeBuilder<BudgetOperationalGoal> entity)
    {
        entity.ToTable("BudgetOperationalGoals", "CostAccountingAndBudget");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
        entity.Property(e => e.TargetCategory).HasMaxLength(50);
        entity.Property(e => e.JanuaryTarget).HasPrecision(18, 2);
        entity.Property(e => e.FebruaryTarget).HasPrecision(18, 2);
        entity.Property(e => e.MarchTarget).HasPrecision(18, 2);
        entity.Property(e => e.AprilTarget).HasPrecision(18, 2);
        entity.Property(e => e.MayTarget).HasPrecision(18, 2);
        entity.Property(e => e.JuneTarget).HasPrecision(18, 2);
        entity.Property(e => e.JulyTarget).HasPrecision(18, 2);
        entity.Property(e => e.AugustTarget).HasPrecision(18, 2);
        entity.Property(e => e.SeptemberTarget).HasPrecision(18, 2);
        entity.Property(e => e.OctoberTarget).HasPrecision(18, 2);
        entity.Property(e => e.NovemberTarget).HasPrecision(18, 2);
        entity.Property(e => e.DecemberTarget).HasPrecision(18, 2);
        entity.Property(e => e.AnnualTargetTotal).HasPrecision(18, 2);
        entity.Property(e => e.AchievedActualTotal).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.ConceptCode });
    }
}

internal sealed class FinancialRatioAnalysisConfiguration : IEntityTypeConfiguration<FinancialRatioAnalysis>
{
    public void Configure(EntityTypeBuilder<FinancialRatioAnalysis> entity)
    {
        entity.ToTable("FinancialRatioAnalyses", "CostAccountingAndBudget");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FiscalPeriod).HasMaxLength(30).IsRequired();
        entity.Property(e => e.LiquidityRatio).HasPrecision(18, 4);
        entity.Property(e => e.AcidTestRatio).HasPrecision(18, 4);
        entity.Property(e => e.WorkingCapital).HasPrecision(18, 2);
        entity.Property(e => e.DebtToEquityRatio).HasPrecision(18, 4);
        entity.Property(e => e.OperatingMarginPercentage).HasPrecision(18, 2);
        entity.Property(e => e.NetMarginPercentage).HasPrecision(18, 2);
        entity.Property(e => e.ReturnOnAssetsRoa).HasPrecision(18, 2);
        entity.Property(e => e.ReturnOnEquityRoe).HasPrecision(18, 2);
        entity.Property(e => e.EvaluatorUser).HasMaxLength(100);
        entity.Property(e => e.FinancialHealthGrade).HasMaxLength(10);
        entity.Property(e => e.ExecutiveSummaryNotes).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalPeriod });
    }
}

internal sealed class CashFlowForecastScheduleConfiguration : IEntityTypeConfiguration<CashFlowForecastSchedule>
{
    public void Configure(EntityTypeBuilder<CashFlowForecastSchedule> entity)
    {
        entity.ToTable("CashFlowForecastSchedules", "CostAccountingAndBudget");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ForecastFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ForecastType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PartnerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
        entity.Property(e => e.InvoiceFiscalUuid).HasMaxLength(64);
        entity.Property(e => e.ExpectedAmount).HasPrecision(18, 2);
        entity.Property(e => e.ActualReceivedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10);
        entity.Property(e => e.VarianceAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.ForecastFolio });
        entity.HasIndex(e => new { e.CompanyId, e.ForecastType, e.DueDateUtc });
    }
}

internal sealed class TaxFuelIepsCostParameterConfiguration : IEntityTypeConfiguration<TaxFuelIepsCostParameter>
{
    public void Configure(EntityTypeBuilder<TaxFuelIepsCostParameter> entity)
    {
        entity.ToTable("TaxFuelIepsCostParameters", "CostAccountingAndBudget");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.FuelTypeDescription).HasMaxLength(80).IsRequired();
        entity.Property(e => e.IncentiveAmountPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.QuotaAmountPerLiter).HasPrecision(18, 4);
        entity.Property(e => e.LegalDecreeReference).HasMaxLength(100);
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.FuelTypeId, e.EffectiveStartDateUtc });
    }
}

internal sealed class TripTrackingLogEntryConfiguration : IEntityTypeConfiguration<TripTrackingLogEntry>
{
    public void Configure(EntityTypeBuilder<TripTrackingLogEntry> entity)
    {
        entity.ToTable("TripTrackingLogEntries", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.CheckpointName).HasMaxLength(150);
        entity.Property(e => e.EventType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Latitude).HasPrecision(10, 6);
        entity.Property(e => e.Longitude).HasPrecision(10, 6);
        entity.Property(e => e.OdometerKm).HasPrecision(12, 2);
        entity.Property(e => e.SpeedKmh).HasPrecision(6, 2);
        entity.Property(e => e.FuelLevelPercent).HasPrecision(5, 2);
        entity.Property(e => e.Comments).HasMaxLength(1000);
        entity.Property(e => e.SeverityLevel).HasMaxLength(30);
        entity.Property(e => e.ReportedBySource).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio, e.EventTimestampUtc });
        entity.HasIndex(e => new { e.CompanyId, e.UnitCode });
    }
}

internal sealed class MasterTrafficMonitoringItemConfiguration : IEntityTypeConfiguration<MasterTrafficMonitoringItem>
{
    public void Configure(EntityTypeBuilder<MasterTrafficMonitoringItem> entity)
    {
        entity.ToTable("MasterTrafficMonitoringItems", "TrafficAndTripTracking");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150);
        entity.Property(e => e.OriginCity).HasMaxLength(100);
        entity.Property(e => e.DestinationCity).HasMaxLength(100);
        entity.Property(e => e.UnitCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerCode).HasMaxLength(50);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.OperatorPhone).HasMaxLength(50);
        entity.Property(e => e.CurrentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LastReportLocation).HasMaxLength(250);
        entity.Property(e => e.ProgressPercent).HasPrecision(5, 2);
        entity.HasIndex(e => new { e.CompanyId, e.TripFolio });
        entity.HasIndex(e => new { e.CompanyId, e.CurrentStatus });
        entity.HasIndex(e => new { e.CompanyId, e.UnitCode });
    }
}
