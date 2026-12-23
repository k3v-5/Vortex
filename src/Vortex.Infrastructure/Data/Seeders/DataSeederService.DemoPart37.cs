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
    private async Task SeedDemoPart37Async(CancellationToken cancellationToken)
    {

        var f40Verif1 = new VehicleEnvironmentalVerification
        {
            CompanyId = 1,
            VehicleId = 1,
            EconomicNumber = "T-101",
            VerificationCertificateFolio = "VER-NL-2026-08912",
            VerificationPeriod = "2026-1",
            HologramType = EnvironmentalHologramType.DobleCero_00,
            VerificationCenterName = "Centro de Verificación Vehicular Monterrey Poniente No. 04",
            LocationState = "Nuevo León",
            LocationMunicipality = "Monterrey",
            TestDateUtc = DateTime.UtcNow.AddDays(-20),
            ValidFromUtc = DateTime.UtcNow.AddDays(-20),
            ValidToUtc = DateTime.UtcNow.AddDays(160),
            SmokeAbsorptionCoefficientK = 0.4500m,
            SmokeOpacityPercentage = 14.50m,
            DynamometerHydrocarbonsPpm = 25.00m,
            DynamometerCarbonMonoxidePercent = 0.0400m,
            DynamometerNitrogenOxidesPpm = 180.00m,
            OdometerKm = 145200,
            CostAmount = 850.00m,
            Status = VerificationInspectionStatus.Aprobado,
            ApprovedByTechnician = "Ing. Manuel Cavazos (Técnico Certificado SEMARNAT)",
            TechnicalNotes = "Unidad tractocamión Kenworth T680 Euro VI con sistema de postratamiento SCR y filtro DPF en perfecto estado.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
        };

        var f40Verif2 = new VehicleEnvironmentalVerification
        {
            CompanyId = 2,
            VehicleId = 2,
            EconomicNumber = "T-102",
            VerificationCertificateFolio = "VER-CDMX-2026-44120",
            VerificationPeriod = "2026-1",
            HologramType = EnvironmentalHologramType.Cero_0,
            VerificationCenterName = "Verificentro BJ-22 Ciudad de México",
            LocationState = "CDMX",
            LocationMunicipality = "Benito Juárez",
            TestDateUtc = DateTime.UtcNow.AddDays(-15),
            ValidFromUtc = DateTime.UtcNow.AddDays(-15),
            ValidToUtc = DateTime.UtcNow.AddDays(165),
            SmokeAbsorptionCoefficientK = 0.6200m,
            SmokeOpacityPercentage = 19.20m,
            DynamometerHydrocarbonsPpm = 35.00m,
            DynamometerCarbonMonoxidePercent = 0.0800m,
            DynamometerNitrogenOxidesPpm = 240.00m,
            OdometerKm = 210800,
            CostAmount = 1100.00m,
            Status = VerificationInspectionStatus.Aprobado,
            ApprovedByTechnician = "Ing. Fernando Rivas (Verificador Ambiental)",
            TechnicalNotes = "Freightliner Cascadia DD15 con inyección urea y catalizador certificado. Pasa límites CAMe.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-15)
        };

        var f40SmartWay1 = new CleanTransportationSmartWayAssessment
        {
            CompanyId = 1,
            AssessmentYear = 2026,
            ProgramType = CleanTransportationProgramType.DualCertified,
            VehicleId = 1,
            EconomicNumber = "T-101",
            AnnualDistanceKm = 115000.00m,
            AnnualDieselConsumedLiters = 45000.00m,
            AverageFuelEfficiencyKmPerLiter = 2.56m,
            AnnualFreightTonKilometers = 2760000.00m,
            CarbonIntensityGramsCo2PerTonKm = 43.70m,
            HasSpeedGovernor = true,
            HasCabAeroRoofFairing = true,
            HasTrailerSideSkirts = true,
            HasLowRollingResistanceTires = true,
            HasAuxiliaryPowerUnitOrIdleReduction = true,
            HasTelematicsEcoDriving = true,
            AwardLevel = CleanTransportationAwardLevel.Excelente,
            AwardScore = 96.00m,
            AssessmentNotes = "Flota galardonada con reconocimiento de Desempeño Ambiental Sobresaliente SEMARNAT / Eficiencia 2026.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
        };

        var f40TripCo2_1 = new TripCarbonFootprintEmission
        {
            CompanyId = 1,
            TripFolio = "TRIP-202610-0981",
            VehicleId = 1,
            EconomicNumber = "T-101",
            OriginLocation = "CEDIS Monterrey Apodaca",
            DestinationLocation = "Terminal Pantaco CDMX",
            DistanceKm = 920.00m,
            CargoWeightTons = 24.50m,
            TonKilometers = 22540.00m,
            DieselConsumedLiters = 360.00m,
            EmissionFactorKgCo2ePerLiter = 2.6800m,
            TotalCo2eEmissionsKg = 964.80m,
            CarbonIntensityGramsCo2ePerTonKm = 42.80m,
            BaselineExpectedEmissionsKg = 1072.00m,
            EmissionsSavedKg = 107.20m,
            CalculationDateUtc = DateTime.UtcNow.AddDays(-2),
            IsOffsetCertified = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        };

        var f40Insurance1 = new EnvironmentalInsuranceAndCarbonOffset
        {
            CompanyId = 1,
            PolicyFolio = "POL-ECOL-2026-001",
            InsuranceCarrierName = "Chubb Seguros México - Póliza de Responsabilidad Ecológica",
            PolicyNumber = "ECOL-992144-CHB",
            CoverageType = EnvironmentalCoverageType.ResponsabilidadAmbientalSCT,
            InsuredAmount = 5000000.00m,
            DeductibleAmount = 50000.00m,
            ValidFromUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            ValidToUtc = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
            CarbonCreditsPurchasedTons = 150.00m,
            CarbonOffsetProjectName = "Manejo Forestal Sustentable y Reforestación Sierra Gorda (Certificado VCS-11942)",
            CarbonOffsetCertificateUrl = "https://storage.vortex.com/docs/offset/vcs_sierra_gorda_2026.pdf",
            Status = "Vigente",
            AnnualPremiumAmount = 45000.00m,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-40)
        };

        _context.VehicleEnvironmentalVerifications.Add(f40Verif1);
        _context.VehicleEnvironmentalVerifications.Add(f40Verif2);
        _context.CleanTransportationSmartWayAssessments.Add(f40SmartWay1);
        _context.TripCarbonFootprintEmissions.Add(f40TripCo2_1);
        _context.EnvironmentalInsuranceAndCarbonOffsets.Add(f40Insurance1);
    }
}
