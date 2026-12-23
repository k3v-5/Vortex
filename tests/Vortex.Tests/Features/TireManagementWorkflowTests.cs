using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class TireManagementWorkflowTests
{
    private VortexDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TireManagementWorkflowDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private (TireManagementService Service, VortexDbContext Context) CreateService(int companyId = 1, ITireManagementPolicy? customPolicy = null)
    {
        var context = CreateInMemoryContext();

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(companyId);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        ITireManagementPolicy policy = customPolicy ?? new DefaultTireManagementPolicy();

        policyProviderMock
            .Setup(p => p.GetPolicy<ITireManagementPolicy>(It.IsAny<int>()))
            .Returns(policy);

        var service = new TireManagementService(context, tenantContextMock.Object, policyProviderMock.Object);
        return (service, context);
    }

    [Fact]
    public async Task CreateTireAsync_ShouldCreateTireInStockWithZeroRetreads()
    {
        var (service, context) = CreateService(1);
        var request = new CreateTireAssetRequest(
            TireCode: "LL-TEST-001",
            DotSerialNumber: "1DOT B99R 1225",
            Brand: "Michelin",
            Model: "X Line Energy D",
            SizeSpecification: "295/75R22.5",
            RecommendedAxleType: "TRACCION",
            PurchaseCost: 9800.00m,
            PurchaseDateUtc: DateTime.UtcNow,
            PurchaseInvoiceFolio: "FAC-9912",
            SupplierName: "Michelin Distribuidor",
            OriginalTreadDepthMm: 22.0m
        );

        var result = await service.CreateTireAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TireCode.Should().Be("LL-TEST-001");
        result.Value.Status.Should().Be("STOCK_ALMACEN");
        result.Value.RetreadCycleCount.Should().Be(0);
        result.Value.CurrentTreadDepthMm.Should().Be(22.0m);
    }

    [Fact]
    public async Task MountTireAsync_WhenViolatesPolicy_ShouldFail()
    {
        var (service, context) = CreateService(1);
        var tire = new VehicleTireAsset
        {
            Id = 10,
            CompanyId = 1,
            TireCode = "LL-RETREAD-01",
            DotSerialNumber = "DOT-TEST",
            Brand = "Bridgestone",
            Model = "R283A",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "DIRECCIONAL",
            Status = "STOCK_ALMACEN",
            OriginalTreadDepthMm = 18.0m,
            CurrentTreadDepthMm = 16.0m,
            RetreadCycleCount = 1
        };
        context.VehicleTireAssets.Add(tire);
        await context.SaveChangesAsync();

        var mountRequest = new MountTireRequest(
            TireAssetId: 10,
            UnitId: 1,
            UnitEconomicNumber: "TR-101",
            AxleNumber: 1,
            PositionCode: "E1-DI",
            AxleType: "DIRECCIONAL",
            MountOdometerKm: 120000,
            MountedByTechnician: "Juan Pérez"
        );

        var result = await service.MountTireAsync(mountRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Queda estrictamente prohibido montar neumáticos renovados en eje direccional");
    }

    [Fact]
    public async Task MountAndDismount_ShouldCalculateAccumulatedKmAndCpk()
    {
        var (service, context) = CreateService(1);
        var tire = new VehicleTireAsset
        {
            Id = 20,
            CompanyId = 1,
            TireCode = "LL-MOUNT-01",
            DotSerialNumber = "DOT-MOUNT",
            Brand = "Goodyear",
            Model = "Endurance LHD",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            PurchaseCost = 10000.00m,
            Status = "STOCK_ALMACEN",
            OriginalTreadDepthMm = 24.0m,
            CurrentTreadDepthMm = 24.0m,
            RetreadCycleCount = 0,
            AccumulatedKm = 0,
            CostPerKm = 0m
        };
        context.VehicleTireAssets.Add(tire);
        await context.SaveChangesAsync();

        var mountRequest = new MountTireRequest(
            TireAssetId: 20,
            UnitId: 2,
            UnitEconomicNumber: "TR-102",
            AxleNumber: 2,
            PositionCode: "E2-TDE",
            AxleType: "TRACCION",
            MountOdometerKm: 150000,
            MountedByTechnician: "Pedro Técnico"
        );

        var mountResult = await service.MountTireAsync(mountRequest);
        mountResult.IsSuccess.Should().BeTrue();

        var mountedTire = await context.VehicleTireAssets.FindAsync(20);
        mountedTire!.Status.Should().Be("MONTADA_UNIDAD");
        mountedTire.CurrentUnitEconomicNumber.Should().Be("TR-102");

        var dismountRequest = new DismountTireRequest(
            DismountOdometerKm: 200000,
            DismountTreadDepthMm: 16.0m,
            DismountReason: "ROTACION_PROGRAMADA",
            DismountedByTechnician: "Pedro Técnico"
        );
        var dismountResult = await service.DismountTireAsync(20, dismountRequest);

        dismountResult.IsSuccess.Should().BeTrue();

        var dismountedTire = await context.VehicleTireAssets.FindAsync(20);
        dismountedTire!.Status.Should().Be("STOCK_ALMACEN");
        dismountedTire.CurrentUnitId.Should().BeNull();
        dismountedTire.AccumulatedKm.Should().Be(50000);
        dismountedTire.CostPerKm.Should().Be(0.2000m);
        dismountedTire.CurrentTreadDepthMm.Should().Be(16.0m);
    }

    [Fact]
    public async Task RecordInspectionAsync_ShouldUpdateDepthAndSeverityLamp()
    {
        var (service, context) = CreateService(1);
        var tire = new VehicleTireAsset
        {
            Id = 30,
            CompanyId = 1,
            TireCode = "LL-INSP-01",
            DotSerialNumber = "DOT-INSP",
            Brand = "Continental",
            Model = "HDL2",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            Status = "MONTADA_UNIDAD",
            CurrentUnitId = 1,
            CurrentUnitEconomicNumber = "TR-101",
            CurrentPositionCode = "E2-TIE",
            CurrentAxleNumber = 2,
            OriginalTreadDepthMm = 22.0m,
            CurrentTreadDepthMm = 12.0m
        };
        context.VehicleTireAssets.Add(tire);
        await context.SaveChangesAsync();

        var inspRequest = new RecordTireInspectionRequest(
            TireAssetId: 30,
            UnitId: 1,
            UnitEconomicNumber: "TR-101",
            PositionCode: "E2-TIE",
            OdometerAtInspectionKm: 180000,
            InspectorName: "Roberto Inspector",
            InspectionYardLocation: "Patio MTY",
            OuterTreadDepthMm: 4.4m,
            CenterTreadDepthMm: 4.2m,
            InnerTreadDepthMm: 4.0m,
            MeasuredPressurePsi: 104.0m,
            WearPattern: "UNIFORME",
            DetectedDamageType: "NINGUNO",
            Notes: "Próxima a llegar al límite de retiro"
        );

        var result = await service.CreateInspectionAsync(inspRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AverageTreadDepthMm.Should().Be(4.2m);
        result.Value.WearSeverityLamp.Should().Be("AMARILLO");

        var updatedTire = await context.VehicleTireAssets.FindAsync(30);
        updatedTire!.CurrentTreadDepthMm.Should().Be(4.2m);
    }

    [Fact]
    public async Task RetreadOrderLifecycle_ShouldCompleteAndIncrementRetreadCount()
    {
        var (service, context) = CreateService(1);
        var tire = new VehicleTireAsset
        {
            Id = 40,
            CompanyId = 1,
            TireCode = "LL-RETREAD-TEST",
            DotSerialNumber = "DOT-RET-TEST",
            Brand = "Bridgestone",
            Model = "M726",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            PurchaseCost = 9000.00m,
            Status = "STOCK_ALMACEN",
            OriginalTreadDepthMm = 24.0m,
            CurrentTreadDepthMm = 3.2m,
            RetreadCycleCount = 0,
            AccumulatedKm = 150000,
            CostPerKm = 0.06m
        };
        context.VehicleTireAssets.Add(tire);
        await context.SaveChangesAsync();

        var createOrderRequest = new CreateTireRetreadOrderRequest(
            TireAssetId: 40,
            RetreadSupplierId: 101,
            RetreadSupplierName: "Bandag Planta Monterrey",
            TreadPatternName: "B710 FuelTech",
            TargetTreadDepthMm: 18.0m,
            RetreadCost: 3500.00m,
            WarrantyNotes: "Garantía estándar 12 meses o 100,000 km"
        );

        var orderResult = await service.CreateRetreadOrderAsync(createOrderRequest);
        orderResult.IsSuccess.Should().BeTrue();
        orderResult.Value!.Status.Should().Be("EN_PROCESO_PLANTA");

        var tireInRetread = await context.VehicleTireAssets.FindAsync(40);
        tireInRetread!.Status.Should().Be("EN_RENOVADO");

        var receiveRequest = new ReceiveRetreadOrderRequest(
            SupplierCertificateFolio: "CERT-BANDAG-5512",
            ActualTreadDepthMm: 18.5m,
            IsCasqueApproved: true,
            RejectionReason: null,
            ScrappedCasqueCreditAmount: null
        );

        var receiveResult = await service.ReceiveRetreadOrderAsync(orderResult.Value.Id, receiveRequest);

        receiveResult.IsSuccess.Should().BeTrue();
        receiveResult.Value!.Status.Should().Be("RECIBIDO_APROBADO");

        var retreadedTire = await context.VehicleTireAssets.FindAsync(40);
        retreadedTire!.Status.Should().Be("STOCK_ALMACEN");
        retreadedTire.RetreadCycleCount.Should().Be(1);
        retreadedTire.CurrentTreadDepthMm.Should().Be(18.5m);
        retreadedTire.CostPerKm.Should().Be(0.0833m);
    }

    [Fact]
    public async Task RetreadOrder_WhenCasingRejected_ShouldSetStatusDesechoRechazado()
    {
        var (service, context) = CreateService(1);
        var tire = new VehicleTireAsset
        {
            Id = 50,
            CompanyId = 1,
            TireCode = "LL-CASING-REJECT",
            DotSerialNumber = "DOT-CASING",
            Brand = "Michelin",
            Model = "XDN2",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            PurchaseCost = 9200.00m,
            Status = "STOCK_ALMACEN",
            CurrentTreadDepthMm = 3.1m
        };
        context.VehicleTireAssets.Add(tire);
        await context.SaveChangesAsync();

        var createOrderRequest = new CreateTireRetreadOrderRequest(
            TireAssetId: 50,
            RetreadSupplierId: 102,
            RetreadSupplierName: "Michelin Retread Technologies",
            TreadPatternName: "X Multi D Pre-Cure",
            TargetTreadDepthMm: 18.0m,
            RetreadCost: 3800.00m,
            WarrantyNotes: null
        );

        var orderResult = await service.CreateRetreadOrderAsync(createOrderRequest);
        orderResult.IsSuccess.Should().BeTrue();

        var receiveRequest = new ReceiveRetreadOrderRequest(
            SupplierCertificateFolio: "CERT-REJECT-99",
            ActualTreadDepthMm: 0m,
            IsCasqueApproved: false,
            RejectionReason: "Separación estructural de cinturones de acero interna detectada por shearografía",
            ScrappedCasqueCreditAmount: 200.00m
        );

        var receiveResult = await service.ReceiveRetreadOrderAsync(orderResult.Value!.Id, receiveRequest);

        receiveResult.IsSuccess.Should().BeTrue();
        receiveResult.Value!.Status.Should().Be("CASCO_RECHAZADO_ESTRUCTURAL");

        var scrappedTire = await context.VehicleTireAssets.FindAsync(50);
        scrappedTire!.Status.Should().Be("DESECHO_RECHAZADO");
    }

    [Fact]
    public async Task IngestTpmsTelemetryAsync_RapidLeak_ShouldTriggerDispatchLockout()
    {
        var (service, context) = CreateService(1);
        var tire = new VehicleTireAsset
        {
            Id = 60,
            CompanyId = 1,
            TireCode = "LL-TPMS-TEST",
            DotSerialNumber = "DOT-TPMS",
            Brand = "Continental",
            Model = "HDR2",
            SizeSpecification = "295/75R22.5",
            RecommendedAxleType = "TRACCION",
            Status = "MONTADA_UNIDAD",
            CurrentUnitId = 10,
            CurrentUnitEconomicNumber = "TR-200",
            CurrentPositionCode = "E3-TDE",
            CurrentAxleNumber = 3,
            AttachedTpmsSensorMac = "TPMS-MAC-099"
        };
        context.VehicleTireAssets.Add(tire);
        await context.SaveChangesAsync();

        var telemetryRequest = new IngestTpmsTelemetryRequest(
            SensorMacAddress: "TPMS-MAC-099",
            UnitId: 10,
            UnitEconomicNumber: "TR-200",
            TireAssetId: 60,
            PositionCode: "E3-TDE",
            CurrentPressurePsi: 72.0m,
            CurrentTemperatureCelsius: 48.0m,
            BatteryPercentage: 92,
            IsRapidLeakDetected: true
        );

        var result = await service.IngestTpmsTelemetryAsync(telemetryRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AlertStatus.Should().Be("FUGA_RAPIDA");
        result.Value.RequiresDispatchLockout.Should().BeTrue();

        var updatedTire = await context.VehicleTireAssets.FindAsync(60);
        updatedTire!.LastKnownPressurePsi.Should().Be(72.0m);
        updatedTire.LastKnownTemperatureCelsius.Should().Be(48.0m);

        var summaryResult = await service.GetSummaryAsync();
        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value!.ActiveTpmsAlertsCount.Should().Be(1);
        summaryResult.Value.UnitsLockedByTpmsCount.Should().Be(1);
    }
}
