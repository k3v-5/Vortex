using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class EnvironmentalEmissionsTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly EnvironmentalEmissionsService _service;

    public EnvironmentalEmissionsTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"EnvironmentalEmissionsTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultEnvironmentalEmissionsPolicy>();
        services.AddTransient<StrictProfileEnvironmentalEmissionsPolicy>();
        var serviceProvider = services.BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);

        _service = new EnvironmentalEmissionsService(
            _dbContext,
            _tenantPolicyProvider,
            new CreateEnvironmentalVerificationValidator(),
            new CreateSmartWayAssessmentValidator(),
            new CalculateTripCarbonFootprintValidator(),
            new CreateEnvironmentalInsuranceOffsetValidator(),
            NullLogger<EnvironmentalEmissionsService>.Instance
        );
    }

    [Fact]
    public void EvaluateVerificationCompliance_DefaultPolicy_WhenWithinLimits_ShouldPass()
    {

        var policy = new DefaultEnvironmentalEmissionsPolicy();

        var result = policy.EvaluateVerificationCompliance(0.45m, 15.0m, 2022);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
    }

    [Fact]
    public void EvaluateVerificationCompliance_DefaultPolicy_WhenExceedsOpacity_ShouldFail()
    {

        var policy = new DefaultEnvironmentalEmissionsPolicy();

        var result = policy.EvaluateVerificationCompliance(1.20m, 42.0m, 2020);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("supera el límite normativo");
    }

    [Fact]
    public void EvaluateVerificationCompliance_SpecializedPolicy_StrictSmartWayLimits_WhenExceeds_ShouldFail()
    {

        var policy = new StrictProfileEnvironmentalEmissionsPolicy();

        var result = policy.EvaluateVerificationCompliance(0.90m, 22.0m, 2024);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("supera el umbral estricto Seguridad/Eficiencia");
    }

    [Fact]
    public void CalculateTripCo2eKg_ShouldMultiplyCorrectlyBy2_68()
    {

        var policy = new DefaultEnvironmentalEmissionsPolicy();

        var co2 = policy.CalculateTripCo2eKg(100.0m);

        co2.Should().Be(268.00m);
    }

    [Fact]
    public void CalculateCarbonIntensityGramsPerTonKm_ShouldComputeCorrectly()
    {

        var policy = new DefaultEnvironmentalEmissionsPolicy();

        var intensity = policy.CalculateCarbonIntensityGramsPerTonKm(268.0m, 5000.0m);

        intensity.Should().Be(53.60m);
    }

    [Fact]
    public async Task RegisterVerificationAsync_WhenValid_ShouldCreateRecordAndSetStatus()
    {

        var dto = new CreateEnvironmentalVerificationDto(
            VehicleId: 10,
            EconomicNumber: "T-801",
            VerificationCertificateFolio: "VER-NL-2026-9901",
            VerificationPeriod: "2026-1",
            HologramType: EnvironmentalHologramType.DobleCero_00,
            VerificationCenterName: "Verificentro San Pedro 01",
            LocationState: "Nuevo León",
            LocationMunicipality: "San Pedro Garza García",
            TestDateUtc: DateTime.UtcNow,
            SmokeAbsorptionCoefficientK: 0.35m,
            SmokeOpacityPercentage: 11.2m,
            DynamometerHydrocarbonsPpm: 15.0m,
            DynamometerCarbonMonoxidePercent: 0.02m,
            DynamometerNitrogenOxidesPpm: 120.0m,
            OdometerKm: 85000,
            CostAmount: 950.0m,
            ApprovedByTechnician: "Ing. Laura Garza",
            TechnicalNotes: "Motor Cummins X15 Euro VI perfecto.",
            VehicleModelYear: 2024
        );

        var result = await _service.CreateVerificationAsync(1, dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Status.Should().Be(VerificationInspectionStatus.Aprobado);
        result.Value.EconomicNumber.Should().Be("T-801");
        result.Value.SmokeAbsorptionCoefficientK.Should().Be(0.35m);

        var dbRecord = await _dbContext.VehicleEnvironmentalVerifications.FirstOrDefaultAsync(v => v.EconomicNumber == "T-801");
        dbRecord.Should().NotBeNull();
        dbRecord!.VerificationCertificateFolio.Should().Be("VER-NL-2026-9901");
    }

    [Fact]
    public async Task RegisterSmartWayAssessmentAsync_WhenAllAeroEquipped_ShouldAwardExcelente()
    {

        var dto = new CreateSmartWayAssessmentDto(
            AssessmentYear: 2026,
            ProgramType: CleanTransportationProgramType.DualCertified,
            VehicleId: 10,
            EconomicNumber: "T-801",
            AnnualDistanceKm: 120000.0m,
            AnnualDieselConsumedLiters: 46000.0m,
            AnnualFreightTonKilometers: 2880000.0m,
            HasSpeedGovernor: true,
            HasCabAeroRoofFairing: true,
            HasTrailerSideSkirts: true,
            HasLowRollingResistanceTires: true,
            HasAuxiliaryPowerUnitOrIdleReduction: true,
            HasTelematicsEcoDriving: true,
            AssessmentNotes: "Auditoría anual Eficiencia completada con puntaje óptimo."
        );

        var result = await _service.CreateSmartWayAssessmentAsync(1, dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AwardLevel.Should().Be(CleanTransportationAwardLevel.Excelente);
        result.Value.AwardScore.Should().Be(100.0m);
        result.Value.CarbonIntensityGramsCo2PerTonKm.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task CalculateTripCarbonFootprintAsync_ShouldCalculateEmissionsAndSavings()
    {

        var dto = new CalculateTripCarbonFootprintDto(
            TripFolio: "TRIP-2026-TEST-01",
            AssignmentOrderId: 55,
            VehicleId: 10,
            EconomicNumber: "T-801",
            OriginLocation: "Monterrey",
            DestinationLocation: "Laredo",
            DistanceKm: 230.0m,
            CargoWeightTons: 20.0m,
            DieselConsumedLiters: 80.0m,
            BaselineEfficiencyKmPerLiter: 2.30m 
        );

        var result = await _service.CalculateTripCarbonFootprintAsync(1, dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalCo2eEmissionsKg.Should().Be(214.40m); 
        result.Value.BaselineExpectedEmissionsKg.Should().Be(268.00m); 
        result.Value.EmissionsSavedKg.Should().Be(53.60m); 
    }

    [Fact]
    public async Task RegisterInsuranceAndOffsetAsync_WhenInsuredAmountBelowPolicy_ShouldFail()
    {

        var dto = new CreateEnvironmentalInsuranceOffsetDto(
            InsuranceCarrierName: "Seguros Atlas",
            PolicyNumber: "POL-LOW-001",
            CoverageType: EnvironmentalCoverageType.ResponsabilidadAmbientalSCT,
            InsuredAmount: 2000000.0m, 
            DeductibleAmount: 50000.0m,
            ValidFromUtc: DateTime.UtcNow,
            ValidToUtc: DateTime.UtcNow.AddYears(1),
            CarbonCreditsPurchasedTons: 50.0m,
            CarbonOffsetProjectName: "Proyecto Oaxaca Eólico",
            CarbonOffsetCertificateUrl: "https://url.com/cert.pdf",
            AnnualPremiumAmount: 30000.0m
        );

        var result = await _service.CreateInsuranceAndOffsetAsync(2, dto, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("es menor a la requerida por política");
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_ShouldAggregateMetricsCorrectly()
    {

        var v1 = new VehicleEnvironmentalVerification
        {
            CompanyId = 1,
            VehicleId = 1,
            EconomicNumber = "T-101",
            VerificationCertificateFolio = "VER-01",
            VerificationPeriod = "2026-1",
            HologramType = EnvironmentalHologramType.DobleCero_00,
            VerificationCenterName = "Centro 01",
            LocationState = "NL",
            LocationMunicipality = "Monterrey",
            TestDateUtc = DateTime.UtcNow,
            ValidFromUtc = DateTime.UtcNow,
            ValidToUtc = DateTime.UtcNow.AddDays(180),
            SmokeAbsorptionCoefficientK = 0.50m,
            SmokeOpacityPercentage = 15.0m,
            Status = VerificationInspectionStatus.Aprobado,
            ApprovedByTechnician = "Tec 1"
        };
        _dbContext.VehicleEnvironmentalVerifications.Add(v1);

        var trip = new TripCarbonFootprintEmission
        {
            CompanyId = 1,
            TripFolio = "TRIP-01",
            VehicleId = 1,
            EconomicNumber = "T-101",
            OriginLocation = "MTY",
            DestinationLocation = "QRO",
            DistanceKm = 700.0m,
            CargoWeightTons = 20.0m,
            TonKilometers = 14000.0m,
            DieselConsumedLiters = 280.0m,
            EmissionFactorKgCo2ePerLiter = 2.68m,
            TotalCo2eEmissionsKg = 750.40m,
            CarbonIntensityGramsCo2ePerTonKm = 53.60m,
            CalculationDateUtc = DateTime.UtcNow
        };
        _dbContext.TripCarbonFootprintEmissions.Add(trip);

        var offset = new EnvironmentalInsuranceAndCarbonOffset
        {
            CompanyId = 1,
            PolicyFolio = "POL-01",
            InsuranceCarrierName = "Chubb",
            PolicyNumber = "POL-001",
            CoverageType = EnvironmentalCoverageType.ResponsabilidadAmbientalSCT,
            InsuredAmount = 5000000.0m,
            ValidFromUtc = DateTime.UtcNow,
            ValidToUtc = DateTime.UtcNow.AddYears(1),
            CarbonCreditsPurchasedTons = 100.0m,
            Status = "Vigente"
        };
        _dbContext.EnvironmentalInsuranceAndCarbonOffsets.Add(offset);

        await _dbContext.SaveChangesAsync();

        var result = await _service.GetDashboardSummaryAsync(1, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalVerifications.Should().Be(1);
        result.Value.ActiveValidVerifications.Should().Be(1);
        result.Value.DoubleZeroHologramCount.Should().Be(1);
        result.Value.TotalFleetCo2eEmissionsTons.Should().Be(0.75m); 
        result.Value.TotalCarbonCreditsOffsetTons.Should().Be(100.0m);
    }
}
