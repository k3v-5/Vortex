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
    private async Task SeedDemoPart09Async(CancellationToken cancellationToken)
    {

        var fa1 = new FixedAsset
        {
            Id = 1,
            CompanyId = 1,
            AssetCode = "ACT-2026-TRK01",
            Description = "Tractocamión Kenworth T680 Modelo 2024",
            AssetType = "TRACTOCAMION",
            AcquisitionDateUtc = DateTime.UtcNow.AddMonths(-12),
            OriginalAcquisitionCost = 2850000.0m,
            ResidualValue = 285000.0m,
            AnnualDepreciationRate = 25.0m,
            DepreciationMethod = "LINEA_RECTA",
            AccumulatedDepreciation = 641250.0m,
            CurrentBookValue = 2208750.0m,
            UsefulLifeMonths = 48,
            DepreciatedMonths = 12,
            SerialOrVin = "3BCHLPR98RN123456",
            AssociatedUnitId = 1,
            AssociatedUnitNumber = "T-101",
            CostCenter = "FLOTA_FORANEA",
            PhysicalLocation = "Base Monterrey",
            Status = "ACTIVO",
            Notes = "Unidad tractora asignada a rutas federales."
        };

        var fa2 = new FixedAsset
        {
            Id = 2,
            CompanyId = 1,
            AssetCode = "ACT-2026-REM01",
            Description = "Semirremolque Caja Seca Utility 53ft",
            AssetType = "REMOLQUE",
            AcquisitionDateUtc = DateTime.UtcNow.AddMonths(-24),
            OriginalAcquisitionCost = 820000.0m,
            ResidualValue = 82000.0m,
            AnnualDepreciationRate = 10.0m,
            DepreciationMethod = "LINEA_RECTA",
            AccumulatedDepreciation = 147600.0m,
            CurrentBookValue = 672400.0m,
            UsefulLifeMonths = 120,
            DepreciatedMonths = 24,
            SerialOrVin = "1UYVS2538R1894561",
            AssociatedUnitId = 2,
            AssociatedUnitNumber = "R-201",
            CostCenter = "FLOTA_FORANEA",
            PhysicalLocation = "Patio Laredo",
            Status = "ACTIVO",
            Notes = "Caja seca 53 pies suspensión neumática."
        };

        var fa3 = new FixedAsset
        {
            Id = 3,
            CompanyId = 2,
            AssetCode = "ACT-2026-SRV01",
            Description = "Servidor Dell PowerEdge R750xs Monitoreo GPS",
            AssetType = "EQUIPO_COMPUTO",
            AcquisitionDateUtc = DateTime.UtcNow.AddMonths(-6),
            OriginalAcquisitionCost = 145000.0m,
            ResidualValue = 0.0m,
            AnnualDepreciationRate = 30.0m,
            DepreciationMethod = "LINEA_RECTA",
            AccumulatedDepreciation = 21750.0m,
            CurrentBookValue = 123250.0m,
            UsefulLifeMonths = 40,
            DepreciatedMonths = 6,
            SerialOrVin = "CN-0G6T9P-72872-91A",
            AssociatedUnitId = null,
            AssociatedUnitNumber = string.Empty,
            CostCenter = "TECNOLOGIA_TELEMETRIA",
            PhysicalLocation = "Centro de Monitoreo C4",
            Status = "ACTIVO",
            Notes = "Servidor dedicado para integración telemetría y geocercas IoT."
        };

        var fad1 = new FixedAssetDepreciation
        {
            Id = 1,
            CompanyId = 1,
            FixedAssetId = 1,
            FiscalYear = 2026,
            FiscalPeriodMonth = 9,
            CalculationDateUtc = DateTime.UtcNow.AddDays(-15),
            DepreciatedAmount = 53437.5m,
            PriorBookValue = 2262187.5m,
            NewBookValue = 2208750.0m,
            AppliedRatePercentage = 2.0833m,
            AccountingDebitAccount = "5102-001",
            AccountingCreditAccount = "1209-001",
            Status = "CONTABILIZADO",
            Notes = "Depreciación contable y fiscal mes 09/2026 Kenworth T680"
        };

        var tire1 = new TireAsset
        {
            Id = 1,
            CompanyId = 1,
            TireCode = "LL-2026-0001",
            SerialNumber = "DOT-MICH-4823",
            Brand = "MICHELIN",
            Model = "X-LINE ENERGY Z",
            Size = "295/75R22.5",
            TireType = "NUEVA",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-3),
            PurchaseCost = 11200.0m,
            OriginalTreadDepthMm = 18.0m,
            CurrentTreadDepthMm = 15.5m,
            RetreadCount = 0,
            MaxAllowedRetreads = 2,
            CurrentUnitId = 1,
            CurrentUnitNumber = "T-101",
            AxlePosition = "DIRECCIONAL_IZQ",
            IsSteerAxle = true,
            InstallationOdometerKm = 45000.0m,
            CurrentOdometerKm = 62000.0m,
            TotalAccumulatedKm = 17000.0m,
            CostPerKilometer = 0.6588m,
            ConditionStatus = "EXCELENTE",
            LastInspectionDateUtc = DateTime.UtcNow.AddDays(-5),
            Notes = "Neumático nuevo de dirección con excelente rendimiento."
        };

        var tire2 = new TireAsset
        {
            Id = 2,
            CompanyId = 1,
            TireCode = "LL-2026-0002",
            SerialNumber = "DOT-BRDG-1224",
            Brand = "BRIDGESTONE",
            Model = "R283A ECOPIA",
            Size = "295/75R22.5",
            TireType = "NUEVA",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-8),
            PurchaseCost = 10800.0m,
            OriginalTreadDepthMm = 18.0m,
            CurrentTreadDepthMm = 8.0m,
            RetreadCount = 0,
            MaxAllowedRetreads = 2,
            CurrentUnitId = 1,
            CurrentUnitNumber = "T-101",
            AxlePosition = "TRACCION_1_IZQ_EXT",
            IsSteerAxle = false,
            InstallationOdometerKm = 15000.0m,
            CurrentOdometerKm = 62000.0m,
            TotalAccumulatedKm = 47000.0m,
            CostPerKilometer = 0.2298m,
            ConditionStatus = "BUENA",
            LastInspectionDateUtc = DateTime.UtcNow.AddDays(-5),
            Notes = "Tracción primer eje exterior con desgaste regular uniforme."
        };

        var tire3 = new TireAsset
        {
            Id = 3,
            CompanyId = 1,
            TireCode = "LL-2026-0003",
            SerialNumber = "DOT-GDYR-3322",
            Brand = "GOODYEAR",
            Model = "FUEL MAX LHD",
            Size = "295/75R22.5",
            TireType = "NUEVA",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-14),
            PurchaseCost = 9900.0m,
            OriginalTreadDepthMm = 18.0m,
            CurrentTreadDepthMm = 3.8m,
            RetreadCount = 0,
            MaxAllowedRetreads = 2,
            CurrentUnitId = 1,
            CurrentUnitNumber = "T-101",
            AxlePosition = "TRACCION_2_DER_INT",
            IsSteerAxle = false,
            InstallationOdometerKm = 10000.0m,
            CurrentOdometerKm = 62000.0m,
            TotalAccumulatedKm = 52000.0m,
            CostPerKilometer = 0.1904m,
            ConditionStatus = "ALERTA_ROTACION_PREVENTIVA",
            LastInspectionDateUtc = DateTime.UtcNow.AddDays(-2),
            Notes = "Profundidad en 3.8 mm, semáforo amarillo para rotación."
        };

        var tire4 = new TireAsset
        {
            Id = 4,
            CompanyId = 2,
            TireCode = "LL-2026-0004",
            SerialNumber = "DOT-CTPA-5521",
            Brand = "CONTINENTAL",
            Model = "HDL2 ECO PLUS",
            Size = "11R22.5",
            TireType = "NUEVA",
            PurchaseDateUtc = DateTime.UtcNow.AddMonths(-18),
            PurchaseCost = 11500.0m,
            OriginalTreadDepthMm = 20.0m,
            CurrentTreadDepthMm = 3.5m,
            RetreadCount = 0,
            MaxAllowedRetreads = 1,
            CurrentUnitId = 2,
            CurrentUnitNumber = "T-202",
            AxlePosition = "TRACCION_1_DER_EXT",
            IsSteerAxle = false,
            InstallationOdometerKm = 20000.0m,
            CurrentOdometerKm = 85000.0m,
            TotalAccumulatedKm = 65000.0m,
            CostPerKilometer = 0.1769m,
            ConditionStatus = "RETIRO_OBLIGATORIO_DESGASTE",
            LastInspectionDateUtc = DateTime.UtcNow.AddDays(-1),
            Notes = "Violación norma Seguridad (< 4.0 mm). Programado retiro urgente."
        };

        var ti1 = new TireInspection
        {
            Id = 1,
            CompanyId = 1,
            TireAssetId = 3,
            InspectionDateUtc = DateTime.UtcNow.AddDays(-2),
            InspectorName = "Carlos Mendoza (Taller Monterrey)",
            MeasuredTreadDepthMm = 3.8m,
            MeasuredPressurePsi = 105.0m,
            WearPattern = "UNIFORME",
            HasDamage = false,
            DamageDescription = string.Empty,
            ActionRecommended = "ROTAR_POSICION",
            TechnicalDiagnosis = "Profundidad en rango de alerta preventiva (3.8 mm). Programar rotación próxima."
        };

        var pol1 = new VehicleInsurancePolicy
        {
            Id = 1,
            CompanyId = 1,
            InsuranceCompanyName = "QUALITAS COMPAÑIA DE SEGUROS",
            PolicyNumber = "POL-QUA-2026-0814",
            EndorsementNumber = "000",
            UnitId = 1,
            UnitNumber = "T-101",
            CoverageType = "AMPLIA",
            EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-4),
            EffectiveEndDateUtc = DateTime.UtcNow.AddMonths(8),
            InsuredAmount = 2850000.0m,
            NetPremium = 68500.0m,
            MaterialDamageDeductiblePercentage = 5.0m,
            TotalTheftDeductiblePercentage = 10.0m,
            IncludesTowingAndRoadsideAssistance = true,
            PolicyStatus = "VIGENTE",
            BrokerContact = "Grupo Asesor Regiomontano",
            EmergencyPhone = "800-800-2880",
            Notes = "Póliza cobertura amplia tractocamión T-101."
        };

        var pol2 = new VehicleInsurancePolicy
        {
            Id = 2,
            CompanyId = 1,
            InsuranceCompanyName = "GNP SEGUROS",
            PolicyNumber = "POL-GNP-2025-9921",
            EndorsementNumber = "001",
            UnitId = 2,
            UnitNumber = "R-201",
            CoverageType = "RESPONSABILIDAD_CIVIL",
            EffectiveStartDateUtc = DateTime.UtcNow.AddYears(-1).AddDays(20),
            EffectiveEndDateUtc = DateTime.UtcNow.AddDays(20),
            InsuredAmount = 800000.0m,
            NetPremium = 24200.0m,
            MaterialDamageDeductiblePercentage = 5.0m,
            TotalTheftDeductiblePercentage = 10.0m,
            IncludesTowingAndRoadsideAssistance = true,
            PolicyStatus = "POR_VENCER",
            BrokerContact = "Asesores Integrales del Norte",
            EmergencyPhone = "800-400-9000",
            Notes = "Póliza próxima a vencer en 20 días. Requiere renovación."
        };

        var pol3 = new VehicleInsurancePolicy
        {
            Id = 3,
            CompanyId = 2,
            InsuranceCompanyName = "AXA SEGUROS MEXICO",
            PolicyNumber = "POL-AXA-2026-7733",
            EndorsementNumber = "000",
            UnitId = 3,
            UnitNumber = "T-303",
            CoverageType = "CARGA_PELIGROSA",
            EffectiveStartDateUtc = DateTime.UtcNow.AddMonths(-2),
            EffectiveEndDateUtc = DateTime.UtcNow.AddMonths(10),
            InsuredAmount = 3200000.0m,
            NetPremium = 89400.0m,
            MaterialDamageDeductiblePercentage = 5.0m,
            TotalTheftDeductiblePercentage = 10.0m,
            IncludesTowingAndRoadsideAssistance = true,
            PolicyStatus = "VIGENTE",
            BrokerContact = "Marsh McLennan México",
            EmergencyPhone = "800-900-1292",
            Notes = "Póliza especializada cruce fronterizo transfer con materiales peligrosos."
        };

        _context.FixedAssets.AddRange(fa1, fa2, fa3);
        _context.FixedAssetDepreciations.Add(fad1);
        _context.TireAssets.AddRange(tire1, tire2, tire3, tire4);
        _context.TireInspections.Add(ti1);
        _context.VehicleInsurancePolicies.AddRange(pol1, pol2, pol3);
    }
}
