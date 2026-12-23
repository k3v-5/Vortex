using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart27Async(CancellationToken cancellationToken)
    {

        var reefer1 = new ReeferUnitAsset
        {
            Id = 1,
            CompanyId = 1,
            EquipmentCode = "TH-501",
            SerialNumber = "TK-S600-2023-9912",
            Brand = "THERMO_KING",
            Model = "Precedent S-600",
            ModelYear = 2023,
            RefrigerantType = "R-404A",
            SupportedZonesCount = 1,
            EngineHoursAccumulated = 1420.5m,
            ElectricStandbyHoursAccumulated = 120.0m,
            AssignedTrailerEconomicNumber = "R-101",
            AuxiliaryTankCapacityLiters = 200.0m,
            TelematicsModemImei = "867123049182731",
            OperationalStatus = "EN_RUTA",
            Notes = "Termógrafo principal remolque 1 Vortex Transportes",
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-6),
            CreatedBy = "SISTEMAS"
        };

        var reefer2 = new ReeferUnitAsset
        {
            Id = 2,
            CompanyId = 2,
            EquipmentCode = "TH-602",
            SerialNumber = "CARR-VECT-8500-4411",
            Brand = "CARRIER_TRANSICOLD",
            Model = "Vector 8500 Multi-Temp",
            ModelYear = 2024,
            RefrigerantType = "R-452A",
            SupportedZonesCount = 2,
            EngineHoursAccumulated = 780.0m,
            ElectricStandbyHoursAccumulated = 250.0m,
            AssignedTrailerEconomicNumber = "R-202",
            AuxiliaryTankCapacityLiters = 220.0m,
            TelematicsModemImei = "867998811223344",
            OperationalStatus = "EN_RUTA",
            Notes = "Unidad bi-temperatura pharma Vortex Logistics",
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-4),
            CreatedBy = "SISTEMAS"
        };

        var coldTrip1 = new ColdChainTripOrder
        {
            Id = 1,
            CompanyId = 1,
            AssignmentOrderId = 1,
            AssignmentOrderFolio = "OA-2026-0001",
            ReeferUnitAssetId = 1,
            ReeferEquipmentCode = "TH-501",
            UnitEconomicNumber = "TR-101",
            TrailerEconomicNumber = "R-101",
            OperatorName = "Juan Carlos Pérez Morales",
            CargoType = "CARNE_CONGELADA",
            TemperatureZone = "CONGELADO",
            TargetSetPointCelsius = -18.0m,
            MinAllowedTemperatureCelsius = -22.0m,
            MaxAllowedTemperatureCelsius = -15.0m,
            TemperatureToleranceMarginCelsius = 2.5m,
            RequiredReeferMode = "CONTINUO",
            CargoLoadingTemperatureCelsius = -19.2m,
            IsPreCoolingCertified = true,
            PreCoolingCertifiedAtUtc = DateTime.UtcNow.AddHours(-18),
            PreCoolingCertifiedBy = "inspector.patio@vortex.com",
            CurrentReturnAirTempCelsius = -18.3m,
            CurrentSupplyAirTempCelsius = -20.1m,
            CurrentZone2TempCelsius = null,
            CurrentAmbientTempCelsius = 28.5m,
            CurrentFuelLevelPercent = 75.0m,
            CurrentReeferOperatingMode = "COOL",
            HasActiveThermalExcursion = false,
            ThermalExcursionTotalMinutes = 0,
            ColdChainStatus = "OPTIMA",
            QualityObservationNotes = "Carga estibada en rango óptimo de congelación sin oscilaciones.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-18),
            CreatedBy = "DESPACHO"
        };

        var coldTrip2 = new ColdChainTripOrder
        {
            Id = 2,
            CompanyId = 2,
            AssignmentOrderId = 2,
            AssignmentOrderFolio = "OA-2026-0002",
            ReeferUnitAssetId = 2,
            ReeferEquipmentCode = "TH-602",
            UnitEconomicNumber = "TR-201",
            TrailerEconomicNumber = "R-202",
            OperatorName = "Roberto Garza Salinas",
            CargoType = "FARMACEUTICO_VACUNAS",
            TemperatureZone = "REFRIGERADO",
            TargetSetPointCelsius = 4.0m,
            MinAllowedTemperatureCelsius = 2.0m,
            MaxAllowedTemperatureCelsius = 6.0m,
            TemperatureToleranceMarginCelsius = 1.0m,
            RequiredReeferMode = "CONTINUO",
            CargoLoadingTemperatureCelsius = 3.8m,
            IsPreCoolingCertified = true,
            PreCoolingCertifiedAtUtc = DateTime.UtcNow.AddHours(-10),
            PreCoolingCertifiedBy = "calidad.pharma@vortex.com",
            CurrentReturnAirTempCelsius = 4.1m,
            CurrentSupplyAirTempCelsius = 2.9m,
            CurrentZone2TempCelsius = 4.3m,
            CurrentAmbientTempCelsius = 32.0m,
            CurrentFuelLevelPercent = 88.0m,
            CurrentReeferOperatingMode = "COOL",
            HasActiveThermalExcursion = false,
            ThermalExcursionTotalMinutes = 0,
            ColdChainStatus = "OPTIMA",
            QualityObservationNotes = "Validado bajo protocolo FSMA y GDP farmacéutico.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-10),
            CreatedBy = "DESPACHO"
        };

        var telem1 = new ReeferTemperatureTelemetry
        {
            Id = 1,
            CompanyId = 1,
            ColdChainTripOrderId = 1,
            ReeferUnitAssetId = 1,
            ReeferEquipmentCode = "TH-501",
            TelemetryTimestampUtc = DateTime.UtcNow.AddMinutes(-5),
            Latitude = 25.6866m,
            Longitude = -100.3161m,
            SetPointCelsius = -18.0m,
            ReturnAirTempCelsius = -18.3m,
            DischargeAirTempCelsius = -20.1m,
            Zone2TempCelsius = null,
            AmbientTempCelsius = 28.5m,
            OperatingMode = "COOL",
            EngineSpeedMode = "HIGH_SPEED",
            FuelLevelPercent = 75.0m,
            BatteryVoltage = 13.2m,
            TotalEngineHours = 1420.5m,
            IsDoorOpen = false,
            IsAlarmActive = false,
            ActiveAlarmCodes = null,
            IsDeviationDetected = false,
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-5),
            CreatedBy = "TELEMATICS_GATEWAY"
        };

        var fuelVouch1 = new ReeferFuelVoucherAndEfficiency
        {
            Id = 1,
            CompanyId = 1,
            ColdChainTripOrderId = 1,
            VoucherFolio = "VT-2026-00001",
            ReeferEquipmentCode = "TH-501",
            TrailerEconomicNumber = "R-101",
            OperatorName = "Juan Carlos Pérez Morales",
            InitialEngineHours = 1400.0m,
            FinalEngineHours = 1420.0m,
            TotalOperatingHours = 20.0m,
            LoadedLiters = 50.0m,
            StandardExpectedRateLitersPerHour = 2.5m,
            ExpectedConsumptionLiters = 50.0m,
            ActualRateLitersPerHour = 2.5m,
            DifferenceLiters = 0.0m,
            FuelUnitPrice = 24.50m,
            TotalCostAmount = 1225.0m,
            ExcessiveConsumptionPenaltyAmount = 0m,
            EfficiencyStatus = "CONSUMO_NORMAL",
            SettlementResolutionNotes = "Consumo exacto en ruta conforme a tabla paramétrica.",
            ValidatedBy = "liquidador@vortex.com",
            ValidatedAtUtc = DateTime.UtcNow.AddHours(-1),
            CreatedAtUtc = DateTime.UtcNow.AddHours(-1),
            CreatedBy = "LIQUIDACIONES"
        };

        var preCoolCert1 = new PreCoolingInspectionCertificate
        {
            Id = 1,
            CompanyId = 1,
            CertificateFolio = "PREC-2026-00001",
            TrailerEconomicNumber = "R-101",
            ReeferEquipmentCode = "TH-501",
            InspectionYardLocation = "Patio Central Monterrey",
            InspectionDateUtc = DateTime.UtcNow.AddHours(-19),
            AmbientTemperatureCelsius = 30.0m,
            InitialBoxTemperatureCelsius = 26.5m,
            TargetPreCoolTemperatureCelsius = -18.0m,
            FinalPreCoolTemperatureCelsius = -18.5m,
            PreCoolingDurationMinutes = 55,
            AreDoorSealsIntact = true,
            AreAirChutesInstalledAndFunctional = true,
            IsDrainCleanAndUnobstructed = true,
            IsFloorGroovedForAirflow = true,
            IsInspectionApproved = true,
            InspectorFullName = "Martín Escamilla Torres",
            Observations = "Pre-enfriado satisfactorio y empaques en estado óptimo.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-19),
            CreatedBy = "INSPECTOR"
        };

        _context.ReeferUnitAssets.AddRange(reefer1, reefer2);
        _context.ColdChainTripOrders.AddRange(coldTrip1, coldTrip2);
        _context.ReeferTemperatureTelemetries.Add(telem1);
        _context.ReeferFuelVouchersAndEfficiencies.Add(fuelVouch1);
        _context.PreCoolingInspectionCertificates.Add(preCoolCert1);
    }
}
