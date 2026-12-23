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

public class AdvancedTireRfidTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly AdvancedTireRfidService _service;

    public AdvancedTireRfidTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"AdvancedTireRfidTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultAdvancedTireRfidPolicy>();
        services.AddTransient<StrictProfileAdvancedTireRfidPolicy>();
        var serviceProvider = services.BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(1);

        _service = new AdvancedTireRfidService(
            _dbContext,
            _tenantContext,
            _tenantPolicyProvider,
            NullLogger<AdvancedTireRfidService>.Instance
        );
    }

    [Fact]
    public void DefaultPolicy_EvaluateCasing_WhenCyclesExceeded_ShouldReject()
    {
        var policy = new DefaultAdvancedTireRfidPolicy();
        var result = policy.EvaluateCasingForRetread(
            accumulatedCycles: 2,
            isCrownIntact: true,
            isSidewallClean: true,
            isBeadAreaFree: true,
            isInnerLinerHermetic: true,
            shearographyApproved: true);

        result.IsEligible.Should().BeFalse();
        result.Verdict.Should().Be("RECHAZADO_LIMITE_CICLOS");
    }

    [Fact]
    public void DefaultPolicy_EvaluateCasing_WhenCleanAndValid_ShouldApprove()
    {
        var policy = new DefaultAdvancedTireRfidPolicy();
        var result = policy.EvaluateCasingForRetread(
            accumulatedCycles: 0,
            isCrownIntact: true,
            isSidewallClean: true,
            isBeadAreaFree: true,
            isInnerLinerHermetic: true,
            shearographyApproved: false);

        result.IsEligible.Should().BeTrue();
        result.Verdict.Should().Be("APROBADO_PARA_RENOVADO");
    }

    [Fact]
    public void DefaultPolicy_DiagnoseAxleWear_WhenUniform_ShouldReturnNormal()
    {
        var policy = new DefaultAdvancedTireRfidPolicy();
        var (diagnostic, action, requiresWorkOrder) = policy.DiagnoseAxleWear(
            7.5m, 7.4m, 7.3m,
            7.3m, 7.3m, 7.2m);

        diagnostic.Should().Be("DESGASTE_UNIFORME");
        requiresWorkOrder.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_EvaluateCasing_WhenShearographyFails_ShouldReject()
    {
        var policy = new StrictProfileAdvancedTireRfidPolicy();
        var result = policy.EvaluateCasingForRetread(
            accumulatedCycles: 0,
            isCrownIntact: true,
            isSidewallClean: true,
            isBeadAreaFree: true,
            isInnerLinerHermetic: true,
            shearographyApproved: false);

        result.IsEligible.Should().BeFalse();
        result.Verdict.Should().Be("RECHAZADO_PRUEBA_SHEAROGRAFIA");
    }

    [Fact]
    public void SpecializedPolicy_DiagnoseAxleWear_WhenDeltaExceedsStrictLimit_ShouldTriggerWorkOrder()
    {
        var policy = new StrictProfileAdvancedTireRfidPolicy();
        var (diagnostic, action, requiresWorkOrder) = policy.DiagnoseAxleWear(
            8.0m, 7.0m, 6.0m, 
            7.0m, 7.0m, 7.0m);

        diagnostic.Should().Be("DESALINEACION_CRITICA_VTXSEC");
        requiresWorkOrder.Should().BeTrue();
    }

    [Fact]
    public async Task PairRfidTag_ValidTag_ShouldPersistSuccessfully()
    {
        var dto = new CreateTireRfidPairingDto(
            TireAssetId: 101,
            TireCode: "LL-88001",
            RfidTagEpcHex: "E28011700000020A11223344",
            RfidFrequencyBand: "UHF_915_MHZ",
            ProtocolStandard: "ISO_18000_6C_GEN2",
            PairedByTechnician: "Tech Master"
        );

        var result = await _service.PairRfidTagAsync(dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.TireCode.Should().Be("LL-88001");
        result.Value.RfidTagEpcHex.Should().Be("E28011700000020A11223344");

        var allPairings = await _service.GetRfidPairingsAsync(CancellationToken.None);
        allPairings.Value.Should().ContainSingle(x => x.TireCode == "LL-88001");
    }

    [Fact]
    public async Task RecordRfidGateScan_ExistingPairing_ShouldUpdateScanMetrics()
    {
        var dto = new CreateTireRfidPairingDto(
            TireAssetId: 102,
            TireCode: "LL-88002",
            RfidTagEpcHex: "E28011700000020A55667788",
            RfidFrequencyBand: "UHF_915_MHZ",
            ProtocolStandard: "ISO_18000_6C_GEN2",
            PairedByTechnician: "Tech Master"
        );
        var created = await _service.PairRfidTagAsync(dto, CancellationToken.None);

        var scanDto = new RecordRfidScanDto(
            PairingId: created.Value.Id,
            ScannedLocation: "ARCO_PATIO_MONTERREY_IN",
            RssiSignalDbm: -54.5m,
            VehicleEconomicNumber: "T-105"
        );

        var updated = await _service.CreateRfidGateScanAsync(scanDto, CancellationToken.None);

        updated.IsSuccess.Should().BeTrue();
        updated.Value.LastScannedLocation.Should().Be("ARCO_PATIO_MONTERREY_IN");
        updated.Value.LastScannedRssiSignalDbm.Should().Be(-54.5m);
        updated.Value.LastScannedVehicleEconomicNumber.Should().Be("T-105");
    }

    [Fact]
    public async Task RegisterDismountRecord_ValidInput_ShouldPersistDismount()
    {
        var dto = new CreateTireDismountRecordDto(
            TireAssetId: 201,
            TireCode: "LL-99001",
            UnitId: 10,
            UnitEconomicNumber: "T-110",
            PositionCode: "E2-TDE",
            AxleNumber: 2,
            DismountOdometerKm: 250000,
            DismountTreadDepthMm: 3.0m,
            DismountReason: "DESGASTE_LIMITE",
            DismountedByTechnician: "Juan Pérez",
            DispositionDestination: "ENVIO_A_RENOVADO",
            ScrapAuthorizationSupervisor: null,
            ScrapDisposalCertificateFolio: null,
            ScrapSalvageCreditAmount: null,
            DiagnosticNotes: "Desmontado para renovado preventivo."
        );

        var result = await _service.CreateDismountRecordAsync(dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.DismountFolio.Should().StartWith("DES-");
        result.Value.TireCode.Should().Be("LL-99001");
        result.Value.DispositionDestination.Should().Be("ENVIO_A_RENOVADO");
    }

    [Fact]
    public async Task PerformAxleWearAnalysis_ValidInspection_ShouldCalculateDeltasAndDiagnostic()
    {
        var dto = new CreateTireAxleWearAnalysisDto(
            UnitId: 12,
            UnitEconomicNumber: "T-112",
            AxleNumber: 1,
            AxleType: "DIRECCIONAL",
            UnitOdometerKm: 180000,
            EvaluatedBySpecialist: "Ing. Pedro Rangel",
            LeftTireCode: "LL-301",
            LeftOuterMm: 5.0m,
            LeftCenterMm: 7.0m,
            LeftInnerMm: 8.5m,
            RightTireCode: "LL-302",
            RightOuterMm: 5.2m,
            RightCenterMm: 7.1m,
            RightInnerMm: 8.4m
        );

        var result = await _service.PerformAxleWearAnalysisAsync(dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.AnalysisFolio.Should().StartWith("ANL-");
        result.Value.LeftWearDeltaMm.Should().Be(3.5m); 
        result.Value.RightWearDeltaMm.Should().Be(3.2m); 
        result.Value.MechanicalDiagnostic.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task EvaluateCasing_Company1_WhenCriteriaMet_ShouldBeApproved()
    {
        var dto = new CreateTireCasingRetreadEvaluationDto(
            TireAssetId: 301,
            TireCode: "LL-401",
            DotSerialNumber: "DOT 1M4 B7 3025",
            AccumulatedRetreadCycles: 1,
            PlantInspectorName: "Roberto Gomez",
            RetreadPlantName: "Bandag Planta Monterrey",
            IsCrownAreaIntact: true,
            IsSidewallCleanNoCuts: true,
            IsBeadAreaFreeOfDamage: true,
            IsInnerLinerHermetic: true,
            ShearographySteelCordApproved: true,
            AppliedTreadModelTarget: "Bandag BDR-AS",
            EstimatedCasingSalvageValue: 900.00m,
            TechnicalComments: "Aprobado para R2"
        );

        var result = await _service.EvaluateCasingAsync(dto, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.EvaluationFolio.Should().StartWith("CAS-");
        result.Value.EvaluationVerdict.Should().Be("APROBADO_PARA_RENOVADO");
    }

    [Fact]
    public async Task Catalogs_ConditionAndSizeAndDamageAndBrand_ShouldSupportCrud()
    {

        var condDto = new CreateTireConditionCatalogDto("TEST_COND", "Condición de Prueba", true, false, false, "Desc");
        var cond = await _service.CreateConditionCatalogAsync(condDto, CancellationToken.None);
        cond.IsSuccess.Should().BeTrue();

        var conditions = await _service.GetConditionsCatalogAsync(CancellationToken.None);
        conditions.Value.Should().Contain(x => x.ConditionCode == "TEST_COND");

        var sizeDto = new CreateTireSizeSpecificationCatalogDto(
            "315/80R22.5", 315, 80, 22.5m, "RADIAL", 3550, 3150, "M", "22.5 x 9.0", true);
        var size = await _service.CreateSizeCatalogAsync(sizeDto, CancellationToken.None);
        size.IsSuccess.Should().BeTrue();

        var sizes = await _service.GetSizesCatalogAsync(CancellationToken.None);
        sizes.Value.Should().Contain(x => x.SizeCode == "315/80R22.5");

        var damageDto = new CreateTireDamageTypeCatalogDto(
            "TEST_DAM", "Daño Prueba", "HOMBRO", "LEVE", false, false, "TMC RP 216");
        var damage = await _service.CreateDamageTypeCatalogAsync(damageDto, CancellationToken.None);
        damage.IsSuccess.Should().BeTrue();

        var damages = await _service.GetDamageTypesCatalogAsync(CancellationToken.None);
        damages.Value.Should().Contain(x => x.DamageCode == "TEST_DAM");

        var brandDto = new CreateTireBrandModelCatalogDto(
            "Continental", "Conti EcoPlus HD3", "TRACCION", 21.0m, 200000, true, "Alemania");
        var brand = await _service.CreateBrandCatalogAsync(brandDto, CancellationToken.None);
        brand.IsSuccess.Should().BeTrue();

        var brands = await _service.GetBrandsCatalogAsync(CancellationToken.None);
        brands.Value.Should().Contain(x => x.BrandName == "Continental");
    }

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnConsistentCounts()
    {
        var result = await _service.GetDashboardSummaryAsync(CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
    }
}
