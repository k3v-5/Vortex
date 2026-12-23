using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class TireLifecycleTelemetryTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly TestTenantContext _tenantContext;
    private readonly TireLifecycleTelemetryService _service;

    public TireLifecycleTelemetryTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TireLifecycleTestDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new TestTenantContext { CurrentCompanyId = 1, CurrentUser = "TEST_USER" };
        _dbContext = new VortexDbContext(options, _tenantContext);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTireLifecycleTelemetryPolicy>();
        services.AddTransient<StrictProfileTireLifecycleTelemetryPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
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
    public async Task CreateAxleSchemePosition_ValidData_ReturnsSuccess()
    {
        var dto = new CreateTireAxleSchemePositionDto(
            "TRACTO_6X4",
            1,
            "E1-DI",
            "Eje 1 Dirección Izquierda",
            "DIRECCION",
            "IZQUIERDA",
            "SENCILLA",
            1);

        var result = await _service.CreateAxleSchemePositionAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.PositionCode.Should().Be("E1-DI");
        result.Value.AxleFunction.Should().Be("DIRECCION");

        var stored = await _dbContext.TireAxleSchemePositions.FirstOrDefaultAsync(x => x.PositionCode == "E1-DI");
        stored.Should().NotBeNull();
        stored!.PositionName.Should().Be("Eje 1 Dirección Izquierda");
    }

    [Fact]
    public async Task CreateAxleSchemePosition_DuplicatePositionCode_ReturnsFailure()
    {
        var dto = new CreateTireAxleSchemePositionDto(
            "TRACTO_6X4",
            1,
            "E1-DD",
            "Eje 1 Dirección Derecha",
            "DIRECCION",
            "DERECHA",
            "SENCILLA",
            2);

        await _service.CreateAxleSchemePositionAsync(dto);
        var duplicateResult = await _service.CreateAxleSchemePositionAsync(dto);

        duplicateResult.IsSuccess.Should().BeFalse();
        duplicateResult.Error.Should().Contain("ya está registrada");
    }

    [Fact]
    public async Task CreateModelDesign_ValidData_ReturnsSuccess()
    {
        var dto = new CreateTireModelDesignDto(
            "Michelin",
            "X-MULTI-D",
            "X Multi D Tracción",
            "295/75R22.5",
            "TRACCION",
            "LARGA_DISTANCIA",
            22.0m,
            105.0m,
            144,
            "L",
            200000);

        var result = await _service.CreateModelDesignAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.ModelCode.Should().Be("X-MULTI-D");
        result.Value.OriginalTreadDepthMm.Should().Be(22.0m);
    }

    [Fact]
    public async Task CreateModelDesign_InvalidTreadDepth_ReturnsValidationError()
    {
        var dto = new CreateTireModelDesignDto(
            "Bridgestone",
            "M726EL",
            "M726 EL",
            "11R22.5",
            "TRACCION",
            "REGIONAL",
            -5.0m,
            105.0m,
            144,
            "L",
            180000);

        var result = await _service.CreateModelDesignAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("profundidad original debe ser mayor a cero");
    }

    [Fact]
    public async Task CreateTireSpecification_GeneratesDigitalSealAndSetsZeroKm()
    {
        var dto = new CreateTireSpecificationDto(
            "LL-2026-001",
            "SER-99412",
            "1DOT B99R 1224",
            1,
            "Goodyear",
            "G622-RSD",
            "295/75R22.5",
            "ALUMINIO_22.5",
            8500.00m,
            "NUEVA",
            21.5m);

        var result = await _service.CreateTireSpecificationAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.TireCode.Should().Be("LL-2026-001");
        result.Value.TotalAccumulatedKm.Should().Be(0);
        result.Value.CostPerKm.Should().Be(0.0m);
        result.Value.IsCurrentlyMounted.Should().BeFalse();
        result.Value.SelloDigitalSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task MountTire_DefaultPolicy_SteerWithVirginTire_Succeeds()
    {
        var specDto = new CreateTireSpecificationDto(
            "LL-STEER-01",
            "SER-001",
            "1DOT B99R 0124",
            1,
            "Michelin",
            "X-LINE-ENERGY-Z",
            "295/75R22.5",
            "ALUMINIO_22.5",
            9200.00m,
            "NUEVA",
            16.0m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-STEER-01",
            "TR-8812",
            "E1-DI",
            150000,
            15.5m,
            105.0m,
            "JUAN_MECANICO",
            true);

        var result = await _service.MountTireAsync(mountDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsCurrentlyMounted.Should().BeTrue();
        result.Value.CurrentUnitPlate.Should().Be("TR-8812");
        result.Value.CurrentPositionCode.Should().Be("E1-DI");
    }

    [Fact]
    public async Task MountTire_DefaultPolicy_SteerWithRetreadedTire_FailsRegulationNom068()
    {
        var specDto = new CreateTireSpecificationDto(
            "LL-RETREAD-01",
            "SER-002",
            "1DOT B99R 0224",
            1,
            "Bandag",
            "BDR-AS",
            "295/75R22.5",
            "ACERO_22.5",
            3200.00m,
            "RENOVADA_1",
            18.0m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-RETREAD-01",
            "TR-8812",
            "E1-DI",
            150000,
            17.5m,
            105.0m,
            "JUAN_MECANICO",
            true);

        var result = await _service.MountTireAsync(mountDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Prohibido estrictamente montar neumáticos renovados en eje direccional");
    }

    [Fact]
    public async Task MountTire_DefaultPolicy_SteerBelowMinimum3Mm_FailsNom068()
    {
        var specDto = new CreateTireSpecificationDto(
            "LL-WORN-01",
            "SER-003",
            "1DOT B99R 0324",
            1,
            "Goodyear",
            "MARATHON-LHS",
            "295/75R22.5",
            "ALUMINIO_22.5",
            8500.00m,
            "NUEVA",
            2.5m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-WORN-01",
            "TR-8812",
            "E1-DD",
            150000,
            2.5m,
            105.0m,
            "JUAN_MECANICO",
            true);

        var result = await _service.MountTireAsync(mountDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("inferior al mínimo direccional requerido (3.0 mm)");
    }

    [Fact]
    public async Task MountTire_StrictProfilePolicy_RequiresMinimum4MmOnSteer()
    {
        _tenantContext.CurrentCompanyId = 2;

        var specDto = new CreateTireSpecificationDto(
            "LL-VTXSEC-01",
            "SER-004",
            "1DOT B99R 0424",
            1,
            "Michelin",
            "X-LINE-Z",
            "295/75R22.5",
            "ALUMINIO_22.5",
            9500.00m,
            "NUEVA",
            3.5m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-VTXSEC-01",
            "EXP-9901",
            "E1-DI",
            120000,
            3.5m,
            105.0m,
            "CARLOS_LLANTERO",
            true);

        var result = await _service.MountTireAsync(mountDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ERROR_VTXSEC_PROFUNDIDAD");
        result.Error.Should().Contain("4.0 mm");
    }

    [Fact]
    public async Task MountTire_StrictProfilePolicy_CtpatInspectionRequired_BlocksMounting()
    {
        _tenantContext.CurrentCompanyId = 2;

        var specDto = new CreateTireSpecificationDto(
            "LL-VTXSEC-02",
            "SER-005",
            "1DOT B99R 0524",
            1,
            "Michelin",
            "X-LINE-Z",
            "295/75R22.5",
            "ALUMINIO_22.5",
            9500.00m,
            "NUEVA",
            16.0m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-VTXSEC-02",
            "EXP-9901",
            "E1-DI",
            120000,
            16.0m,
            105.0m,
            "CARLOS_LLANTERO",
            false);

        var result = await _service.MountTireAsync(mountDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ERROR_VTXSEC_SEGURIDAD_CAVIDAD");
    }

    [Fact]
    public async Task MountTire_StrictProfilePolicy_PressureVarianceOver5Psi_FailsStrictTolerance()
    {
        _tenantContext.CurrentCompanyId = 2;

        var specDto = new CreateTireSpecificationDto(
            "LL-VTXSEC-03",
            "SER-006",
            "1DOT B99R 0624",
            1,
            "Continental",
            "HDL2-ECO-PLUS",
            "295/75R22.5",
            "ALUMINIO_22.5",
            9100.00m,
            "NUEVA",
            21.0m);
        await _service.CreateTireSpecificationAsync(specDto);

        var mountDto = new MountTireRequestDto(
            "LL-VTXSEC-03",
            "EXP-9901",
            "E2-TIE",
            120000,
            21.0m,
            96.0m,
            "CARLOS_LLANTERO",
            true);

        var result = await _service.MountTireAsync(mountDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ERROR_PRESION_ESTRICTA");
    }
}
