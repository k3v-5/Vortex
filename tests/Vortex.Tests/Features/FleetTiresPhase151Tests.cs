using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Application.Features.FleetTires.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FleetTiresPhase151Tests : IDisposable
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly FleetTireService _service;

    public FleetTiresPhase151Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FleetTiresTests_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(1);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultTireLifecycleAndRetreadPolicy();
        var specializedPolicy = new StrictProfileTireLifecycleAndRetreadPolicy();

        _policyProviderMock
            .Setup(p => p.GetPolicy<ITireLifecycleAndRetreadPolicy>(1))
            .Returns(defaultPolicy);
        _policyProviderMock
            .Setup(p => p.GetPolicy<ITireLifecycleAndRetreadPolicy>(2))
            .Returns(specializedPolicy);

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _service = new FleetTireService(
            _dbContext,
            _tenantContextMock.Object,
            _policyProviderMock.Object,
            new CreateOrUpdateTireValidator(),
            new AssignTireValidator(),
            new DismountTireValidator(),
            new RegisterInspectionValidator(),
            new CreateRetreadOrderValidator(),
            new RegisterScrapValidator(),
            NullLogger<FleetTireService>.Instance);
    }

    [Fact]
    public async Task CreateTire_WithValidPayload_CreatesSuccessfully()
    {
        var payload = new CreateOrUpdateTirePayload(
            TireCode: "LL-1001",
            SerialNumber: "MICH-987654",
            DotCode: "2423",
            Brand: "Michelin",
            Model: "X Multi Energy D",
            Size: "295/75R22.5",
            TireType: "RADIAL",
            RecommendedAxleType: "TRACCION",
            InitialTreadDepthMm: 22.0m,
            TargetPressurePsi: 110.0m,
            PurchaseCost: 9500.00m,
            WarehouseLocation: "ALMACEN_CENTRAL",
            Notes: "Lote nuevo de adquisición"
        );

        var result = await _service.CreateOrUpdateTireAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TireCode.Should().Be("LL-1001");
        result.Value.Status.Should().Be(FleetTireStatus.NUEVA.ToString());
        result.Value.CurrentTreadDepthMm.Should().Be(22.0m);
    }

    [Fact]
    public async Task MountTire_WhenTireInWarehouse_MountsOnUnitSuccessfully()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1002",
            SerialNumber = "BS-12345",
            DotCode = "1024",
            Brand = "Bridgestone",
            Model = "M726EL",
            CurrentTreadDepthMm = 20.0m,
            Status = FleetTireStatus.EN_ALMACEN,
            WarehouseLocation = "ALMACEN_CENTRAL"
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var mountPayload = new AssignTirePayload(
            TireId: tire.Id,
            UnitId: 50,
            UnitEconomicNumber: "T-501",
            UnitType: "TRACTOCAMION",
            WheelPosition: "T1EI",
            MountOdometerKm: 125000m,
            MountedByWorkerName: "Juan Mecánico"
        );

        var result = await _service.MountTireAsync(mountPayload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TireCode.Should().Be("LL-1002");
        result.Value.WheelPosition.Should().Be("T1EI");
        result.Value.IsActive.Should().BeTrue();

        var updatedTire = await _dbContext.FleetTireMasters.FindAsync(tire.Id);
        updatedTire!.Status.Should().Be(FleetTireStatus.EN_UNIDAD);
        updatedTire.CurrentUnitEconomicNumber.Should().Be("T-501");
        updatedTire.CurrentWheelPosition.Should().Be("T1EI");
    }

    [Fact]
    public async Task MountTire_WhenAlreadyMounted_FailsWithConflictError()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1003",
            SerialNumber = "GY-5555",
            DotCode = "1223",
            Brand = "Goodyear",
            Model = "Endurance LHD",
            Status = FleetTireStatus.EN_UNIDAD,
            CurrentUnitEconomicNumber = "T-100",
            CurrentWheelPosition = "DD"
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var mountPayload = new AssignTirePayload(
            TireId: tire.Id,
            UnitId: 55,
            UnitEconomicNumber: "T-200",
            UnitType: "TRACTOCAMION",
            WheelPosition: "DI",
            MountOdometerKm: 80000m,
            MountedByWorkerName: "Pedro Técnico"
        );

        var result = await _service.MountTireAsync(mountPayload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ya se encuentra montado");
    }

    [Fact]
    public async Task DismountTire_CalculatesDeltaOdometerAndUpdatesStatus()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1004",
            SerialNumber = "GY-7777",
            DotCode = "1523",
            Brand = "Goodyear",
            Status = FleetTireStatus.EN_UNIDAD,
            AccumulatedKm = 50000m,
            CurrentTreadDepthMm = 14.0m
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var assignment = new FleetTireAssignment
        {
            CompanyId = 1,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            UnitId = 10,
            UnitEconomicNumber = "T-300",
            WheelPosition = "T2EE",
            MountDateUtc = DateTime.UtcNow.AddMonths(-3),
            MountOdometerKm = 100000m,
            MountTreadDepthMm = 18.0m,
            IsActive = true
        };
        await _dbContext.FleetTireAssignments.AddAsync(assignment);
        await _dbContext.SaveChangesAsync();

        var dismountPayload = new DismountTirePayload(
            AssignmentId: assignment.Id,
            DismountOdometerKm: 130000m,
            DismountTreadDepthMm: 12.0m,
            DismountReason: "ROTACION_ALMACEN",
            NewWarehouseLocation: "ALMACEN_CENTRAL_RACK_B"
        );

        var result = await _service.DismountTireAsync(dismountPayload);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsActive.Should().BeFalse();
        result.Value.DismountOdometerKm.Should().Be(130000m);

        var updatedTire = await _dbContext.FleetTireMasters.FindAsync(tire.Id);
        updatedTire!.Status.Should().Be(FleetTireStatus.EN_ALMACEN);
        updatedTire.AccumulatedKm.Should().Be(80000m);
        updatedTire.CurrentTreadDepthMm.Should().Be(12.0m);
        updatedTire.WarehouseLocation.Should().Be("ALMACEN_CENTRAL_RACK_B");
    }

    [Fact]
    public async Task RegisterInspection_EvaluatesSemaphoreStatus_GreenOptimal()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1005",
            SerialNumber = "MICH-1111",
            DotCode = "2024",
            CurrentTreadDepthMm = 15.0m,
            Status = FleetTireStatus.EN_UNIDAD,
            CurrentWheelPosition = "T1EI"
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var inspectionPayload = new RegisterInspectionPayload(
            TireId: tire.Id,
            UnitId: 20,
            UnitEconomicNumber: "T-401",
            WheelPosition: "T1EI",
            UnitOdometerKm: 50000m,
            OuterTreadDepthMm: 12.0m,
            CenterTreadDepthMm: 12.5m,
            InnerTreadDepthMm: 12.0m,
            MeasuredPressurePsi: 105.0m,
            HasIrregularWear: false,
            HasSidewallCutOrBulge: false,
            DamageDescription: null,
            InspectorWorkerName: "Carlos Inspector"
        );

        var result = await _service.CreateInspectionAsync(inspectionPayload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.SemaphoreStatus.Should().Be(TireWearSemaphoreStatus.VERDE_OPTIMO.ToString());
        result.Value.ActionTaken.Should().Be("CONSERVAR_EN_RODADO");
    }

    [Fact]
    public async Task RegisterInspection_EvaluatesSemaphoreStatus_RedCritical_WhenBelowMinAllowed()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1006",
            SerialNumber = "MICH-2222",
            DotCode = "1823",
            CurrentTreadDepthMm = 3.5m,
            Status = FleetTireStatus.EN_UNIDAD,
            CurrentWheelPosition = "DI"
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var inspectionPayload = new RegisterInspectionPayload(
            TireId: tire.Id,
            UnitId: 20,
            UnitEconomicNumber: "T-401",
            WheelPosition: "DI",
            UnitOdometerKm: 90000m,
            OuterTreadDepthMm: 3.2m,
            CenterTreadDepthMm: 3.5m,
            InnerTreadDepthMm: 3.3m,
            MeasuredPressurePsi: 100.0m,
            HasIrregularWear: false,
            HasSidewallCutOrBulge: false,
            DamageDescription: "Desgaste avanzado bajo límite Físico-Mecánica",
            InspectorWorkerName: "Carlos Inspector"
        );

        var result = await _service.CreateInspectionAsync(inspectionPayload);

        result.IsSuccess.Should().BeTrue();
        result.Value!.SemaphoreStatus.Should().Be(TireWearSemaphoreStatus.ROJO_CAMBIO_URGENTE.ToString());
        result.Value.ActionTaken.Should().Be("PROGRAMAR_RETIRO_URGENTE");
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
