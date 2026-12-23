using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class YardManagementPhase132Tests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(m => m.CurrentCompanyId).Returns(1);

        var db = new VortexDbContext(options, mockTenantContext.Object);
        YardOperationsYmsCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        YardOperationsYmsCatalogSeeder.SeedAsync(db, 2).GetAwaiter().GetResult();
        return db;
    }

    [Fact]
    public void DefaultYardYmsPolicy_CalculatesStayCostCorrectly()
    {

        var policy = new DefaultYardYmsPolicy();
        var now = DateTime.UtcNow;
        var arrival = now.AddHours(-10);
        var departure = now;

        var cost = policy.CalculateStayCost(arrival, departure, policy.StandardFreeStayHours, policy.HourlyDemurrageStayRate);

        cost.Should().Be(1000.00m);
    }

    [Fact]
    public void DefaultYardYmsPolicy_WithinFreeHours_ReturnsZeroCost()
    {

        var policy = new DefaultYardYmsPolicy();
        var now = DateTime.UtcNow;
        var arrival = now.AddHours(-4);
        var departure = now;

        var cost = policy.CalculateStayCost(arrival, departure, policy.StandardFreeStayHours, policy.HourlyDemurrageStayRate);

        cost.Should().Be(0m);
    }

    [Fact]
    public void DefaultYardYmsPolicy_AllowsToleratedVariance_ForManeuverInvoice()
    {

        var policy = new DefaultYardYmsPolicy(); 

        var isValid = policy.ValidateManeuverVoucherReconciliation(3712.00m, 3740.00m, 28.00m, out var error);

        isValid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void SpecializedYardYmsPolicy_EnforcesZeroVariance_AndRejectsDiscrepancy()
    {

        var strictPolicy = new StrictProfileYardYmsPolicy(); 

        var isValid = policyResult(strictPolicy, 2088.00m, 2090.00m, 2.00m, out var error);

        isValid.Should().BeFalse();
        error.Should().Contain("tolerancia cero");

        static bool policyResult(IYardYmsPolicy pol, decimal vAmt, decimal invAmt, decimal diff, out string err)
        {
            return pol.ValidateManeuverVoucherReconciliation(vAmt, invAmt, diff, out err);
        }
    }

    [Fact]
    public void SpecializedYardYmsPolicy_RejectsVehicleExit_WithoutCipatOrSeal()
    {

        var strictPolicy = new StrictProfileYardYmsPolicy();
        var stay = new YardVehicleStayRecord
        {
            VehicleType = "TRAILER",
            EconomicNumber = "REM-991",
            HasCipatInspection = false,
            SecuritySealNumberOut = null,
            Status = "IN_YARD"
        };

        var canExit = strictPolicy.CanAuthorizeVehicleExit(stay, out var error);

        canExit.Should().BeFalse();
        error.Should().Contain("17 puntos Seguridad");
    }

    [Fact]
    public async Task GetDashboardKpis_ReturnsCalculatedMetrics()
    {

        using var dbContext = CreateInMemoryDbContext("YardYms_KpisDb");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IYardYmsPolicy>(It.IsAny<int>())).Returns(new DefaultYardYmsPolicy());

        var service = new YardOperationsYmsService(dbContext, mockPolicyProvider.Object, NullLogger<YardOperationsYmsService>.Instance);

        var result = await service.GetDashboardKpisAsync(null);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalTerminals.Should().Be(2);
        result.Value.ActiveVehiclesInYard.Should().BeGreaterThanOrEqualTo(2);
        result.Value.OccupiedBays.Should().BeGreaterThan(0);
        result.Value.AvailableBays.Should().BeGreaterThan(0);
        result.Value.OccupancyRatePercentage.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task RegisterVehicleEntry_AssignsBaySlotAndGeneratesFolio()
    {

        using var dbContext = CreateInMemoryDbContext("YardYms_EntryDb");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IYardYmsPolicy>(It.IsAny<int>())).Returns(new DefaultYardYmsPolicy());

        var service = new YardOperationsYmsService(dbContext, mockPolicyProvider.Object, NullLogger<YardOperationsYmsService>.Instance);

        var terminals = (await service.GetTerminalsAsync()).Value;
        var mtyTerminal = terminals.First();
        var slots = (await service.GetParkingBaySlotsAsync(mtyTerminal.Id, null, "AVAILABLE")).Value;
        var freeSlot = slots.First();

        var entryReq = new RegisterVehicleEntryRequest(
            mtyTerminal.Id,
            "TRACTOR",
            "TR-8899",
            "99-BB-3X",
            "1FUJGLDR9EL112233",
            "Homero Simpson",
            "Springfield Express",
            "UNLOADING",
            freeSlot.Id,
            "SEAL-88123",
            90m,
            245100m,
            "Ingreso de prueba con carga seca."
        );

        var entryResult = await service.CreateVehicleEntryAsync(entryReq);

        entryResult.IsSuccess.Should().BeTrue();
        entryResult.Value.StayFolio.Should().StartWith("YST-");
        entryResult.Value.EconomicNumber.Should().Be("TR-8899");
        entryResult.Value.AssignedSlotNumber.Should().Be(freeSlot.SlotNumber);
        entryResult.Value.Status.Should().Be("IN_YARD");

        var updatedSlot = await dbContext.YardParkingBaySlots.FirstAsync(s => s.Id == freeSlot.Id);
        updatedSlot.OccupancyStatus.Should().Be("OCCUPIED");
        updatedSlot.CurrentVehicleEconomicNumber.Should().Be("TR-8899");
    }

    [Fact]
    public async Task RegisterVehicleExit_ReleasesBaySlotAndUpdatesStay()
    {

        using var dbContext = CreateInMemoryDbContext("YardYms_ExitDb");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IYardYmsPolicy>(It.IsAny<int>())).Returns(new DefaultYardYmsPolicy());

        var service = new YardOperationsYmsService(dbContext, mockPolicyProvider.Object, NullLogger<YardOperationsYmsService>.Instance);

        var stays = (await service.GetVehicleStaysAsync(null, "IN_YARD", null)).Value;
        var stayToExit = stays.First();

        var exitReq = new RegisterVehicleExitRequest(
            stayToExit.Id,
            "SEAL-OUT-9988",
            80m,
            312480m,
            "Salida autorizada en regla."
        );

        var exitResult = await service.CreateVehicleExitAsync(exitReq);

        exitResult.IsSuccess.Should().BeTrue();
        exitResult.Value.Status.Should().Be("DEPARTED");
        exitResult.Value.ExitTimeUtc.Should().NotBeNull();
        exitResult.Value.SecuritySealNumberOut.Should().Be("SEAL-OUT-9988");

        if (stayToExit.AssignedSlotId.HasValue)
        {
            var slot = await dbContext.YardParkingBaySlots.FirstAsync(s => s.Id == stayToExit.AssignedSlotId.Value);
            slot.OccupancyStatus.Should().Be("AVAILABLE");
        }
    }

    [Fact]
    public async Task InternalMoveOrder_LifecycleSucceeds()
    {

        using var dbContext = CreateInMemoryDbContext("YardYms_MoveDb");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IYardYmsPolicy>(It.IsAny<int>())).Returns(new DefaultYardYmsPolicy());

        var service = new YardOperationsYmsService(dbContext, mockPolicyProvider.Object, NullLogger<YardOperationsYmsService>.Instance);

        var stays = (await service.GetVehicleStaysAsync(null, "IN_YARD", null)).Value;
        var stay = stays.First();

        var moveReq = new CreateInternalMoveOrderRequest(
            stay.Id,
            "CJ-99",
            "Pedro Picapiedra",
            "DOCK_ALIGNMENT",
            "HIGH",
            "Mover a andén de carga 4"
        );

        var createResult = await service.CreateInternalMoveOrderAsync(moveReq);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.MoveFolio.Should().StartWith("YMO-");
        createResult.Value.MoveStatus.Should().Be("PENDING");

        var completeReq = new CompleteInternalMoveOrderRequest(createResult.Value.Id, "Maniobra ejecutada sin percance");
        var completeResult = await service.CompleteInternalMoveOrderAsync(completeReq);

        completeResult.IsSuccess.Should().BeTrue();
        completeResult.Value.MoveStatus.Should().Be("COMPLETED");
        completeResult.Value.CompletedTimeUtc.Should().NotBeNull();

        var updatedStay = (await service.GetVehicleStayByIdAsync(stay.Id)).Value;
        updatedStay.AssignedSlotNumber.Should().Be("CJ-99");
    }

    [Fact]
    public async Task CreateManeuverVoucher_AndReconciliation_Succeeds()
    {

        using var dbContext = CreateInMemoryDbContext("YardYms_VoucherDb");
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IYardYmsPolicy>(It.IsAny<int>())).Returns(new DefaultYardYmsPolicy());

        var service = new YardOperationsYmsService(dbContext, mockPolicyProvider.Object, NullLogger<YardOperationsYmsService>.Instance);

        var voucherReq = new CreateYardManeuverVoucherRequest(
            1,
            "VIAJE-77201",
            "Maniobras Especializadas del Norte S.A.",
            "CARGA",
            3,
            2500.00m,
            "MXN",
            "Ing. Auditor",
            "Estiba y amarre de carga pesada"
        );

        var vResult = await service.CreateManeuverVoucherAsync(voucherReq);
        vResult.IsSuccess.Should().BeTrue();
        vResult.Value.VoucherFolio.Should().StartWith("MAN-");
        vResult.Value.AgreedAmount.Should().Be(2500.00m);
        vResult.Value.VatAmount.Should().Be(400.00m);
        vResult.Value.TotalAmount.Should().Be(2900.00m);
        vResult.Value.ApprovalSignatureToken.Should().NotBeNullOrWhiteSpace();

        var reconReq = new ReconcileManeuverInvoiceRequest(
            vResult.Value.Id,
            "MEN150201AA1",
            "Maniobras Especializadas del Norte S.A. de C.V.",
            "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
            "FAC-88120",
            2900.00m,
            "C.P. Auditor"
        );

        var reconResult = await service.ReconcileManeuverInvoiceAsync(reconReq);

        reconResult.IsSuccess.Should().BeTrue();
        reconResult.Value.ReconciliationStatus.Should().Be("CONCILIATED");
        reconResult.Value.VarianceAmount.Should().Be(0.00m);
        reconResult.Value.DigitalToken.Should().NotBeNullOrWhiteSpace();

        var reloadedVoucher = (await service.GetManeuverVouchersAsync(1, "INVOICED")).Value;
        reloadedVoucher.Should().Contain(v => v.Id == vResult.Value.Id);
    }
}
