using System;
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

public class SubLotD01179DispatchQueueAndValidationTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01179B_{Guid.NewGuid():N}")
            .Options);

    private static AssignmentOrderService CreateAssignmentService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        NullLogger<AssignmentOrderService>.Instance);

    [Fact]
    public async Task L960_And_L961_DispatchQueue_ShouldMapAllLegacyNegativeGuardsRollbackAndDeleteWordMinimum()
    {
        await using var ctx = CreateDbContext();
        var svc = CreateAssignmentService(ctx);

        var noAgreement = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-1", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", HasAgreement: false));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, noAgreement.Value!.Id)).ErrorCode.Should().Be("MISSING_AGREEMENT");

        var noSegments = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-2", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", HasTollSegments: false));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, noSegments.Value!.Id)).ErrorCode.Should().Be("MISSING_ROUTE_SEGMENTS");

        var inShop = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-3", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", UnitStateFlag: "TALLER"));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, inShop.Value!.Id)).ErrorCode.Should().Be("UNIT_IN_WORKSHOP");

        var onTrip = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-4", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", UnitStateFlag: "EN_VIAJE"));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, onTrip.Value!.Id)).ErrorCode.Should().Be("UNIT_ALREADY_ON_TRIP");

        var drvInc = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-5", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", DriverStateFlag: "TITULAR_INCIDENCIA"));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, drvInc.Value!.Id)).ErrorCode.Should().Be("PRIMARY_DRIVER_INCIDENT");

        var noTrailer = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-6", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", HasTrailer1: false));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, noTrailer.Value!.Id)).ErrorCode.Should().Be("MISSING_TRAILER");

        var teamInc = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-7", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", DriverStateFlag: "TEAM_INCIDENCIA"));
        (await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, teamInc.Value!.Id)).ErrorCode.Should().Be("TEAM_DRIVER_INCIDENT");

        var mismatch = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-8", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", PreviousTripLastDestination: "SALTILLO"));
        var mRes = await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, mismatch.Value!.Id);
        mRes.ErrorCode.Should().Be("ORIGIN_MISMATCH_PREVIOUS_DESTINATION");
        mRes.Error.Should().Contain("[SALTILLO]");

        var rollback = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-9", "Cliente A", "MTY", "Laredo", "EXPO", 10, 100, "T-1", MissingCartaPorteInfo: true, HasTollsCostRows: false));
        (await svc.ProgramDispatchOrderLegacyAsync(1, rollback.Value!.Id, validateTollsCostRule: true)).ErrorCode.Should().Be("NO_TOLLS_ON_SEGMENTS");
        var rbExec = await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, rollback.Value!.Id);
        rbExec.ErrorCode.Should().Be("MISSING_CARTA_PORTE_ROLLBACK");

        var cleared = await svc.ClearTeamFromDispatchOrderLegacyAsync(1, rollback.Value!.Id, "despachador");
        cleared.Value!.TeamId.Should().Be(0);
        cleared.Value.ShowCrossingDropdown.Should().BeFalse();

        var shortDel = await svc.DeletePendingDispatchOrderLegacyAsync(1, rollback.Value!.Id, "muy corto", "despachador");
        shortDel.ErrorCode.Should().Be("REASON_TOO_SHORT");

        var validDel = await svc.DeletePendingDispatchOrderLegacyAsync(1, rollback.Value!.Id, "Cancelacion solicitada por el cliente final", "despachador");
        validDel.IsSuccess.Should().BeTrue();

        var ready = await svc.SavePendingDispatchQueueOrderLegacyAsync(new(1, "PED-10", "Cliente A", "MTY", "Laredo", "IMPO", 10, 100, "T-10"));
        ready.Value!.ShowCrossingDropdown.Should().BeFalse();
        var dispatched = await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, ready.Value!.Id, validateOriginContinuity: true, user: "despachador");
        dispatched.IsSuccess.Should().BeTrue();
        dispatched.Value!.DispatchStatus.Should().Be("ACTIVO");
        dispatched.Value.CartaPorteFolio.Should().StartWith("CP-");
        dispatched.Value.DieselVoucherFolio.Should().StartWith("VAL-");

        var reDispatch = await svc.ExecuteDispatchOrderAndDocsLegacyAsync(1, ready.Value!.Id);
        reDispatch.ErrorCode.Should().Be("ORDER_UNAVAILABLE");
    }
}
