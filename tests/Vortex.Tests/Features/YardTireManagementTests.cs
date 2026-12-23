using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class YardTireManagementTests
{
    private static (VortexDbContext context, YardTireManagementService service) CreateTestContext(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultYardTireManagementPolicy>();
        services.AddTransient<StrictProfileYardTireManagementPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);
        var service = new YardTireManagementService(context, policyProvider);

        return (context, service);
    }

    [Fact]
    public void DefaultPolicy_ShouldEnforceNom068Rules()
    {
        var policy = new DefaultYardTireManagementPolicy();

        policy.GetMinimumTreadDepthDismountMm("DIRECCION").Should().Be(4.0m);
        policy.GetMinimumTreadDepthDismountMm("TRACCION").Should().Be(3.0m);
        policy.GetMinimumTreadDepthDismountMm("ARRASTRE").Should().Be(2.0m);

        policy.GetMaximumRetreadCyclesAllowed("DIRECCION").Should().Be(0);
        policy.GetMaximumRetreadCyclesAllowed("TRACCION").Should().Be(2);

        var (minT, maxT) = policy.GetWheelNutTorqueRangeFootPounds();
        minT.Should().Be(450.0m);
        maxT.Should().Be(500.0m);

        policy.AllowRetreadTiresOnSteerAxle().Should().BeFalse();
        policy.RequiresDigitalTorqueWrenchSerial().Should().BeFalse();
        policy.GetPreventiveWarningThresholdDeltaMm().Should().Be(1.5m);
    }

    [Fact]
    public void StrictProfilePolicy_ShouldEnforceSmartWayGreenFleetRules()
    {
        var policy = new StrictProfileYardTireManagementPolicy();

        policy.GetMinimumTreadDepthDismountMm("DIRECCION").Should().Be(5.0m);
        policy.GetMinimumTreadDepthDismountMm("TRACCION").Should().Be(4.0m);
        policy.GetMinimumTreadDepthDismountMm("ARRASTRE").Should().Be(3.0m);

        policy.GetMaximumRetreadCyclesAllowed("DIRECCION").Should().Be(0);
        policy.GetMaximumRetreadCyclesAllowed("TRACCION").Should().Be(3);

        var (minT, maxT) = policy.GetWheelNutTorqueRangeFootPounds();
        minT.Should().Be(460.0m);
        maxT.Should().Be(490.0m);

        policy.AllowRetreadTiresOnSteerAxle().Should().BeFalse();
        policy.RequiresDigitalTorqueWrenchSerial().Should().BeTrue();
        policy.GetPreventiveWarningThresholdDeltaMm().Should().Be(2.0m);
    }

    [Fact]
    public async Task CreateTire_ShouldSucceed_AndPreventDuplicateCode()
    {
        var (context, service) = CreateTestContext(1);

        var createDto = new CreateYardTireDto(
            CompanyId: 1,
            TireCode: "LL-TEST-001",
            DotSerialNumber: "1DOT TEST 0126",
            Brand: "Michelin",
            Model: "X Multi D",
            SizeSpecification: "295/75R22.5",
            TireCondition: "NUEVA",
            YardLocationCode: "PATIO_CENTRAL_MTY",
            CurrentRackPosition: "RACK-1",
            TreadDepthMm: 22.0m,
            PressurePsi: 105.0m,
            PurchaseCost: 9500.00m,
            AttachedTpmsSensorCode: "TPMS-01",
            Notes: "Prueba alta neumático"
        );

        var result = await service.CreateTireAsync(createDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.TireCode.Should().Be("LL-TEST-001");
        result.Value.Status.Should().Be("EN_PATIO_STOCK");

        var dupResult = await service.CreateTireAsync(createDto);
        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Contain("Ya existe un neumático con el código");
    }

    [Fact]
    public async Task MountTire_ShouldRejectRetreadTireOnSteerAxle()
    {
        var (context, service) = CreateTestContext(1);

        var retreadTire = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-RENOVADA-01",
            DotSerialNumber = "1DOT B99R 0120",
            Brand = "Bridgestone",
            Model = "R268",
            SizeSpecification = "295/75R22.5",
            TireCondition = "RENOVADA_R1",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-R1",
            TreadDepthMm = 18.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 8000.00m,
            AccumulatedCost = 11200.00m,
            Status = "EN_PATIO_STOCK",
            RetreadCycleCount = 1
        };
        context.YardTireInventories.Add(retreadTire);
        await context.SaveChangesAsync();

        var mountDto = new MountYardTireDto(
            CompanyId: 1,
            TireInventoryId: retreadTire.Id,
            UnitId: 101,
            UnitEconomicNumber: "TRACTO-101",
            AxleNumber: 1,
            PositionCode: "E1-DIR-IZQ",
            AxleType: "DIRECCION",
            MountingOdometerKm: 100000,
            MountingTreadDepthMm: 18.0m,
            TechnicianName: "Juan Pérez",
            CalibratedTorqueFootPounds: 475.0m,
            TorqueWrenchSerial: "TORQ-01",
            Notes: null
        );

        var result = await service.MountTireAsync(mountDto);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("estrictamente prohibido montar neumáticos renovados en el eje direccional");
    }

    [Fact]
    public async Task MountTire_ShouldRejectTorqueOutOfRange()
    {
        var (context, service) = CreateTestContext(1);

        var tire = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-NUEVA-02",
            DotSerialNumber = "1DOT B99R 0226",
            Brand = "Michelin",
            Model = "X Multi",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-1",
            TreadDepthMm = 22.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 9000.00m,
            Status = "EN_PATIO_STOCK"
        };
        context.YardTireInventories.Add(tire);
        await context.SaveChangesAsync();

        var mountDto = new MountYardTireDto(
            CompanyId: 1,
            TireInventoryId: tire.Id,
            UnitId: 101,
            UnitEconomicNumber: "TRACTO-101",
            AxleNumber: 2,
            PositionCode: "E2-TRAC-EXT-IZQ",
            AxleType: "TRACCION",
            MountingOdometerKm: 100000,
            MountingTreadDepthMm: 22.0m,
            TechnicianName: "Juan Pérez",
            CalibratedTorqueFootPounds: 410.0m,
            TorqueWrenchSerial: null,
            Notes: null
        );

        var result = await service.MountTireAsync(mountDto);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("está fuera del rango normativo");
    }

    [Fact]
    public async Task MountTire_Company2_ShouldRequireDigitalTorqueWrenchSerial()
    {
        var (context, service) = CreateTestContext(2);

        var tire = new YardTireInventory
        {
            CompanyId = 2,
            TireCode = "LL-SMARTWAY-01",
            DotSerialNumber = "1DOT SW99 0326",
            Brand = "Michelin",
            Model = "X Line Energy D",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_NUEVO_LAREDO",
            CurrentRackPosition = "RACK-1",
            TreadDepthMm = 21.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 10200.00m,
            Status = "EN_PATIO_STOCK"
        };
        context.YardTireInventories.Add(tire);
        await context.SaveChangesAsync();

        var mountDto = new MountYardTireDto(
            CompanyId: 2,
            TireInventoryId: tire.Id,
            UnitId: 201,
            UnitEconomicNumber: "TRACTO-201",
            AxleNumber: 2,
            PositionCode: "E2-TRAC-EXT-IZQ",
            AxleType: "TRACCION",
            MountingOdometerKm: 50000,
            MountingTreadDepthMm: 21.0m,
            TechnicianName: "Carlos Mendoza",
            CalibratedTorqueFootPounds: 475.0m,
            TorqueWrenchSerial: null,
            Notes: null
        );

        var result = await service.MountTireAsync(mountDto);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Eficiencia / Seguridad: Es mandatorio registrar el número de serie");
    }

    [Fact]
    public async Task MountTire_And_DismountTire_LifecycleTransition()
    {
        var (context, service) = CreateTestContext(1);

        var tire = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-MOUNT-TEST",
            DotSerialNumber = "1DOT TEST 0925",
            Brand = "Bridgestone",
            Model = "M726EL",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-1",
            TreadDepthMm = 22.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 9200.00m,
            Status = "EN_PATIO_STOCK"
        };
        context.YardTireInventories.Add(tire);
        await context.SaveChangesAsync();

        var mountDto = new MountYardTireDto(
            CompanyId: 1,
            TireInventoryId: tire.Id,
            UnitId: 102,
            UnitEconomicNumber: "TRACTO-102",
            AxleNumber: 2,
            PositionCode: "E2-TRAC-EXT-IZQ",
            AxleType: "TRACCION",
            MountingOdometerKm: 150000,
            MountingTreadDepthMm: 22.0m,
            TechnicianName: "Juan Pérez",
            CalibratedTorqueFootPounds: 480.0m,
            TorqueWrenchSerial: "TORQ-01",
            Notes: "Montaje inicial"
        );

        var mountResult = await service.MountTireAsync(mountDto);
        mountResult.IsSuccess.Should().BeTrue();
        mountResult.Value.IsActive.Should().BeTrue();

        var updatedTire = await context.YardTireInventories.FindAsync(tire.Id);
        updatedTire!.Status.Should().Be("MONTADA");
        updatedTire.CurrentUnitEconomicNumber.Should().Be("TRACTO-102");

        var dismountDto = new DismountYardTireDto(
            MountingId: mountResult.Value.Id,
            DismountOdometerKm: 180000,
            DismountTreadDepthMm: 16.5m,
            DismountReason: "ROTACION_PROGRAMADA",
            DismountTechnicianName: "Juan Pérez",
            TargetDestination: "EN_PATIO_STOCK",
            Notes: "Retiro para rack de rotación"
        );

        var dismountResult = await service.DismountTireAsync(dismountDto);
        dismountResult.IsSuccess.Should().BeTrue();
        dismountResult.Value.IsActive.Should().BeFalse();

        var dismountedTire = await context.YardTireInventories.FindAsync(tire.Id);
        dismountedTire!.Status.Should().Be("EN_PATIO_STOCK");
        dismountedTire.CurrentUnitEconomicNumber.Should().BeNull();
        dismountedTire.AccumulatedKm.Should().Be(30000);
        dismountedTire.TreadDepthMm.Should().Be(16.5m);
    }
}
