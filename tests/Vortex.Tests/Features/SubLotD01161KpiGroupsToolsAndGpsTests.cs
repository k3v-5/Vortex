using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01161KpiGroupsToolsAndGpsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01161_GovWs_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L848_And_L853_KpiGroupsAndGpsHistory_ShouldGroupChartsAndComputeStopsAndBounds()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var svc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        await svc.SaveKpiChartGroupPermissionLegacyAsync(new SaveKpiChartGroupPermissionLegacyRequest(
            0, 1, 3, "Operaciones", 10, "KPI_VIAJES", "Viajes Mensuales", 1, "admin"));
        await svc.SaveKpiChartGroupPermissionLegacyAsync(new SaveKpiChartGroupPermissionLegacyRequest(
            0, 1, 3, "Operaciones", 10, "KPI_DIESEL", "Consumo Diesel", 2, "admin"));

        var groups = await svc.ListKpiChartGroupsForUserLegacyAsync(1, 10, groupId: 3);
        groups.IsSuccess.Should().BeTrue();
        groups.Value.Should().ContainSingle(g => g.GroupId == 3 && g.Charts.Count == 2);

        await svc.RecordGpsUnitPositionLegacyAsync(new RecordGpsUnitPositionLegacyRequest(
            1, 44, "T-44", 1200, "BIT-1200", DateTime.UtcNow.AddMinutes(-20), 21.1234m, -101.5678m, "ON", 78m, 90));
        await svc.RecordGpsUnitPositionLegacyAsync(new RecordGpsUnitPositionLegacyRequest(
            1, 44, "T-44", 1200, "BIT-1200", DateTime.UtcNow.AddMinutes(-10), 20.5000m, -100.2000m, "OFF", 0m, 0));

        var gps = await svc.QueryGpsUnitPositionHistoryLegacyAsync(1, 44, bitacoraId: 1200, timeWindowHours: 24);
        gps.IsSuccess.Should().BeTrue();
        gps.Value!.PositionCount.Should().Be(2);
        gps.Value.StoppedPointsCount.Should().Be(1);
        gps.Value.MinLatitude.Should().Be(20.5000m);
        gps.Value.MaxLatitude.Should().Be(21.1234m);
    }

    [Fact]
    public async Task L849_AssignedTools_ShouldEnforcePartialAndFullReturnMovementTypesAndBounds()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var svc = new WorkshopService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

        var loan = await svc.UpsertAssignedToolLoanLegacyAsync(new UpsertAssignedToolLoanLegacyRequest(
            0, 1, 200, "MECANICO 1", 1, 55, "Llave Torque 1/2", "BIT-9", "R-22", DateTime.UtcNow, 4m, "almacen"));
        loan.IsSuccess.Should().BeTrue();
        loan.Value!.PendingReturnQty.Should().Be(4m);

        var badOver = await svc.ReturnAssignedToolLegacyAsync(new ReturnAssignedToolLegacyRequest(1, loan.Value.Id, 5m, "almacen"));
        badOver.IsSuccess.Should().BeFalse();
        badOver.ErrorCode.Should().Be("INVALID_RETURN_QUANTITY");

        var partial = await svc.ReturnAssignedToolLegacyAsync(new ReturnAssignedToolLegacyRequest(1, loan.Value.Id, 1m, "almacen"));
        partial.IsSuccess.Should().BeTrue();
        partial.Value!.PendingReturnQty.Should().Be(3m);
        partial.Value.LastMovementType.Should().Be(3);

        var full = await svc.ReturnAssignedToolLegacyAsync(new ReturnAssignedToolLegacyRequest(1, loan.Value.Id, 3m, "almacen"));
        full.IsSuccess.Should().BeTrue();
        full.Value!.PendingReturnQty.Should().Be(0m);
        full.Value.LastMovementType.Should().Be(2);
    }
}
