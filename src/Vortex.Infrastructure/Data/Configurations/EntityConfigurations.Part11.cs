using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TireTpmsSensorTelemetryConfiguration : IEntityTypeConfiguration<TireTpmsSensorTelemetry>
{
    public void Configure(EntityTypeBuilder<TireTpmsSensorTelemetry> entity)
    {
        entity.ToTable("TireTpmsSensors", "TireManagement");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SensorMacAddress).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TireCode).HasMaxLength(30);
        entity.Property(e => e.PositionCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AlertStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.CurrentPressurePsi).HasPrecision(18, 2);
        entity.Property(e => e.CurrentTemperatureCelsius).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.UnitId });
        entity.HasIndex(e => new { e.CompanyId, e.SensorMacAddress });
        entity.HasIndex(e => new { e.CompanyId, e.AlertStatus });
    }
}

internal sealed class TripAdvanceRequestConfiguration : IEntityTypeConfiguration<TripAdvanceRequest>
{
    public void Configure(EntityTypeBuilder<TripAdvanceRequest> entity)
    {
        entity.ToTable("TripAdvanceRequests", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AdvanceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FirstAuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.SecondAuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RejectionReason).HasMaxLength(250);

        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);
        entity.Property(e => e.TollCashAmount).HasPrecision(18, 2);
        entity.Property(e => e.EmergencyFuelAmount).HasPrecision(18, 2);
        entity.Property(e => e.MealsAndLodgingAmount).HasPrecision(18, 2);
        entity.Property(e => e.MinorManeuversAmount).HasPrecision(18, 2);
        entity.Property(e => e.MechanicalTireRepairAmount).HasPrecision(18, 2);
        entity.Property(e => e.CityTransitPermitsAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalRequestedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAuthorizedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalDisbursedAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalVouchedAmount).HasPrecision(18, 2);
        entity.Property(e => e.BalanceDifferenceAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AdvanceFolio });
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class TripAdvancePresetRateConfiguration : IEntityTypeConfiguration<TripAdvancePresetRate>
{
    public void Configure(EntityTypeBuilder<TripAdvancePresetRate> entity)
    {
        entity.ToTable("TripAdvancePresetRates", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PresetCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RouteOrigin).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RouteDestination).HasMaxLength(100).IsRequired();
        entity.Property(e => e.VehicleConfiguration).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();

        entity.Property(e => e.SuggestedTollsCash).HasPrecision(18, 2);
        entity.Property(e => e.SuggestedEmergencyFuel).HasPrecision(18, 2);
        entity.Property(e => e.SuggestedMealsAndLodging).HasPrecision(18, 2);
        entity.Property(e => e.SuggestedManeuversAndScale).HasPrecision(18, 2);
        entity.Property(e => e.SuggestedMiscellaneous).HasPrecision(18, 2);
        entity.Property(e => e.TotalSuggestedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.PresetCode });
        entity.HasIndex(e => new { e.CompanyId, e.RouteOrigin, e.RouteDestination });
    }
}

internal sealed class ElectronicDisbursementRecordConfiguration : IEntityTypeConfiguration<ElectronicDisbursementRecord>
{
    public void Configure(EntityTypeBuilder<ElectronicDisbursementRecord> entity)
    {
        entity.ToTable("ElectronicDisbursements", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DisbursementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisbursementMethod).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProviderOrBankName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RecipientClabeOrCard).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.TransactionTrackingFolio).HasMaxLength(100);
        entity.Property(e => e.DisbursedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DisbursementStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.DisbursedAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TripAdvanceRequestId });
        entity.HasIndex(e => new { e.CompanyId, e.DisbursementFolio });
    }
}

internal sealed class TripExpenseVoucherExpenseConfiguration : IEntityTypeConfiguration<TripExpenseVoucherExpense>
{
    public void Configure(EntityTypeBuilder<TripExpenseVoucherExpense> entity)
    {
        entity.ToTable("TripExpenseVouchers", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ExpenseCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CfdiUuid).HasMaxLength(36);
        entity.Property(e => e.VendorRfc).HasMaxLength(20);
        entity.Property(e => e.VendorBusinessName).HasMaxLength(150);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReviewStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReviewedBy).HasMaxLength(100);

        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.VatAmount).HasPrecision(18, 2);
        entity.Property(e => e.IepsAmount).HasPrecision(18, 2);
        entity.Property(e => e.RetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExchangeRate).HasPrecision(18, 4);

        entity.HasIndex(e => new { e.CompanyId, e.TripAdvanceRequestId });
        entity.HasIndex(e => new { e.CompanyId, e.CfdiUuid });
        entity.HasIndex(e => new { e.CompanyId, e.ReviewStatus });
    }
}

internal sealed class AdvanceLiquidationBalanceConfiguration : IEntityTypeConfiguration<AdvanceLiquidationBalance>
{
    public void Configure(EntityTypeBuilder<AdvanceLiquidationBalance> entity)
    {
        entity.ToTable("AdvanceLiquidationBalances", "TripAdvances");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.BalanceResolutionType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettlementAction).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SettledBy).HasMaxLength(100);

        entity.Property(e => e.DisbursedAdvanceTotal).HasPrecision(18, 2);
        entity.Property(e => e.FiscalVouchedTotal).HasPrecision(18, 2);
        entity.Property(e => e.NonFiscalVouchedTotal).HasPrecision(18, 2);
        entity.Property(e => e.TotalVouchedAmount).HasPrecision(18, 2);
        entity.Property(e => e.NetBalanceDifference).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.TripAdvanceRequestId });
        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.OperatorEmployeeId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class ReeferUnitAssetConfiguration : IEntityTypeConfiguration<ReeferUnitAsset>
{
    public void Configure(EntityTypeBuilder<ReeferUnitAsset> entity)
    {
        entity.ToTable("ReeferUnitAssets", "ReeferColdChain");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EquipmentCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RefrigerantType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AssignedTrailerEconomicNumber).HasMaxLength(30);
        entity.Property(e => e.TelematicsModemImei).HasMaxLength(50);
        entity.Property(e => e.OperationalStatus).HasMaxLength(50).IsRequired();

        entity.Property(e => e.EngineHoursAccumulated).HasPrecision(18, 2);
        entity.Property(e => e.ElectricStandbyHoursAccumulated).HasPrecision(18, 2);
        entity.Property(e => e.AuxiliaryTankCapacityLiters).HasPrecision(18, 2);
        entity.Property(e => e.NextServiceDueHours).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.EquipmentCode }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.AssignedTrailerEconomicNumber });
        entity.HasIndex(e => new { e.CompanyId, e.OperationalStatus });
    }
}

internal sealed class ColdChainTripOrderConfiguration : IEntityTypeConfiguration<ColdChainTripOrder>
{
    public void Configure(EntityTypeBuilder<ColdChainTripOrder> entity)
    {
        entity.ToTable("ColdChainTripOrders", "ReeferColdChain");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AssignmentOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReeferEquipmentCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CargoType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TemperatureZone).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequiredReeferMode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ColdChainStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CurrentReeferOperatingMode).HasMaxLength(50).IsRequired();

        entity.Property(e => e.TargetSetPointCelsius).HasPrecision(18, 2);
        entity.Property(e => e.MinAllowedTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.MaxAllowedTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.TemperatureToleranceMarginCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CargoLoadingTemperatureCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CurrentReturnAirTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CurrentSupplyAirTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CurrentZone2TempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CurrentAmbientTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.CurrentFuelLevelPercent).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.AssignmentOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.ReeferUnitAssetId });
        entity.HasIndex(e => new { e.CompanyId, e.ColdChainStatus });
        entity.HasIndex(e => new { e.CompanyId, e.HasActiveThermalExcursion });
    }
}

internal sealed class ReeferTemperatureTelemetryConfiguration : IEntityTypeConfiguration<ReeferTemperatureTelemetry>
{
    public void Configure(EntityTypeBuilder<ReeferTemperatureTelemetry> entity)
    {
        entity.ToTable("ReeferTemperatureTelemetries", "ReeferColdChain");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReeferEquipmentCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OperatingMode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EngineSpeedMode).HasMaxLength(50).IsRequired();

        entity.Property(e => e.Latitude).HasPrecision(18, 6);
        entity.Property(e => e.Longitude).HasPrecision(18, 6);
        entity.Property(e => e.SetPointCelsius).HasPrecision(18, 2);
        entity.Property(e => e.ReturnAirTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.DischargeAirTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.Zone2TempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.Zone3TempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.AmbientTempCelsius).HasPrecision(18, 2);
        entity.Property(e => e.FuelLevelPercent).HasPrecision(18, 2);
        entity.Property(e => e.BatteryVoltage).HasPrecision(18, 2);
        entity.Property(e => e.TotalEngineHours).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ColdChainTripOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.TelemetryTimestampUtc });
        entity.HasIndex(e => new { e.CompanyId, e.IsDeviationDetected });
    }
}

internal sealed class ReeferFuelVoucherAndEfficiencyConfiguration : IEntityTypeConfiguration<ReeferFuelVoucherAndEfficiency>
{
    public void Configure(EntityTypeBuilder<ReeferFuelVoucherAndEfficiency> entity)
    {
        entity.ToTable("ReeferFuelVouchersAndEfficiencies", "ReeferColdChain");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.VoucherFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ReeferEquipmentCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TrailerEconomicNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.EfficiencyStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ValidatedBy).HasMaxLength(100);

        entity.Property(e => e.InitialEngineHours).HasPrecision(18, 2);
        entity.Property(e => e.FinalEngineHours).HasPrecision(18, 2);
        entity.Property(e => e.TotalOperatingHours).HasPrecision(18, 2);
        entity.Property(e => e.LoadedLiters).HasPrecision(18, 2);
        entity.Property(e => e.StandardExpectedRateLitersPerHour).HasPrecision(18, 2);
        entity.Property(e => e.ExpectedConsumptionLiters).HasPrecision(18, 2);
        entity.Property(e => e.ActualRateLitersPerHour).HasPrecision(18, 2);
        entity.Property(e => e.DifferenceLiters).HasPrecision(18, 2);
        entity.Property(e => e.FuelUnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.TotalCostAmount).HasPrecision(18, 2);
        entity.Property(e => e.ExcessiveConsumptionPenaltyAmount).HasPrecision(18, 2);

        entity.HasIndex(e => new { e.CompanyId, e.ColdChainTripOrderId });
        entity.HasIndex(e => new { e.CompanyId, e.VoucherFolio }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.EfficiencyStatus });
    }
}
