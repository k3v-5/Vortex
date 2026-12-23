using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Features.TireLifecycle.Services;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class TireLifecyclePhase193Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    private readonly Mock<ITenantContext> _mockTenantContext;
    private readonly ITireLifecycleService _service;
    private readonly DefaultTireLifecyclePolicy _defaultPolicy;
    private readonly StrictProfileTireLifecyclePolicy _specializedPolicy;

    public TireLifecyclePhase193Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TireLifecycleDb_{Guid.NewGuid()}")
            .Options;

        _mockTenantContext = new Mock<ITenantContext>();

        _mockTenantContext.Setup(c => c.CurrentCompanyId).Returns(0);

        _dbContext = new VortexDbContext(options, _mockTenantContext.Object);

        _defaultPolicy = new DefaultTireLifecyclePolicy();
        _specializedPolicy = new StrictProfileTireLifecyclePolicy();

        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        _mockPolicyProvider.Setup(p => p.GetPolicy<ITireLifecyclePolicy>(It.Is<int>(c => c == 2)))
            .Returns(_specializedPolicy);
        _mockPolicyProvider.Setup(p => p.GetPolicy<ITireLifecyclePolicy>(It.Is<int>(c => c != 2)))
            .Returns(_defaultPolicy);

        var logger = NullLogger<TireLifecycleService>.Instance;

        _service = new TireLifecycleService(
            _dbContext,
            _mockPolicyProvider.Object,
            _mockTenantContext.Object,
            logger,
            new CreateTireMasterValidator(),
            new MountTireValidator(),
            new UnmountTireValidator(),
            new RecordTireLifecycleInspectionValidator(),
            new CreateRetreadOrderValidator(),
            new ReceiveRetreadOrderValidator(),
            new ScrapTireValidator()
        );
    }

    [Fact]
    public async Task CreateTire_ShouldSucceed_AndInitializeInAlmacenWithFullDepth()
    {
        var req = new CreateTireMasterRequest(
            EconomicNumber: "LL-1001",
            SerialNumber: "SR-8839210",
            DotCode: "2524",
            BrandId: 1,
            BrandName: "MICHELIN",
            ModelId: 1,
            ModelName: "X MULTI D",
            SizeId: 1,
            SizeName: "295/75R22.5",
            TireType: "ORIGINAL",
            TreadPatternType: "TRACCION",
            OriginalTreadDepthMm: 19.5m,
            CurrentPressurePsi: 115.0m,
            WarehouseId: 1,
            WarehouseName: "ALMACEN MATRIZ",
            TotalCost: 9500.00m
        );

        var result = await _service.CreateTireAsync(req);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.EconomicNumber.Should().Be("LL-1001");
        result.Value.Status.Should().Be("ALMACEN");
        result.Value.CurrentTreadDepthMm.Should().Be(19.5m);
        result.Value.Folio.Should().StartWith("TIR-");
    }

    [Fact]
    public async Task MountTire_OnSteerAxle_WhenRetreaded_ShouldFail_DueToNom012Restriction()
    {
        var tire = new TireMaster
        {
            EconomicNumber = "LL-RENOV-01",
            SerialNumber = "SR-9991",
            Status = "ALMACEN",
            RetreadCount = 1,
            TireType = "RENOVADO_R1",
            CurrentTreadDepthMm = 16.0m,
            CompanyId = 1
        };
        _dbContext.TireMasters.Add(tire);
        await _dbContext.SaveChangesAsync();

        var mountReq = new MountTireRequest(
            TireId: tire.Id,
            UnitId: 50,
            UnitEconomicNumber: "T-201",
            PositionCode: "1DI",
            AxleNumber: 1, 
            IsDualPosition: false,
            DualMateTireId: null,
            DualMateEconomicNumber: string.Empty,
            MountOdometerKm: 120000m,
            MountTreadDepthMm: 16.0m
        );

        var result = await _service.MountTireAsync(mountReq);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("NOM-012/SCT");
    }

    [Fact]
    public async Task MountTire_DualPairing_ExceedingVarianceLimit_ShouldFail_DueToPolicy()
    {

        var tire1 = new TireMaster
        {
            EconomicNumber = "LL-DUAL-01",
            SerialNumber = "SR-111",
            Status = "ALMACEN",
            CurrentTreadDepthMm = 18.0m,
            CompanyId = 1
        };

        var tire2 = new TireMaster
        {
            EconomicNumber = "LL-DUAL-02",
            SerialNumber = "SR-222",
            Status = "MONTADA",
            CurrentTreadDepthMm = 12.0m,
            CompanyId = 1
        };
        _dbContext.TireMasters.AddRange(tire1, tire2);
        await _dbContext.SaveChangesAsync();

        var mountReq = new MountTireRequest(
            TireId: tire1.Id,
            UnitId: 50,
            UnitEconomicNumber: "T-201",
            PositionCode: "2EII",
            AxleNumber: 2,
            IsDualPosition: true,
            DualMateTireId: tire2.Id,
            DualMateEconomicNumber: tire2.EconomicNumber,
            MountOdometerKm: 120000m,
            MountTreadDepthMm: 18.0m
        );

        var result = await _service.MountTireAsync(mountReq);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el máximo permitido");
    }

    [Fact]
    public async Task MountTire_DualPairing_WithinVarianceLimit_ShouldSucceed_AndChangeStatusToMontada()
    {
        var tire1 = new TireMaster
        {
            EconomicNumber = "LL-OK-01",
            SerialNumber = "SR-333",
            Status = "ALMACEN",
            CurrentTreadDepthMm = 15.0m,
            CompanyId = 1
        };
        var tire2 = new TireMaster
        {
            EconomicNumber = "LL-OK-02",
            SerialNumber = "SR-444",
            Status = "MONTADA",
            CurrentTreadDepthMm = 14.0m, 
            CompanyId = 1
        };
        _dbContext.TireMasters.AddRange(tire1, tire2);
        await _dbContext.SaveChangesAsync();

        var mountReq = new MountTireRequest(
            TireId: tire1.Id,
            UnitId: 50,
            UnitEconomicNumber: "T-201",
            PositionCode: "2EID",
            AxleNumber: 2,
            IsDualPosition: true,
            DualMateTireId: tire2.Id,
            DualMateEconomicNumber: tire2.EconomicNumber,
            MountOdometerKm: 120000m,
            MountTreadDepthMm: 15.0m
        );

        var result = await _service.MountTireAsync(mountReq);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsCurrentlyMounted.Should().BeTrue();

        var updatedTire = await _dbContext.TireMasters.FindAsync(tire1.Id);
        updatedTire!.Status.Should().Be("MONTADA");
        updatedTire.CurrentUnitId.Should().Be(50);
        updatedTire.CurrentPosition.Should().Be("2EID");
    }

    [Fact]
    public async Task UnmountTire_ShouldCalculateRunKilometers_AndAccumulateKmAndCpk()
    {
        var tire = new TireMaster
        {
            EconomicNumber = "LL-UNMOUNT-01",
            SerialNumber = "SR-555",
            Status = "MONTADA",
            CurrentTreadDepthMm = 16.0m,
            AccumulatedKilometers = 10000m,
            TotalCost = 8000.0m,
            CompanyId = 1
        };
        _dbContext.TireMasters.Add(tire);
        await _dbContext.SaveChangesAsync();

        var mount = new TireAssignmentMount
        {
            TireId = tire.Id,
            TireEconomicNumber = tire.EconomicNumber,
            UnitId = 50,
            UnitEconomicNumber = "T-201",
            PositionCode = "2EII",
            MountOdometerKm = 100000m,
            MountTreadDepthMm = 16.0m,
            IsCurrentlyMounted = true,
            CompanyId = 1
        };
        _dbContext.TireAssignmentMounts.Add(mount);
        await _dbContext.SaveChangesAsync();

        var unmountReq = new UnmountTireRequest(
            MountId: mount.Id,
            UnmountOdometerKm: 140000m, 
            UnmountTreadDepthMm: 8.5m,
            UnmountReason: "ROTACION_PREVENTIVA",
            TargetWarehouseId: 1,
            TargetWarehouseName: "ALMACEN CENTRAL"
        );

        var result = await _service.UnmountTireAsync(unmountReq);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsCurrentlyMounted.Should().BeFalse();

        var updatedTire = await _dbContext.TireMasters.FindAsync(tire.Id);
        updatedTire!.Status.Should().Be("ALMACEN");
        updatedTire.AccumulatedKilometers.Should().Be(50000m); 
        updatedTire.CurrentTreadDepthMm.Should().Be(8.5m);
        updatedTire.CostPerKilometer.Should().Be(0.16m); 
    }

    [Fact]
    public async Task RecordInspection_ShouldCalculateAverageDepth_AndAssignCorrectWearStatusColor()
    {
        var tire = new TireMaster
        {
            EconomicNumber = "LL-INSP-01",
            SerialNumber = "SR-777",
            Status = "MONTADA",
            CurrentTreadDepthMm = 10.0m,
            CompanyId = 1
        };
        _dbContext.TireMasters.Add(tire);
        await _dbContext.SaveChangesAsync();

        var inspReq = new RecordTireLifecycleInspectionRequest(
            TireId: tire.Id,
            UnitId: 50,
            UnitEconomicNumber: "T-201",
            PositionCode: "1DD",
            PressurePsi: 105.0m,
            DepthInternalMm: 2.5m,
            DepthCenterMm: 2.5m,
            DepthExternalMm: 2.5m,
            HasDamage: false,
            DamageTypeId: null,
            DamageNotes: string.Empty,
            InspectorName: "JUAN_MECANICO"
        );

        var result = await _service.CreateInspectionAsync(inspReq);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AverageDepthMm.Should().Be(2.5m);
        result.Value.WearStatus.Should().Be("ROJO_RETIRO_INMEDIATO");

        var updatedTire = await _dbContext.TireMasters.FindAsync(tire.Id);
        updatedTire!.CurrentTreadDepthMm.Should().Be(2.5m);
        updatedTire.CurrentPressurePsi.Should().Be(105.0m);
    }

    [Fact]
    public async Task CreateRetreadOrder_WhenMaxRetreadCyclesExceeded_ShouldFail_DueToPolicy()
    {

        var tire = new TireMaster
        {
            EconomicNumber = "LL-MAXRET-01",
            SerialNumber = "SR-888",
            Status = "ALMACEN",
            RetreadCount = 2, 
            CompanyId = 1
        };
        _dbContext.TireMasters.Add(tire);
        await _dbContext.SaveChangesAsync();

        var retreadReq = new CreateRetreadOrderRequest(
            TireId: tire.Id,
            CascoQualityRating: "BUENO",
            RetreadProviderId: 10,
            RetreadProviderName: "BANDAG MONTERREY",
            RetreadTreadPattern: "BDR-AS",
            EstimatedCost: 3200.00m,
            WarrantyMonths: 12,
            Notes: "Intento de tercer renovado"
        );

        var result = await _service.CreateRetreadOrderAsync(retreadReq);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("límite máximo");
    }

    [Fact]
    public async Task ReceiveRetreadOrder_ShouldIncrementRetreadCount_AndRestoreTreadDepth()
    {
        var tire = new TireMaster
        {
            EconomicNumber = "LL-RECEIVE-01",
            SerialNumber = "SR-999",
            Status = "EN_RENOVADO",
            RetreadCount = 0,
            CurrentTreadDepthMm = 3.5m,
            TotalCost = 6000.00m,
            CompanyId = 1
        };
        _dbContext.TireMasters.Add(tire);
        await _dbContext.SaveChangesAsync();

        var order = new TireProcessRetreadOrder
        {
            Folio = "RET-20261018-0001",
            TireId = tire.Id,
            TireEconomicNumber = tire.EconomicNumber,
            RetreadProviderId = 10,
            RetreadProviderName = "BANDAG",
            Status = "ENVIADA",
            EstimatedCost = 3500.00m,
            CompanyId = 1
        };
        _dbContext.TireProcessRetreadOrders.Add(order);
        await _dbContext.SaveChangesAsync();

        var receiveReq = new ReceiveRetreadOrderRequest(
            OrderId: order.Id,
            ActualCost: 3400.00m,
            AppliedDepthMm: 16.5m,
            Notes: "Banda nueva instalada correctamente"
        );

        var result = await _service.ReceiveRetreadOrderAsync(receiveReq);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("RECIBIDA");
        result.Value.ActualCost.Should().Be(3400.00m);

        var updatedTire = await _dbContext.TireMasters.FindAsync(tire.Id);
        updatedTire!.Status.Should().Be("ALMACEN");
        updatedTire.RetreadCount.Should().Be(1);
        updatedTire.TireType.Should().Be("RENOVADO_R1");
        updatedTire.CurrentTreadDepthMm.Should().Be(16.5m);
        updatedTire.TotalCost.Should().Be(9400.00m); 
    }
}
