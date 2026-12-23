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
    private async Task SeedDemoPart38Async(CancellationToken cancellationToken)
    {

        var f41CondNueva = new TireConditionCatalog
        {
            CompanyId = 1,
            ConditionCode = "NUEVA",
            ConditionName = "Neumático 100% Nuevo de Fábrica",
            IsUsableInOperation = true,
            RequiresRetreadProcessing = false,
            IsScrapFinalState = false,
            Description = "Neumático original sin renovados previos, apto para eje direccional o cualquier posición."
        };
        var f41CondR1 = new TireConditionCatalog
        {
            CompanyId = 1,
            ConditionCode = "RENOVADA_R1",
            ConditionName = "Primer Renovado / Recauchutado R1",
            IsUsableInOperation = true,
            RequiresRetreadProcessing = false,
            IsScrapFinalState = false,
            Description = "Banda precurada colocada sobre casco original de primer ciclo, apto para tracción y remolque."
        };
        var f41CondCasco = new TireConditionCatalog
        {
            CompanyId = 1,
            ConditionCode = "CASCO_APTO",
            ConditionName = "Casco Inspeccionado Apto para Renovado",
            IsUsableInOperation = false,
            RequiresRetreadProcessing = true,
            IsScrapFinalState = false,
            Description = "Neumático desmontado con remanente límite pero estructura íntegra aprobada para renovado."
        };
        var f41CondScrap = new TireConditionCatalog
        {
            CompanyId = 1,
            ConditionCode = "SCRAP_DESECHO",
            ConditionName = "Baja Definitiva / Desecho Ecológico",
            IsUsableInOperation = false,
            RequiresRetreadProcessing = false,
            IsScrapFinalState = true,
            Description = "Casco fatigado, daño estructural o separación de plies no reparable conforme a TMC RP 216."
        };

        var f41Size1 = new TireSizeSpecificationCatalog
        {
            CompanyId = 1,
            SizeCode = "295/75R22.5",
            NominalWidthMm = 295,
            AspectRatioPercentage = 75,
            RimDiameterInches = 22.5m,
            ConstructionType = "RADIAL",
            LoadIndexSingleKg = 3000,
            LoadIndexDualKg = 2725,
            SpeedRating = "L (120 km/h)",
            RecommendedRimType = "22.5 x 8.25 Acero o Aluminio",
            IsSmartWayStandardSize = true
        };
        var f41Size2 = new TireSizeSpecificationCatalog
        {
            CompanyId = 1,
            SizeCode = "11R22.5",
            NominalWidthMm = 279,
            AspectRatioPercentage = 80,
            RimDiameterInches = 22.5m,
            ConstructionType = "RADIAL",
            LoadIndexSingleKg = 2900,
            LoadIndexDualKg = 2650,
            SpeedRating = "L (120 km/h)",
            RecommendedRimType = "22.5 x 8.25 Acero",
            IsSmartWayStandardSize = true
        };

        var f41Damage1 = new TireDamageTypeCatalog
        {
            CompanyId = 1,
            DamageCode = "CORTE_LATERAL",
            DamageName = "Corte Profundo en Costado Lateral",
            TireZoneAffected = "COSTADO_LATERAL",
            SeverityGrade = "CRITICA",
            RequiresImmediateDismount = true,
            InvalidatesCasingForRetread = true,
            StandardReferenceTmc = "TMC RP 216 Sección 4.2"
        };
        var f41Damage2 = new TireDamageTypeCatalog
        {
            CompanyId = 1,
            DamageCode = "DESGASTE_ESCALONADO",
            DamageName = "Desgaste Escalonado por Desalineación o Amortiguadores",
            TireZoneAffected = "BANDA_RODAMIENTO",
            SeverityGrade = "MODERADA",
            RequiresImmediateDismount = false,
            InvalidatesCasingForRetread = false,
            StandardReferenceTmc = "TMC RP 216 Sección 2.1"
        };
        var f41Damage3 = new TireDamageTypeCatalog
        {
            CompanyId = 1,
            DamageCode = "IMPACTO_CEJA",
            DamageName = "Deformación / Ruptura de Ceja por Golpe en Rin",
            TireZoneAffected = "TALON_CEJA",
            SeverityGrade = "CRITICA",
            RequiresImmediateDismount = true,
            InvalidatesCasingForRetread = true,
            StandardReferenceTmc = "TMC RP 216 Sección 5.1"
        };

        var f41Brand1 = new TireBrandModelCatalog
        {
            CompanyId = 1,
            BrandName = "Michelin",
            ModelName = "X Multi Energy Z",
            TargetAxleApplication = "TODA_POSICION",
            OriginalTreadDepthMm = 15.0m,
            EstimatedLifespanOriginalKm = 210000,
            IsEpaSmartWayVerified = true,
            CountryOfOrigin = "USA / México"
        };
        var f41Brand2 = new TireBrandModelCatalog
        {
            CompanyId = 1,
            BrandName = "Bridgestone",
            ModelName = "Ecopia M710",
            TargetAxleApplication = "TRACCION",
            OriginalTreadDepthMm = 22.0m,
            EstimatedLifespanOriginalKm = 240000,
            IsEpaSmartWayVerified = true,
            CountryOfOrigin = "USA"
        };
        var f41Brand3 = new TireBrandModelCatalog
        {
            CompanyId = 1,
            BrandName = "Bandag",
            ModelName = "BDR-AS Pre-Cured Tread",
            TargetAxleApplication = "TRACCION",
            OriginalTreadDepthMm = 20.0m,
            EstimatedLifespanOriginalKm = 160000,
            IsEpaSmartWayVerified = true,
            CountryOfOrigin = "México"
        };

        var f41Pairing1 = new TireRfidTagPairing
        {
            CompanyId = 1,
            TireAssetId = 1,
            TireCode = "LL-10021",
            RfidTagEpcHex = "E28011700000020A1B2C3D4E",
            RfidFrequencyBand = "UHF_915_MHZ",
            ProtocolStandard = "ISO_18000_6C_GEN2",
            PairingDateUtc = DateTime.UtcNow.AddMonths(-3),
            PairedByTechnician = "Jorge Mendoza",
            IsActiveTag = true,
            LastScannedDateUtc = DateTime.UtcNow.AddHours(-2),
            LastScannedLocation = "ARCO_PATIO_MONTERREY_IN",
            LastScannedRssiSignalDbm = -56.20m,
            LastScannedVehicleEconomicNumber = "T-101",
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-3)
        };
        var f41Pairing2 = new TireRfidTagPairing
        {
            CompanyId = 2,
            TireAssetId = 2,
            TireCode = "LL-20045",
            RfidTagEpcHex = "E28011700000020A99887766",
            RfidFrequencyBand = "UHF_915_MHZ",
            ProtocolStandard = "ISO_18000_6C_GEN2",
            PairingDateUtc = DateTime.UtcNow.AddMonths(-1),
            PairedByTechnician = "Raúl Salinas",
            IsActiveTag = true,
            LastScannedDateUtc = DateTime.UtcNow.AddHours(-5),
            LastScannedLocation = "ARCO_NUEVO_LAREDO_OUT",
            LastScannedRssiSignalDbm = -51.80m,
            LastScannedVehicleEconomicNumber = "T-202",
            CreatedAtUtc = DateTime.UtcNow.AddMonths(-1)
        };

        var f41Dismount1 = new TireDismountAndScrapRecord
        {
            CompanyId = 1,
            DismountFolio = "DES-2026-0001",
            TireAssetId = 1,
            TireCode = "LL-10015",
            UnitId = 1,
            UnitEconomicNumber = "T-101",
            PositionCode = "E2-TDE",
            AxleNumber = 2,
            DismountDateUtc = DateTime.UtcNow.AddDays(-10),
            DismountOdometerKm = 245000,
            DismountTreadDepthMm = 3.20m,
            DismountReason = "DESGASTE_LIMITE",
            DismountedByTechnician = "Jorge Mendoza",
            DispositionDestination = "ENVIO_A_RENOVADO",
            DiagnosticNotes = "Desgaste parejo hasta límite de retiro para renovado en planta Bandag.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
        };
        var f41Dismount2 = new TireDismountAndScrapRecord
        {
            CompanyId = 2,
            DismountFolio = "DES-2026-0002",
            TireAssetId = 2,
            TireCode = "LL-20030",
            UnitId = 2,
            UnitEconomicNumber = "T-202",
            PositionCode = "E1-DD",
            AxleNumber = 1,
            DismountDateUtc = DateTime.UtcNow.AddDays(-4),
            DismountOdometerKm = 310500,
            DismountTreadDepthMm = 1.50m,
            DismountReason = "DANIO_ESTRUCTURAL",
            DismountedByTechnician = "Raúl Salinas",
            DispositionDestination = "SCRAP_DESECHO_DEFINITIVO",
            ScrapAuthorizationSupervisor = "Ing. Carlos Villalobos",
            ScrapDisposalCertificateFolio = "ACTA-ECOL-2026-881",
            ScrapSalvageCreditAmount = 150.00m,
            DiagnosticNotes = "Costado con corte severo que expuso cuerdas de acero, no apto para circular ni renovar.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
        };

        var f41AxleWear1 = new TireAxleWearAnalysis
        {
            CompanyId = 1,
            AnalysisFolio = "ANL-2026-0001",
            UnitId = 1,
            UnitEconomicNumber = "T-101",
            AxleNumber = 1,
            AxleType = "DIRECCIONAL",
            UnitOdometerKm = 245000,
            AnalysisDateUtc = DateTime.UtcNow.AddDays(-10),
            EvaluatedBySpecialist = "Jorge Mendoza",
            LeftTireCode = "LL-10021",
            LeftOuterMm = 7.20m,
            LeftCenterMm = 7.10m,
            LeftInnerMm = 7.00m,
            RightTireCode = "LL-10022",
            RightOuterMm = 7.00m,
            RightCenterMm = 7.00m,
            RightInnerMm = 6.90m,
            LeftWearDeltaMm = 0.20m,
            RightWearDeltaMm = 0.10m,
            CrossAxleDeltaMm = 0.15m,
            MechanicalDiagnostic = "DESGASTE_UNIFORME",
            RecommendedAction = "NINGUNA_CONTINUAR",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
        };
        var f41AxleWear2 = new TireAxleWearAnalysis
        {
            CompanyId = 2,
            AnalysisFolio = "ANL-2026-0002",
            UnitId = 2,
            UnitEconomicNumber = "T-202",
            AxleNumber = 1,
            AxleType = "DIRECCIONAL",
            UnitOdometerKm = 310500,
            AnalysisDateUtc = DateTime.UtcNow.AddDays(-3),
            EvaluatedBySpecialist = "Raúl Salinas",
            LeftTireCode = "LL-20041",
            LeftOuterMm = 8.50m,
            LeftCenterMm = 6.80m,
            LeftInnerMm = 5.20m,
            RightTireCode = "LL-20042",
            RightOuterMm = 5.50m,
            RightCenterMm = 7.00m,
            RightInnerMm = 8.40m,
            LeftWearDeltaMm = 3.30m,
            RightWearDeltaMm = 2.90m,
            CrossAxleDeltaMm = 0.30m,
            MechanicalDiagnostic = "DESALINEACION_CONVERGENCIA",
            RecommendedAction = "ALINEAR_BALANCEAR",
            CorrectiveWorkOrderId = 1042,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
        };

        var f41Casing1 = new TireCasingRetreadEvaluation
        {
            CompanyId = 1,
            EvaluationFolio = "CAS-2026-0001",
            TireAssetId = 1,
            TireCode = "LL-10015",
            DotSerialNumber = "DOT 1M4 B7 2824",
            AccumulatedRetreadCycles = 0,
            InspectionDateUtc = DateTime.UtcNow.AddDays(-8),
            PlantInspectorName = "Ing. Manuel Rivas",
            RetreadPlantName = "Bandag / Bridgestone Retread Plant Monterrey",
            IsCrownAreaIntact = true,
            IsSidewallCleanNoCuts = true,
            IsBeadAreaFreeOfDamage = true,
            IsInnerLinerHermetic = true,
            ShearographySteelCordApproved = true,
            EvaluationVerdict = "APROBADO_PARA_RENOVADO",
            AppliedTreadModelTarget = "Bandag BDR-AS",
            EstimatedCasingSalvageValue = 950.00m,
            TechnicalComments = "Casco de primer ciclo en condiciones óptimas para reencauche con garantía de 150,000 km.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-8)
        };
        var f41Casing2 = new TireCasingRetreadEvaluation
        {
            CompanyId = 2,
            EvaluationFolio = "CAS-2026-0002",
            TireAssetId = 2,
            TireCode = "LL-20030",
            DotSerialNumber = "DOT 2F6 C9 1523",
            AccumulatedRetreadCycles = 1,
            InspectionDateUtc = DateTime.UtcNow.AddDays(-3),
            PlantInspectorName = "Ing. Fernando Peña",
            RetreadPlantName = "Michelin Retread Technologies Laredo",
            IsCrownAreaIntact = true,
            IsSidewallCleanNoCuts = false,
            IsBeadAreaFreeOfDamage = true,
            IsInnerLinerHermetic = false,
            ShearographySteelCordApproved = false,
            EvaluationVerdict = "SCRAP_IRREPARABLE",
            AppliedTreadModelTarget = null,
            EstimatedCasingSalvageValue = 150.00m,
            TechnicalComments = "Separación de plies detectada por shearografía láser en costado. Dictamen de desecho irrevocable.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
        };

        _context.TireConditionCatalogs.AddRange(f41CondNueva, f41CondR1, f41CondCasco, f41CondScrap);
        _context.TireSizeSpecificationCatalogs.AddRange(f41Size1, f41Size2);
        _context.TireDamageTypeCatalogs.AddRange(f41Damage1, f41Damage2, f41Damage3);
        _context.TireBrandModelCatalogs.AddRange(f41Brand1, f41Brand2, f41Brand3);
        _context.TireRfidTagPairings.AddRange(f41Pairing1, f41Pairing2);
        _context.TireDismountAndScrapRecords.AddRange(f41Dismount1, f41Dismount2);
        _context.TireAxleWearAnalyses.AddRange(f41AxleWear1, f41AxleWear2);
        _context.TireCasingRetreadEvaluations.AddRange(f41Casing1, f41Casing2);
    }
}
