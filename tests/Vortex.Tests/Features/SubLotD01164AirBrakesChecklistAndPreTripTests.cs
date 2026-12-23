using System;
using System.Collections.Generic;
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

public class SubLotD01164AirBrakesChecklistAndPreTripTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01164_WsFleet_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L866_TrailerAirBrakes_ShouldRejectOutOfToleranceStrokeOrLeak()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var wsSvc = new WorkshopService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

        var failed = await wsSvc.UpsertTrailerAirBrakeInspectionLegacyAsync(new UpsertTrailerAirBrakeInspectionLegacyRequest(
            0, 1, "FA-01", "R-10", DateTime.UtcNow, "ING. RUIZ", 55m, 40m, 8m, 8m, 1.5m, "taller"));
        failed.IsSuccess.Should().BeTrue();
        failed.Value!.Nom068Compliant.Should().BeFalse();
        failed.Value.Verdict.Should().Be("RECHAZADO");

        var passed = await wsSvc.UpsertTrailerAirBrakeInspectionLegacyAsync(new UpsertTrailerAirBrakeInspectionLegacyRequest(
            0, 1, "FA-02", "R-11", DateTime.UtcNow, "ING. RUIZ", 38m, 39m, 9m, 9m, 0.8m, "taller"));
        passed.Value!.Nom068Compliant.Should().BeTrue();
        passed.Value.Verdict.Should().Be("APROBADO");
    }

    [Fact]
    public async Task L867_And_L868_ChecklistAndPreTripOrder_ShouldBlockEmptyActivitiesAndCreateMixedOrder()
    {
        await using var db = CreateDbContext();
        var fleetSvc = new FleetMasterService(
            db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());

        var chk = await fleetSvc.UpsertChecklistInspectionSummaryLegacyAsync(new UpsertChecklistInspectionSummaryLegacyRequest(
            0, 1, "CHK-01", "T-01", "M. PEREZ", "J. SOTO", DateTime.UtcNow, 15, 3, "Fallas en luces y frenos", "insp"));
        chk.Value!.OverallVerdict.Should().Be("RECHAZADO");

        var followUp = await fleetSvc.UpsertPreTripInspectionFollowUpLegacyAsync(new UpsertPreTripInspectionFollowUpLegacyRequest(
            0, 1, 88, "T-01", 10, 20, "", "Pendiente revision", "ops"));
        followUp.Value!.TaskDisablingStatus.Should().Be(1);

        var emptyGen = await fleetSvc.GeneratePreTripMaintenanceOrderLegacyAsync(
            new GeneratePreTripMaintenanceOrderLegacyRequest(1, followUp.Value.Id, new List<string>(), "ops"));
        emptyGen.IsSuccess.Should().BeFalse();
        emptyGen.ErrorCode.Should().Be("NO_INSPECTION_ACTIVITIES");

        var created = await fleetSvc.GeneratePreTripMaintenanceOrderLegacyAsync(
            new GeneratePreTripMaintenanceOrderLegacyRequest(1, followUp.Value.Id, new List<string> { "LUCES", "FRENOS" }, "ops"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.WorkshopId.Should().Be(15);
        created.Value.OrderType.Should().Be("MIXTA");
        created.Value.OrderStatus.Should().Be("ABIERTA");
        created.Value.TaskDisablingStatus.Should().Be(2);
    }
}
