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
    private async Task SeedDemoPart25Async(CancellationToken cancellationToken)
    {

        var vehicleTire1 = new VehicleTireAsset
        {
            Id = 1,
            CompanyId = 1,
            TireCode = "LL-10021",
            DotSerialNumber = "1DOT B99R 1224",
            Brand = "Michelin",
            Model = "X Multi D",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            PurchaseCost = 9500.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-8),
            PurchaseInvoiceFolio = "FAC-MICH-8812",
            SupplierName = "Michelin México S.A. de C.V.",
            OriginalTreadDepthMm = 22.0m,
            CurrentTreadDepthMm = 18.5m,
            RetreadCycleCount = 0,
            AccumulatedKm = 48000,
            CostPerKm = 0.1979m,
            Status = "MONTADA_UNIDAD",
            CurrentUnitId = 1,
            CurrentUnitEconomicNumber = "TR-101",
            CurrentPositionCode = "E2-TIE",
            CurrentAxleNumber = 2,
            MountDateUtc = DateTime.UtcNow.AddMonths(-7),
            MountOdometerKm = 100000,
            AttachedTpmsSensorMac = "TPMS-01-A1",
            LastKnownPressurePsi = 104.5m,
            LastKnownTemperatureCelsius = 42.0m,
            LastTelemetryTimestampUtc = DateTime.UtcNow.AddMinutes(-5),
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-8),
            CreatedBy = "TireAdmin"
        };

        var vehicleTire2 = new VehicleTireAsset
        {
            Id = 2,
            CompanyId = 1,
            TireCode = "LL-10022",
            DotSerialNumber = "2DOT C88T 2223",
            Brand = "Bridgestone",
            Model = "M726 ELA",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            PurchaseCost = 8800.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-18),
            PurchaseInvoiceFolio = "FAC-BRI-5541",
            SupplierName = "Bridgestone de México",
            OriginalTreadDepthMm = 24.0m,
            CurrentTreadDepthMm = 8.5m,
            RetreadCycleCount = 1,
            AccumulatedKm = 135000,
            CostPerKm = 0.0889m,
            Status = "MONTADA_UNIDAD",
            CurrentUnitId = 1,
            CurrentUnitEconomicNumber = "TR-101",
            CurrentPositionCode = "E2-TII",
            CurrentAxleNumber = 2,
            MountDateUtc = DateTime.UtcNow.AddMonths(-10),
            MountOdometerKm = 75000,
            AttachedTpmsSensorMac = "TPMS-01-A2",
            LastKnownPressurePsi = 88.5m,
            LastKnownTemperatureCelsius = 46.0m,
            LastTelemetryTimestampUtc = DateTime.UtcNow.AddMinutes(-10),
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-18),
            CreatedBy = "TireAdmin"
        };

        var vehicleTire3 = new VehicleTireAsset
        {
            Id = 3,
            CompanyId = 1,
            TireCode = "LL-10023",
            DotSerialNumber = "3DOT D77U 0522",
            Brand = "Continental",
            Model = "HDL2 DL",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            PurchaseCost = 8200.00m,
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-24),
            PurchaseInvoiceFolio = "FAC-CONT-3321",
            SupplierName = "Continental Tire de México",
            OriginalTreadDepthMm = 21.0m,
            CurrentTreadDepthMm = 3.4m, 
            RetreadCycleCount = 0,
            AccumulatedKm = 175000,
            CostPerKm = 0.0469m,
            Status = "EN_RENOVADO",
            CurrentUnitId = null,
            CurrentUnitEconomicNumber = null,
            CurrentPositionCode = null,
            CurrentAxleNumber = null,
            MountDateUtc = null,
            MountOdometerKm = null,
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-24),
            CreatedBy = "TireAdmin"
        };

        _context.VehicleTireAssets.AddRange(vehicleTire1, vehicleTire2, vehicleTire3);


        var assign1 = new TirePositionAssignment
        {
            Id = 1,
            CompanyId = 1,
            TireAssetId = 1,
            TireCode = "LL-10021",
            UnitId = 1,
            UnitEconomicNumber = "TR-101",
            AxleNumber = 2,
            PositionCode = "E2-TIE",
            AxleType = "TRACCION",
            MountDateUtc = DateTime.UtcNow.AddMonths(-7),
            MountOdometerKm = 100000,
            MountTreadDepthMm = 22.0m,
            MountedByTechnician = "Pedro Martínez (Taller Patio MTY)",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-7),
            CreatedBy = "Pedro Martínez"
        };

        var assign2 = new TirePositionAssignment
        {
            Id = 2,
            CompanyId = 1,
            TireAssetId = 2,
            TireCode = "LL-10022",
            UnitId = 1,
            UnitEconomicNumber = "TR-101",
            AxleNumber = 2,
            PositionCode = "E2-TII",
            AxleType = "TRACCION",
            MountDateUtc = DateTime.UtcNow.AddMonths(-10),
            MountOdometerKm = 75000,
            MountTreadDepthMm = 18.0m,
            MountedByTechnician = "Pedro Martínez (Taller Patio MTY)",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-10),
            CreatedBy = "Pedro Martínez"
        };

        _context.TirePositionAssignments.AddRange(assign1, assign2);


        var tireInsp1 = new TireInspectionLog
        {
            Id = 1,
            CompanyId = 1,
            TireAssetId = 1,
            TireCode = "LL-10021",
            UnitId = 1,
            UnitEconomicNumber = "TR-101",
            PositionCode = "E2-TIE",
            InspectionDateUtc = DateTime.UtcNow.AddDays(-2),
            OdometerAtInspectionKm = 148000,
            InspectorName = "Carlos Sánchez (Inspector Llantas)",
            InspectionYardLocation = "Patio Monterrey Central",
            OuterTreadDepthMm = 18.6m,
            CenterTreadDepthMm = 18.5m,
            InnerTreadDepthMm = 18.4m,
            AverageTreadDepthMm = 18.5m,
            MeasuredPressurePsi = 104.5m,
            RecommendedPressurePsi = 105.0m,
            WearPattern = "UNIFORME",
            DetectedDamageType = "NINGUNO",
            ActionRecommended = "CONTINUAR_OPERACION",
            WearSeverityLamp = "VERDE",
            Notes = "Desgaste parejo y hombros limpios.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "Carlos Sánchez"
        };

        var tireInsp2 = new TireInspectionLog
        {
            Id = 2,
            CompanyId = 1,
            TireAssetId = 3,
            TireCode = "LL-10023",
            UnitId = null,
            UnitEconomicNumber = null,
            PositionCode = null,
            InspectionDateUtc = DateTime.UtcNow.AddDays(-5),
            OdometerAtInspectionKm = 175000,
            InspectorName = "Carlos Sánchez (Inspector Llantas)",
            InspectionYardLocation = "Patio Monterrey Central",
            OuterTreadDepthMm = 3.6m,
            CenterTreadDepthMm = 3.3m,
            InnerTreadDepthMm = 3.3m,
            AverageTreadDepthMm = 3.4m,
            MeasuredPressurePsi = 95.0m,
            RecommendedPressurePsi = 105.0m,
            WearPattern = "DESGASTE_NORMAL_LIMITE",
            DetectedDamageType = "NINGUNO",
            ActionRecommended = "RETIRAR_PARA_RENOVADO",
            WearSeverityLamp = "AMARILLO",
            Notes = "Casco limpio e íntegro sin cuerdas expuestas. Excelente candidato para primera revitalización Bandag.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-5),
            CreatedBy = "Carlos Sánchez"
        };

        _context.TireInspectionLogs.AddRange(tireInsp1, tireInsp2);


        var retread1 = new TireRetreadOrder
        {
            Id = 1,
            CompanyId = 1,
            RetreadFolio = "REN-2026-0001",
            TireAssetId = 3,
            TireCode = "LL-10023",
            DotSerialNumber = "3DOT D77U 0522",
            PreRetreadCycleCount = 0,
            RetreadSupplierId = 1,
            RetreadSupplierName = "Bandag / Grupo Raga Monterrey",
            TreadPatternName = "BDR-AS (Banda Tracción Toda Estación)",
            TargetTreadDepthMm = 18.0m,
            ShippedDateUtc = DateTime.UtcNow.AddDays(-3),
            RetreadCost = 3250.00m,
            WarrantyNotes = "Garantía de adherencia de banda 100,000 km o 12 meses.",
            Status = "EN_PROCESO_PLANTA",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3),
            CreatedBy = "RetreadManager"
        };

        _context.TireRetreadOrders.Add(retread1);


        var tpms1 = new TireTpmsSensorTelemetry
        {
            Id = 1,
            CompanyId = 1,
            SensorMacAddress = "TPMS-01-A1",
            UnitId = 1,
            UnitEconomicNumber = "TR-101",
            TireAssetId = 1,
            TireCode = "LL-10021",
            PositionCode = "E2-TIE",
            CurrentPressurePsi = 104.5m,
            CurrentTemperatureCelsius = 42.0m,
            BatteryPercentage = 98,
            IsRapidLeakDetected = false,
            TelemetryTimestampUtc = DateTime.UtcNow.AddMinutes(-5),
            AlertStatus = "NORMAL",
            RequiresDispatchLockout = false,
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-5),
            CreatedBy = "TpmsGateway"
        };

        var tpms2 = new TireTpmsSensorTelemetry
        {
            Id = 2,
            CompanyId = 1,
            SensorMacAddress = "TPMS-01-A2",
            UnitId = 1,
            UnitEconomicNumber = "TR-101",
            TireAssetId = 2,
            TireCode = "LL-10022",
            PositionCode = "E2-TII",
            CurrentPressurePsi = 88.5m,
            CurrentTemperatureCelsius = 46.0m,
            BatteryPercentage = 95,
            IsRapidLeakDetected = false,
            TelemetryTimestampUtc = DateTime.UtcNow.AddMinutes(-10),
            AlertStatus = "BAJA_PRESION_LEVE",
            RequiresDispatchLockout = false,
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-10),
            CreatedBy = "TpmsGateway"
        };

        _context.TireTpmsSensors.AddRange(tpms1, tpms2);
    }
}
