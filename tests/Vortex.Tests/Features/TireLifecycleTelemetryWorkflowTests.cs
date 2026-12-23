using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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

public class TireLifecycleTelemetryWorkflowTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly TestTenantContext _tenantContext;
    private readonly TireLifecycleTelemetryService _service;

    public TireLifecycleTelemetryWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TireLifecycleWorkflowTestDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TestTenantContext { CurrentCompanyId = 1, CurrentUser = "TEST_USER" };
        _dbContext = new VortexDbContext(options, _tenantContext);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTireLifecycleTelemetryPolicy>();
        services.AddTransient<StrictProfileTireLifecycleTelemetryPolicy>();
        var serviceProvider = services.BuildServiceProvider();
        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);

        _service = new TireLifecycleTelemetryService(
            _dbContext,
            _tenantPolicyProvider,
            _tenantContext,
            new CreateTireAxleSchemePositionValidator(),
            new CreateTireModelDesignValidator(),
            new CreateTireSpecificationValidator(),
            new TireMountRequestValidator(),
            new TireDismountRequestValidator(),
            new CreateTireDamageDiagnosisValidator(),
            new CreateRoadsideEmergencyServiceValidator(),
            new CreateRetreadBatchItemValidator());
    }

    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "TEST_USER";
        public string CurrentCompanyRfc { get; set; } = "TEST800101AA1";
        public string CurrentCompanyName { get; set; } = "Transportes Test SA de CV";
        public bool IsSuperAdmin { get; set; } = false;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }

    [Fact]
    public async Task DismountTire_CalculatesAccumulatedKilometersAndRecalculatesCpk()
    {
        var specDto = new CreateTireSpecificationDto(
            "LL-DISMOUNT-01",
            "SER-007",
            "1DOT B99R 0724",
            1,
            "Michelin",
            "X-MULTI-D",
            "295/75R22.5",
            "ALUMINIO_22.5",
            8000.00m,
            "NUEVA",
            22.0m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-DISMOUNT-01",
            "TR-5544",
            "E2-TIE",
            100000,
            22.0m,
            105.0m,
            "JUAN_MECANICO",
            true);
        await _service.MountTireAsync(mountDto);

        var dismountDto = new DismountTireRequestDto(
            "LL-DISMOUNT-01",
            150000,
            14.5m,
            "ROTACION_PREVENTIVA",
            "ALMACEN",
            "JUAN_MECANICO");

        var result = await _service.DismountTireAsync(dismountDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsCurrentlyMounted.Should().BeFalse();
        result.Value.TotalAccumulatedKm.Should().Be(50000);
        result.Value.CostPerKm.Should().Be(0.1600m);
        result.Value.CurrentTreadDepthMm.Should().Be(14.5m);
        result.Value.ConditionStatus.Should().Be("ALMACEN");
    }

    [Fact]
    public void EvaluateRetreadEligibility_DefaultPolicy_RejectsIfExceedsMax3Retreads()
    {
        var policy = new DefaultTireLifecycleTelemetryPolicy();

        var verdict = policy.EvaluateRetreadEligibility(3, 4, "INSPECCION_NORMAL");
        verdict.Should().Contain("RECHAZADO");
        verdict.Should().Contain("límite máximo de 3 ciclos");

        var eligible = policy.EvaluateRetreadEligibility(1, 3, "INSPECCION_NORMAL");
        eligible.Should().Be("CASCO_APTO_RENOVADO");
    }

    [Fact]
    public void EvaluateRetreadEligibility_StrictProfilePolicy_RejectsIfMoreThanOneRetread()
    {
        var policy = new StrictProfileTireLifecycleTelemetryPolicy();

        var verdict = policy.EvaluateRetreadEligibility(1, 2, "APROBADO_SHEAROGRAPHY");
        verdict.Should().Contain("RECHAZADO_VTXSEC");
        verdict.Should().Contain("limita los cascos a un único ciclo");

        var nonShearography = policy.EvaluateRetreadEligibility(0, 2, "INSPECCION_VISUAL_SOLO");
        nonShearography.Should().Contain("RECHAZADO_VTXSEC");
        nonShearography.Should().Contain("ultrasonido o shearography");

        var eligible = policy.EvaluateRetreadEligibility(0, 2, "APROBADO_SHEAROGRAPHY");
        eligible.Should().Be("CASCO_APTO_RENOVADO_PREMIUM");
    }

    [Fact]
    public async Task CreateDamageDiagnosis_ScrapVerdict_UpdatesTireConditionToDesecho()
    {
        var specDto = new CreateTireSpecificationDto(
            "LL-SCRAP-01",
            "SER-008",
            "1DOT B99R 0824",
            1,
            "Bridgestone",
            "R268-ECOPIA",
            "295/75R22.5",
            "ALUMINIO_22.5",
            8200.00m,
            "NUEVA",
            18.0m);
        await _service.CreateTireSpecificationAsync(specDto);

        var diagDto = new CreateTireDamageDiagnosisDto(
            "LL-SCRAP-01",
            "TR-1200",
            "E2-TDE",
            "COSTADO_FLANCO",
            "CORTE_PROFUNDO_EXPONE_CUERDAS",
            "IMPACTO_SOLERA_METALICA_CARRETERA",
            12.5m,
            180000,
            "DESECHO_TOTAL",
            200.00m,
            "ING_PERITO_PEREZ",
            "ACTA-SCRAP-2026-99");

        var result = await _service.CreateDamageDiagnosisAsync(diagDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.DiagnosisFolio.Should().StartWith("DIAG-LL-");
        result.Value.TechnicalVerdict.Should().Be("DESECHO_TOTAL");

        var updatedTire = await _dbContext.TireTechnicalSpecifications.FirstOrDefaultAsync(x => x.TireCode == "LL-SCRAP-01");
        updatedTire!.ConditionStatus.Should().Be("DESECHO");
    }

    [Fact]
    public async Task CreateRoadsideEmergencyService_Success_GeneratesFolioAndSavesRecord()
    {
        var serviceDto = new CreateRoadsideEmergencyServiceDto(
            "LL-TALACHA-01",
            "TR-9900",
            "E3-TDE",
            "Carretera 57 km 180 Matehuala",
            "PARCHE_RADIAL_INTERNO",
            "Vulcanizadora y Auxilio 24h Los Primos",
            "FAC-88124",
            650.00m,
            245000,
            45.0m,
            105.0m,
            "LIC-FED-991244",
            "COORDINADOR_MONITOREO");

        var result = await _service.CreateRoadsideEmergencyServiceAsync(serviceDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.ServiceFolio.Should().StartWith("TAL-");
        result.Value.ServiceCost.Should().Be(650.00m);
        result.Value.SelloDigitalSha256.Should().NotBeNullOrWhiteSpace();

        var stored = await _dbContext.TireRoadsideEmergencyServices.FirstOrDefaultAsync(x => x.TireCode == "LL-TALACHA-01");
        stored.Should().NotBeNull();
        stored!.ServiceCost.Should().Be(650.00m);
    }

    [Fact]
    public async Task GetDashboardSummary_CalculatesAggregatedMetricsAccurately()
    {
        var tire1 = new TireTechnicalSpecification
        {
            CompanyId = 1,
            TireCode = "DASH-01",
            DotCode = "1DOT 01",
            Brand = "Michelin",
            Model = "X-MULTI",
            Size = "295/75R22.5",
            PurchaseCost = 9000m,
            InitialTreadDepthMm = 22m,
            CurrentTreadDepthMm = 18m,
            IsCurrentlyMounted = true,
            ConditionStatus = "NUEVA"
        };
        var tire2 = new TireTechnicalSpecification
        {
            CompanyId = 1,
            TireCode = "DASH-02",
            DotCode = "1DOT 02",
            Brand = "Bridgestone",
            Model = "M726",
            Size = "295/75R22.5",
            PurchaseCost = 8500m,
            InitialTreadDepthMm = 22m,
            CurrentTreadDepthMm = 2.5m,
            IsCurrentlyMounted = true,
            ConditionStatus = "NUEVA"
        };
        var tire3 = new TireTechnicalSpecification
        {
            CompanyId = 1,
            TireCode = "DASH-03",
            DotCode = "1DOT 03",
            Brand = "Goodyear",
            Model = "G622",
            Size = "295/75R22.5",
            PurchaseCost = 8000m,
            InitialTreadDepthMm = 22m,
            CurrentTreadDepthMm = 20m,
            IsCurrentlyMounted = false,
            ConditionStatus = "NUEVA"
        };
        _dbContext.TireTechnicalSpecifications.AddRange(tire1, tire2, tire3);

        var talacha = new TireRoadsideEmergencyService
        {
            CompanyId = 1,
            ServiceFolio = "TAL-DASH-01",
            TireCode = "DASH-02",
            UnitPlate = "TR-100",
            RepairType = "PARCHE",
            ServiceProviderName = "Vulcanizadora Express",
            ServiceCost = 750.00m,
            PressureBeforePsi = 60.0m,
            PressureAfterPsi = 105.0m,
            AuthorizedByUsername = "SUPERVISOR",
            ServiceDateUtc = DateTime.UtcNow
        };
        _dbContext.TireRoadsideEmergencyServices.Add(talacha);

        await _dbContext.SaveChangesAsync();

        var summaryResult = await _service.GetDashboardSummaryAsync();

        summaryResult.IsSuccess.Should().BeTrue();
        var summary = summaryResult.Value;
        summary.TotalTiresTracked.Should().Be(3);
        summary.TotalMounted.Should().Be(2);
        summary.TotalInInventory.Should().Be(1);
        summary.CriticalWearCount.Should().Be(1);
        summary.MonthlyTalachasCost.Should().Be(750.00m);
        summary.LowPressureCount.Should().Be(1);
    }
}
