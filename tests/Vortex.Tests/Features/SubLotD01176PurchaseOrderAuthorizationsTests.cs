using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01176PurchaseOrderAuthorizationsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01176B_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L941_PurchaseOrderStaggeredAuthorization_ShouldApplyGatesDefaultWindowAndBatchAuth()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        var today = DateTime.UtcNow.Date;

        var reg = await gov.SavePurchaseOrderStaggeredApprovalLegacyAsync(new(
            1, 801, "OC-801", "MTY", "FIL-01", "Filtro Aceite", "Refacciones Norte", "Juan", "usr1", "dir1",
            today.AddDays(-5), 1200m, 2400m, "REGISTRADA", true, true, false, true, true, "usr1"));
        reg.IsSuccess.Should().BeTrue();
        reg.Value!.ShowPdfAndEmail.Should().BeFalse();
        reg.Value.ShowAuthorizeButton.Should().BeTrue();
        reg.Value.ShowDeauthorizeButton.Should().BeFalse();

        var delivered = await gov.SavePurchaseOrderStaggeredApprovalLegacyAsync(new(
            1, 802, "OC-802", "MTY", "BAL-02", "Balatas", "Frenos SA", "Juan", "usr1", "dir1",
            today.AddDays(-4), 3000m, 3000m, "ENTREGADO", false, false, false, false, false, "usr1"));
        delivered.Value!.ShowDeleteButton.Should().BeFalse();

        var summary = await gov.QueryPurchaseOrderStaggeredApprovalsLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.DefaultWindowStartUtc.Should().Be(today.AddDays(-30));
        summary.Value.GrandTotalAmount.Should().Be(5400m);

        var emptyBatch = await gov.BatchAuthorizePurchaseOrderFoliosLegacyAsync(new(1, new List<string>(), "dir1"));
        emptyBatch.IsSuccess.Should().BeFalse();
        emptyBatch.ErrorCode.Should().Be("EMPTY_AUTH_SELECTION");

        var batchOk = await gov.BatchAuthorizePurchaseOrderFoliosLegacyAsync(new(1, new List<string> { "OC-801" }, "dir1"));
        batchOk.IsSuccess.Should().BeTrue();
        batchOk.Value![0].Status.Should().Be("AUTORIZADA");
        batchOk.Value[0].ShowPdfAndEmail.Should().BeTrue();

        var deauthOk = await gov.DeauthorizeStaggeredPurchaseOrderLegacyAsync(1, reg.Value.Id, "dir1");
        deauthOk.IsSuccess.Should().BeTrue();
        deauthOk.Value!.Status.Should().Be("REGISTRADA");

        var cancelDeliv = await gov.CancelStaggeredPurchaseOrderLineLegacyAsync(1, delivered.Value.Id, "usr1");
        cancelDeliv.IsSuccess.Should().BeFalse();
        cancelDeliv.ErrorCode.Should().Be("ITEM_DELIVERED_LOCKED");
    }

    [Fact]
    public async Task L942_And_L943_PurchaseOrderPartidasAndUserAuth_ShouldDeduplicateOrdersCheckLimitAndProtectDelivered()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        var today = DateTime.UtcNow.Date;

        var l1 = await gov.SavePurchaseOrderPartidaMonitorLegacyAsync(new(
            1, 901, "OC-901", 1, "ACE-01", "Aceite 15W40", 12, "Lubricantes MX", "ventas@lub.mx", "fact@lub.mx",
            "Carlos", "USR1", today, 10m, 0m, 6000m, "REGISTRADA", "usr1"));
        await gov.SavePurchaseOrderPartidaMonitorLegacyAsync(new(
            1, 901, "OC-901", 2, "GRA-02", "Grasa Chasis", 12, "Lubricantes MX", "ventas@lub.mx", "fact@lub.mx",
            "Carlos", "USR1", today, 5m, 0m, 7000m, "REGISTRADA", "usr1"));
        var delivLine = await gov.SavePurchaseOrderPartidaMonitorLegacyAsync(new(
            1, 902, "OC-902", 1, "LLN-01", "Llanta 295", 15, "Llantas Norte", "info@lln.mx", null,
            "Carlos", "USR1", today, 2m, 2m, 8000m, "ENTREGADO", "usr1"));

        var consolidated = await gov.QueryPurchaseOrderPartidasForAuth2LegacyAsync(1, userMaxPurchaseLimit: 10000m);
        consolidated.IsSuccess.Should().BeTrue();
        consolidated.Value!.DistinctOrdersCount.Should().Be(2);
        consolidated.Value.Orders.Should().ContainSingle(o => o.OrderFolio == "OC-901" && o.TotalAmount == 13000m && o.ExceedsUserPurchaseLimit);

        var blockedDel = await gov.DeletePurchaseOrderPartidaSafelyLegacyAsync(1, delivLine.Value!.Id, "usr1");
        blockedDel.IsSuccess.Should().BeFalse();
        blockedDel.ErrorCode.Should().Be("ORDER_ITEMS_ALREADY_DELIVERED");
        blockedDel.Error.Should().Contain("No se Puede Eliminar");

        var emptyMail = await gov.ProcessBatchPurchaseOrderPrintOrEmailLegacyAsync(new(1, new List<string>(), "EMAIL"));
        emptyMail.IsSuccess.Should().BeFalse();
        emptyMail.ErrorCode.Should().Be("EMPTY_EMAIL_SELECTION");

        var commOk = await gov.ProcessBatchPurchaseOrderPrintOrEmailLegacyAsync(new(1, new List<string> { "OC-901" }, "EMAIL"));
        commOk.IsSuccess.Should().BeTrue();
        commOk.Value!.JoinedOrderFolios.Should().Be("OC-901");
        commOk.Value.JoinedRecipientEmails.Should().Contain("ventas@lub.mx");

        var authLine = await gov.AuthorizeUserPurchaseOrderLineLegacyAsync(1, l1.Value!.Id, "auth1");
        authLine.IsSuccess.Should().BeTrue();
        authLine.Value!.Status.Should().Be("AUTORIZADA");

        var cancelLine = await gov.CancelUserPurchaseOrderLineLegacyAsync(1, l1.Value.Id, "auth1");
        cancelLine.IsSuccess.Should().BeTrue();
        cancelLine.Value!.Status.Should().Be("CANCELADA");
    }
}
