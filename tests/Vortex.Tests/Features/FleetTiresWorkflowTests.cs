using System;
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

public class FleetTiresWorkflowTests : IDisposable
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly FleetTireService _service;

    public FleetTiresWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FleetTiresWorkflowTests_{Guid.NewGuid()}")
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
    public async Task CreateRetreadOrder_ValidatesEligibility_RejectsWhenMaxCyclesExceeded()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1007",
            SerialNumber = "BANDAG-333",
            DotCode = "1520",
            RetreadLifeCount = 2,
            Status = FleetTireStatus.EN_ALMACEN,
            CreatedAtUtc = DateTime.UtcNow.AddYears(-3)
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var retreadPayload = new CreateRetreadOrderPayload(
            TireId: tire.Id,
            VendorProviderId: 101,
            VendorProviderName: "Bandag Renovados SA",
            CasingTrackingToken: "CSG-8899",
            RepairType: "RENOVADO_COMPLETO_BANDA",
            TreadPatternModel: "BDR-W",
            RetreadCostMxn: 3200m,
            WarrantyMonths: 12,
            Remarks: "Tercer renovado intentado"
        );

        var result = await _service.CreateRetreadOrderAsync(retreadPayload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Límite máximo de ciclos alcanzado");
    }

    [Fact]
    public async Task ReceiveRetreadOrder_WhenPassed_IncrementsCycleAndSetsRenovada()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1008",
            SerialNumber = "GALGO-444",
            DotCode = "2022",
            RetreadLifeCount = 0,
            CurrentTreadDepthMm = 4.0m,
            Status = FleetTireStatus.EN_RENOVADO,
            CreatedAtUtc = DateTime.UtcNow.AddYears(-2)
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var order = new FleetTireRetreadOrder
        {
            CompanyId = 1,
            RetreadFolio = "REN-2026-0001",
            TireId = tire.Id,
            TireCode = tire.TireCode,
            VendorProviderId = 102,
            VendorProviderName = "Galgo Preq",
            CasingTrackingToken = "CSG-5566",
            Status = "EN_PROCESO"
        };
        await _dbContext.FleetTireRetreadOrders.AddAsync(order);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ReceiveRetreadOrderAsync(order.Id, newTreadDepthMm: 18.5m, passedInspection: true, remarks: "Banda vulcanizada conforme");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("RECIBIDO_CONFORME");
        result.Value.NewTreadDepthMm.Should().Be(18.5m);

        var updatedTire = await _dbContext.FleetTireMasters.FindAsync(tire.Id);
        updatedTire!.RetreadLifeCount.Should().Be(1);
        updatedTire.Status.Should().Be(FleetTireStatus.RENOVADA);
        updatedTire.CurrentTreadDepthMm.Should().Be(18.5m);
        updatedTire.WarehouseLocation.Should().Be("ALMACEN_CENTRAL_LLANTAS");
    }

    [Fact]
    public async Task ReceiveRetreadOrder_WhenFailed_MarksScrap()
    {
        var tire = new FleetTireMaster
        {
            CompanyId = 1,
            TireCode = "LL-1009",
            SerialNumber = "MIC-555",
            DotCode = "1021",
            RetreadLifeCount = 1,
            Status = FleetTireStatus.EN_RENOVADO,
            CreatedAtUtc = DateTime.UtcNow.AddYears(-3)
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var order = new FleetTireRetreadOrder
        {
            CompanyId = 1,
            RetreadFolio = "REN-2026-0002",
            TireId = tire.Id,
            TireCode = tire.TireCode,
            VendorProviderId = 101,
            VendorProviderName = "Bandag",
            CasingTrackingToken = "CSG-9999",
            Status = "EN_PROCESO"
        };
        await _dbContext.FleetTireRetreadOrders.AddAsync(order);
        await _dbContext.SaveChangesAsync();

        var result = await _service.ReceiveRetreadOrderAsync(order.Id, newTreadDepthMm: 0, passedInspection: false, remarks: "Carcasa con cuerdas rotas no apta para vulcanizar");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("RECHAZADO_CASCO_FATIGADO");

        var updatedTire = await _dbContext.FleetTireMasters.FindAsync(tire.Id);
        updatedTire!.Status.Should().Be(FleetTireStatus.DESECHO);
        updatedTire.WarehouseLocation.Should().Be("PATIO_CONFINAMIENTO_DESECHO");
    }

    [Fact]
    public async Task MultiTenantPolicy_Company2_AppliesStricterSafetyThresholds()
    {
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(2);

        var tire = new FleetTireMaster
        {
            CompanyId = 2,
            TireCode = "LL-2001",
            SerialNumber = "MICH-VTXSEC",
            DotCode = "2224",
            CurrentTreadDepthMm = 4.8m,
            Status = FleetTireStatus.EN_UNIDAD,
            CurrentWheelPosition = "DI"
        };
        await _dbContext.FleetTireMasters.AddAsync(tire);
        await _dbContext.SaveChangesAsync();

        var inspectionPayload = new RegisterInspectionPayload(
            TireId: tire.Id,
            UnitId: 99,
            UnitEconomicNumber: "T-999",
            WheelPosition: "DI",
            UnitOdometerKm: 40000m,
            OuterTreadDepthMm: 4.8m,
            CenterTreadDepthMm: 4.8m,
            InnerTreadDepthMm: 4.8m,
            MeasuredPressurePsi: 115.0m,
            HasIrregularWear: false,
            HasSidewallCutOrBulge: false,
            DamageDescription: null,
            InspectorWorkerName: "Inspector Seguridad"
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
