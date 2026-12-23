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

public class SubLotD01155AvailabilityMonitoringAndYardTests
{
    private static VortexDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"VortexD01155Avail_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static FleetMasterService CreateFleetService(VortexDbContext db, int companyId = 1)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new FleetMasterService(
            db, policyMock.Object, tenantMock.Object, NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());
    }

    [Fact]
    public async Task L815AndL816_TrailerAndTractorMonitoring_ShouldFilterByGroupAndPreserveRowColor()
    {
        await using var db = CreateDb();
        var svc = CreateFleetService(db);

        await svc.UpsertUnitMonitoringSnapshotLegacyAsync(new UpsertFleetUnitMonitoringLegacyRequest(
            1, 10, "CAJA SECA 53", "REMOLQUE", "CAJA SECA", "REM-5301", null, "CLIENTE ALPHA",
            null, "MONTERREY", "LAREDO", new DateTime(2026, 11, 20), null, "#FFDDAA", "CARGADO", "admin"));

        await svc.UpsertUnitMonitoringSnapshotLegacyAsync(new UpsertFleetUnitMonitoringLegacyRequest(
            1, 20, "TRACTOS FULL", "TRACTO", "FORANEO", "TR-401", "Mario Lopez", "CLIENTE BETA",
            "MTY-CDMX", "MONTERREY", "CDMX", new DateTime(2026, 11, 19), new DateTime(2026, 11, 21), "#CCE5FF", "EN RUTA", "admin"));

        var trailers = await svc.QueryTrailerAvailabilityMonitoringLegacyAsync(1, unitGroupId: 10);
        trailers.IsSuccess.Should().BeTrue();
        trailers.Value!.UnitGroups.Should().ContainSingle(g => g.UnitGroupId == 10);
        trailers.Value.Rows.Should().ContainSingle(r => r.EconomicNumber == "REM-5301" && r.RowColorHex == "#FFDDAA");

        var tractors = await svc.QueryTractorAvailabilityMonitoringLegacyAsync(1, classification: "FORANEO", operatorName: "Mario");
        tractors.IsSuccess.Should().BeTrue();
        tractors.Value!.Rows.Should().ContainSingle(r => r.EconomicNumber == "TR-401" && r.RowColorHex == "#CCE5FF");
    }

    [Fact]
    public async Task L817_UnitAvailabilityYard_ShouldGateFollowUpByConfiguredHoursAndSupportBatchZonesComments()
    {
        await using var db = CreateDb();
        var svc = CreateFleetService(db);
        var today = new DateTime(2026, 11, 26);

        await svc.SaveUnitAvailabilityFollowUpWindowConfigLegacyAsync(new SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest(
            1, "08:00", "11:00", "16:00", "19:00", "admin"));

        await svc.UpdateUnitAvailabilityZonesBatchLegacyAsync(new UpdateUnitAvailabilityZonesBatchLegacyRequest(
            1, ["TR-100", "TR-101"], today, "PATIO NORTE", false, "Coord. Elena", "admin"));

        await svc.UpdateUnitAvailabilityCommentsBatchLegacyAsync(new UpdateUnitAvailabilityCommentsBatchLegacyRequest(
            1, ["TR-100"], today, "Lista para enganche", false, "Coord. Elena", "admin"));

        var blockedOutsideWindow = await svc.RegisterUnitAvailabilityFollowUpLegacyAsync(new RegisterUnitAvailabilityFollowUpLegacyRequest(
            1, "TR-100", today, "INICIO", "DISPONIBLE", false, "13:30", "Coord. Elena", "admin"));
        blockedOutsideWindow.IsSuccess.Should().BeFalse();
        blockedOutsideWindow.ErrorCode.Should().Be("WINDOW_CLOSED");

        var allowedStart = await svc.RegisterUnitAvailabilityFollowUpLegacyAsync(new RegisterUnitAvailabilityFollowUpLegacyRequest(
            1, "TR-100", today, "INICIO", "DISPONIBLE", false, "09:15", "Coord. Elena", "admin"));
        allowedStart.IsSuccess.Should().BeTrue();
        allowedStart.Value!.FollowUpStatusStart.Should().Be("DISPONIBLE");

        var clearZone = await svc.UpdateUnitAvailabilityZonesBatchLegacyAsync(new UpdateUnitAvailabilityZonesBatchLegacyRequest(
            1, ["TR-101"], today, null, true, "Coord. Elena", "admin"));
        clearZone.IsSuccess.Should().BeTrue();
        clearZone.Value![0].ZoneName.Should().BeNull();

        var grid = await svc.QueryUnitAvailabilityGridLegacyAsync(1, simulatedTimeOfDayHm: "17:00");
        grid.IsSuccess.Should().BeTrue();
        grid.Value!.IsStartWindowOpen.Should().BeFalse();
        grid.Value.IsFinalWindowOpen.Should().BeTrue();
        grid.Value.Rows.Should().HaveCount(2);
    }
}
