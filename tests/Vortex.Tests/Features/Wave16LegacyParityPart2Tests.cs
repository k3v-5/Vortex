using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave16LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave16Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1310ToL1344_RoutesTelemetryTreasuryDieselPettyCashYardGateAndMail_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-1601", "SENCILLO", "MTY", "VER");
        ctx.AssignmentOrders.Add(order);
        var unit = new Unit(0, "U-16", "1VIN1600000000001", "P-16", "VOLVO", 2025, "PROPIA", CompanyOne);
        ctx.Units.Add(unit);
        var voucher = new DieselFuelVoucher { CompanyId = CompanyOne, Folio = "DSL-16", UnitId = 1, UnitCode = "U-16", DriverId = 1, DriverFullName = "Raul", StationId = 1, StationName = "Est 16", AuthorizedLiters = 100m, UnitPrice = 22m, CreatedBy = "seed" };
        ctx.DieselFuelVouchers.Add(voucher);
        ctx.PettyCashFunds.Add(new PettyCashFund { CompanyId = CompanyOne, FundCode = "CC-16", FundName = "Caja MTY", CustodianFullName = "Ana", AssignedLimitAmount = 10000m, CurrentBalance = 7500m, CreatedBy = "seed" });
        var po = new PurchaseOrder(CompanyOne, "OC-16", 1, "Prov 16", 1, "Sol", 1, "Alm", "MTY", "MXN", "Obs", "seed");
        ctx.PurchaseOrders.Add(po);
        await ctx.SaveChangesAsync();

        ctx.AssetTelemetryPositions.Add(new AssetTelemetryPosition { CompanyId = CompanyOne, AssetId = unit.Id, EconomicNumber = unit.EconomicNumber, Latitude = 25.68m, Longitude = -100.31m, SpeedKmh = 80m, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. AssignmentOrder missing Carta Porte guard + update; Fleet telemetry join
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.UpdateRouteSegmentsOrBitacoraWave16Async(CompanyOne, new RouteSegmentsBitacoraWave16Request(CompanyOne, order.Id, "REGENERATE_CP", "MTY", "VER", null))).Error.Should().Be("No se generó ninguna Carta Porte");
        (await aoSvc.UpdateRouteSegmentsOrBitacoraWave16Async(CompanyOne, new RouteSegmentsBitacoraWave16Request(CompanyOne, order.Id, "ACTIVATE_TRANSIT", "MTY", "VER", "CP-1601"))).IsSuccess.Should().BeTrue();

        var flSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await flSvc.GetUnitAvailabilityAndTelemetryWave16Async(CompanyOne, null, "U-16")).Value.Should().ContainSingle(u => u.SpeedKmh == 80m);

        // 2. Treasury duplicate deposit ref guard + insert; FuelDiesel null voucher guard + math; PettyCash balance
        var trSvc = new TreasuryService(ctx, policy, tenant, Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.ReconcileDepositOrForecastWave16Async(CompanyOne, new ReconcileBankDepositWave16Request(CompanyOne, 1, "REF-16", 5000m, "Cobro"))).IsSuccess.Should().BeTrue();
        (await trSvc.ReconcileDepositOrForecastWave16Async(CompanyOne, new ReconcileBankDepositWave16Request(CompanyOne, 1, "REF-16", 5000m, "Cobro"))).Error.Should().Contain("Referencias repetidas REF-16");

        var fuelSvc = new FuelDieselService(ctx, tenant, policy);
        (await fuelSvc.ReconcileFuelChargeToVoucherWave16Async(CompanyOne, new ReconcileDieselVoucherWave16Request(CompanyOne, null, 1, "U-16", "TK-16", 50m, 20m))).Error.Should().Be("Debe seleccionar primero un factura.");
        (await fuelSvc.ReconcileFuelChargeToVoucherWave16Async(CompanyOne, new ReconcileDieselVoucherWave16Request(CompanyOne, voucher.Id, 1, "U-16", "TK-16", 50m, 20m))).IsSuccess.Should().BeTrue();

        var pcSvc = new PettyCashService(ctx, policy);
        (await pcSvc.GetPettyCashFundBalancesWave16Async(CompanyOne)).Value.Should().ContainSingle(f => f.CurrentBalance == 7500m);

        // 3. Yard gate missing field guards + create (via YardAndGateManagementService); Vendor AP mail
        var ymGate = new YardAndGateManagementService(ctx, policy, tenant, NullLogger<YardAndGateManagementService>.Instance);
        (await ymGate.RegisterYardGateEntryWave16Async(CompanyOne, new YardGateEntryWave16Request(CompanyOne, 1, "ENTRADA", null, "R1", "Op"))).Error.Should().Be("Tracto es requerido.");
        (await ymGate.RegisterYardGateEntryWave16Async(CompanyOne, new YardGateEntryWave16Request(CompanyOne, 1, "ENTRADA", "U-16", null, "Op"))).Error.Should().Be("Remolque 1 requerido.");
        (await ymGate.RegisterYardGateEntryWave16Async(CompanyOne, new YardGateEntryWave16Request(CompanyOne, 1, "ENTRADA", "U-16", "R-16", "Raul Op"))).IsSuccess.Should().BeTrue();

        var apSvc = new VendorAccountsPayableMatchingService(ctx, policy);
        (await apSvc.SendVendorOrPoNotificationMailWave16Async(CompanyOne, new SendVendorNotificationMailWave16Request(CompanyOne, po.Id, "PO", "prov@vortex.mx"))).Value.Should().Be("Se envió correctamente el correo");
    }
}
