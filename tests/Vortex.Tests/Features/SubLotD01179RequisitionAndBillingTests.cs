using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01179RequisitionAndBillingTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01179A_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L956_RequisitionLines_ShouldFilterByStatusWarehouseAndRejectEmptyExport()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        var today = DateTime.UtcNow.Date;

        await gov.SaveRequisitionLineReportLegacyAsync(new(
            1, 310, today, "Juan Perez", "Taller MTY", "FLT-10", "Filtro Aire", 1, 2, "Almacen MTY", "PZA", 450m, 5m, 0m, "alm"));
        await gov.SaveRequisitionLineReportLegacyAsync(new(
            1, 311, today, "Maria Gomez", "Taller NLD", "ACE-20", "Aceite 15W40", 2, 3, "Almacen NLD", "LITRO", 95m, 20m, 20m, "alm"));

        var byStatusWarehouse = await gov.QueryRequisitionLineReportLegacyAsync(1, statusCode: 2, warehouseId: 3);
        byStatusWarehouse.IsSuccess.Should().BeTrue();
        byStatusWarehouse.Value!.Should().ContainSingle(x => x.RequisitionNumber == 311 && x.StatusDescription == "Surtida");

        var emptyExport = await gov.ExportRequisitionLineReportLegacyAsync(1, productCode: "NO-EXISTE");
        emptyExport.IsSuccess.Should().BeFalse();
        emptyExport.ErrorCode.Should().Be("NO_ROWS_TO_EXPORT");
    }

    [Fact]
    public async Task L957_L958_L959_PendingBillingOrders_ShouldEnforceFiltersCurrencyLeaseTypesAndBillingModes()
    {
        await using var ctx = CreateDbContext();
        var billing = new BillingAndCfdiService(
            ctx, NullLogger<BillingAndCfdiService>.Instance, Mock.Of<ITenantPolicyProvider>());
        var today = DateTime.UtcNow.Date;

        var missingPeriod = await billing.QueryPendingBillingOrdersLegacyAsync(1, 50, null, null);
        missingPeriod.ErrorCode.Should().Be("MISSING_PERIOD");

        var missingClient = await billing.QueryPendingBillingOrdersLegacyAsync(1, 0, today.AddDays(-10), today);
        missingClient.ErrorCode.Should().Be("MISSING_CLIENT");

        var pMxnStd = await billing.SavePendingBillingOrderLegacyAsync(new(
            1, 601, 50, "Cliente Norte", "INT-601", true, "CP-601", today, "TR-10", "Op 1", "CONT-601", "MXN", false, true, 10000m, 1600m, 400m, "PENDIENTES", "fact"));
        var pUsdStd = await billing.SavePendingBillingOrderLegacyAsync(new(
            1, 602, 50, "Cliente Norte", "INT-602", false, "CP-602", today, "TR-11", "Op 2", "CONT-602", "USD", false, true, 2000m, 0m, 0m, "PENDIENTES", "fact"));
        var pMxnLease = await billing.SavePendingBillingOrderLegacyAsync(new(
            1, 603, 50, "Cliente Norte", "INT-603", false, "CP-603", today, "TR-12", "Op 3", "", "MXN", true, true, 5000m, 800m, 200m, "PENDIENTES", "fact"));
        var pMxnStd2 = await billing.SavePendingBillingOrderLegacyAsync(new(
            1, 604, 50, "Cliente Norte", "INT-604", true, "CP-604", today, "TR-13", "Op 4", "CONT-604", "MXN", false, true, 7000m, 1120m, 280m, "PENDIENTES", "fact"));

        var list = await billing.QueryPendingBillingOrdersLegacyAsync(1, 50, today.AddDays(-1), today);
        list.Value!.Should().Contain(x => x.Id == pMxnStd.Value!.Id && x.CanSelectForBilling);
        list.Value!.Should().Contain(x => x.Id == pMxnLease.Value!.Id && !x.CanSelectForBilling);

        var mixedCurr = await billing.BillPendingShippingOrdersLegacyAsync(new(
            1, 50, new() { pMxnStd.Value!.Id, pUsdStd.Value!.Id }, "todos", false, "F", true, "fact"));
        mixedCurr.IsSuccess.Should().BeFalse();
        mixedCurr.ErrorCode.Should().Be("MIXED_CURRENCIES");

        var mixedLease = await billing.BillPendingShippingOrdersLegacyAsync(new(
            1, 50, new() { pMxnStd.Value!.Id, pMxnLease.Value!.Id }, "todos", false, "F", true, "fact"));
        mixedLease.IsSuccess.Should().BeFalse();
        mixedLease.ErrorCode.Should().Be("MIXED_ORDER_TYPES");

        var ch1 = await billing.SavePendingBillingOrderOtherChargeLegacyAsync(new(1, pMxnStd.Value!.Id, "MANIOB", "Maniobra Puerto", "MXN", 1200m, "fact"));
        var mixedChargeLease = await billing.BillPendingShippingOtherChargesLegacyAsync(new(
            1, 50, new() { pMxnStd.Value!.Id, pMxnLease.Value!.Id }, new() { ch1.Value!.Id }, "fact"));
        mixedChargeLease.IsSuccess.Should().BeFalse();
        mixedChargeLease.ErrorCode.Should().Be("MIXED_ORDER_TYPES");

        var okCharge = await billing.BillPendingShippingOtherChargesLegacyAsync(new(
            1, 50, new() { pMxnStd.Value!.Id }, new() { ch1.Value!.Id }, "fact"));
        okCharge.IsSuccess.Should().BeTrue();
        okCharge.Value!.BilledCount.Should().Be(1);

        var masterBill = await billing.BillPendingShippingOrdersLegacyAsync(new(
            1, 50, new() { pMxnStd.Value!.Id, pMxnStd2.Value!.Id }, "todos", false, "FA", true, "fact"));
        masterBill.IsSuccess.Should().BeTrue();
        masterBill.Value!.BilledCount.Should().Be(2);
        masterBill.Value.GeneratedInvoiceIds.Should().ContainSingle();

        var timbrados = await billing.QueryPendingBillingOrdersLegacyAsync(1, 50, today.AddDays(-1), today, billingStatusMode: "TIMBRADOS");
        timbrados.Value!.Should().OnlyContain(x => x.BillingStatus == "TIMBRADOS" && !x.CanSelectForBilling);
    }
}
