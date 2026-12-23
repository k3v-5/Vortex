using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01161TripLogsAndYardMovementsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01161_Fleet_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext db) => new(
        db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
        new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
        new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
        new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
        new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());

    [Fact]
    public async Task L850_And_L851_TripLogHistory_ShouldBlockArrivalDeleteWhenSettledAndUpdateFlags()
    {
        await using var db = CreateDbContext();
        var svc = CreateFleetService(db);

        var settled = await svc.UpsertTripLogTrackingHistoryLegacyAsync(new UpsertTripLogTrackingHistoryLegacyRequest(
            0, 1, "OPERATIVA", "BIT-LIQ-1", 101, "T-01", "R-01", "PEDRO SOTO", "NORTE", "C-1", "CP-1",
            "CARGADO", false, true, "FINALIZADA", 125000m, DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(-1), "ops"));
        settled.IsSuccess.Should().BeTrue();

        var blocked = await svc.RemoveTripLogRealArrivalLegacyAsync(1, settled.Value!.Id, "ops");
        blocked.IsSuccess.Should().BeFalse();
        blocked.ErrorCode.Should().Be("BITACORA_LIQUIDATED");

        var logistica = await svc.UpsertTripLogTrackingHistoryLegacyAsync(new UpsertTripLogTrackingHistoryLegacyRequest(
            0, 1, "LOGISTICA", "BIT-LOG-2", 102, "T-02", "R-02", "JUAN DIAZ", "BAJIO", "C-2", "CP-2",
            "VACIO", true, false, "FINALIZADA", 98000m, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow, "ops"));
        logistica.IsSuccess.Should().BeTrue();

        var ev = await svc.UpdateTripLogStageFlagLegacyAsync(
            new UpdateTripLogStageFlagLegacyRequest(1, logistica.Value!.Id, true, "ops"), "EVIDENCIA");
        ev.IsSuccess.Should().BeTrue();
        ev.Value!.HasOrderEvidence.Should().BeTrue();

        var cleared = await svc.RemoveTripLogRealArrivalLegacyAsync(1, logistica.Value.Id, "ops");
        cleared.IsSuccess.Should().BeTrue();
        cleared.Value!.RealArrivalUtc.Should().BeNull();
        cleared.Value.Status.Should().Be("EN_RUTA");
    }

    [Fact]
    public async Task L852_YardMovementsHistory_ShouldFilterAndAggregateFooterTotal()
    {
        await using var db = CreateDbContext();
        var svc = CreateFleetService(db);

        await svc.UpsertYardMovementHistoryLegacyAsync(new UpsertYardMovementHistoryLegacyRequest(
            0, 1, "PAT-1", DateTime.UtcNow, "T-5", "LUIS", "PATIO A", "ANDEN 2", "C-9", "ACOMODO", 350m, "AUTO", "Sin novedad", "patio"));
        await svc.UpsertYardMovementHistoryLegacyAsync(new UpsertYardMovementHistoryLegacyRequest(
            0, 1, "PAT-2", DateTime.UtcNow, "T-6", "MARIO", "ANDEN 2", "PATIO B", "C-10", "SALIDA", 450m, "AUTO", "OK", "patio"));

        var res = await svc.QueryYardMovementHistoryLegacyAsync(1, businessUnit: "AUTO");
        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalMovements.Should().Be(2);
        res.Value.TotalAmount.Should().Be(800m);
    }
}
