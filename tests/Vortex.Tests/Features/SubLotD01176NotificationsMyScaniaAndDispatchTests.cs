using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01176NotificationsMyScaniaAndDispatchTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01176A_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L938_PendingNotifications_ShouldFilterByUserAndSumTotals()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        await gov.SavePendingTaskNotificationLegacyAsync(new(
            1, "comprador1", 4, "Ordenes de compra por autorizar", "brwOrdenCompraAutorizar.aspx", "PO_AUTH", "ALTA", 1, "sys"));
        await gov.SavePendingTaskNotificationLegacyAsync(new(
            1, "comprador1", 2, "Partidas pendientes de recibir", "brwMonitoreoOrdenCompra.aspx", "PO_MON", "MEDIA", 2, "sys"));
        await gov.SavePendingTaskNotificationLegacyAsync(new(
            1, "otroUsuario", 9, "Liquidaciones pendientes", "brwLiquidaciones.aspx", "LIQ", "BAJA", 1, "sys"));

        var res = await gov.QueryPendingTaskNotificationsLegacyAsync(1, "COMPRADOR1");
        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalPendingCount.Should().Be(6);
        res.Value.Items.Should().HaveCount(2);
        res.Value.Items[0].LinkUrl.Should().Be("brwOrdenCompraAutorizar.aspx");
    }

    [Fact]
    public async Task L939_And_L940_MyScaniaFetchAndAssignmentBrowse_ShouldStripCommasDeduplicateAndFilterDispatch()
    {
        await using var ctx = CreateDbContext();
        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());

        var unit = await fleet.SaveMyScaniaUnitQueueLegacyAsync(new(
            1, "105", "TR-105", "YS2R4X20005551234", "ops"));
        unit.IsSuccess.Should().BeTrue();

        var filtered = await fleet.QueryMyScaniaInfoFetchQueueLegacyAsync(1, scaniaUnitId: "1,0,5", vin: "555,1234");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value!.Should().ContainSingle(x => x.UnitEconomicNumber == "TR-105");

        var noDates = await fleet.SubmitMyScaniaInfoFetchLegacyAsync(new(1, new List<int> { unit.Value!.Id }, null, null, "ops"));
        noDates.IsSuccess.Should().BeFalse();
        noDates.ErrorCode.Should().Be("MISSING_DATE_RANGE");

        var noVins = await fleet.SubmitMyScaniaInfoFetchLegacyAsync(new(
            1, new List<int>(), DateTime.UtcNow.AddDays(-2), DateTime.UtcNow, "ops"));
        noVins.IsSuccess.Should().BeFalse();
        noVins.ErrorCode.Should().Be("EMPTY_VIN_SELECTION");

        var s = DateTime.UtcNow.AddDays(-5).Date;
        var e = DateTime.UtcNow.Date;
        var okSubmit = await fleet.SubmitMyScaniaInfoFetchLegacyAsync(new(1, new List<int> { unit.Value.Id }, s, e, "ops"));
        okSubmit.IsSuccess.Should().BeTrue();
        okSubmit.Value!.InsertedCount.Should().Be(1);
        okSubmit.Value.InsertedVinsCsv.Should().Contain("YS2R4X20005551234");

        var dupSubmit = await fleet.SubmitMyScaniaInfoFetchLegacyAsync(new(1, new List<int> { unit.Value.Id }, s, e, "ops"));
        dupSubmit.IsSuccess.Should().BeTrue();
        dupSubmit.Value!.InsertedCount.Should().Be(0);
        dupSubmit.Value.RejectedCount.Should().Be(1);

        ctx.AssignmentOrders.Add(new AssignmentOrder(1, "AS", "AS-9401", "IMPORTACION", "LAREDO", "MONTERREY"));
        ctx.AssignmentOrders.Add(new AssignmentOrder(1, "AS", "AS-9402", "NACIONAL", "SALTILLO", "CDMX"));
        await ctx.SaveChangesAsync();

        var assignSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        var browse = await assignSvc.QueryAssignmentOrdersLegacyBrowseAsync(1, folio: "AS-9401", origin: "LAREDO");
        browse.IsSuccess.Should().BeTrue();
        browse.Value!.Should().ContainSingle(o => o.Folio == "AS-9401" && o.Destination == "MONTERREY");
    }
}
