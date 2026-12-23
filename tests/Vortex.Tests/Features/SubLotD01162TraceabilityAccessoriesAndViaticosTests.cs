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

public class SubLotD01162TraceabilityAccessoriesAndViaticosTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01162_GovFleet_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L854_And_L856_TraceabilityFollowUpAndViaticosTotals_ShouldMatchLegacyRules()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var govSvc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var mtto = await govSvc.UpsertUnitTraceabilityMovementLegacyAsync(new UpsertUnitTraceabilityMovementLegacyRequest(
            0, 1, 10, "MTTO", "T-01", "PREVENTIVO", "TRACTO", DateTime.UtcNow, "Taller", "Taller", "JUAN", "OK", "admin"));
        mtto.IsSuccess.Should().BeTrue();
        var mttoRoute = await govSvc.ResolveUnitTraceabilityFollowUpRouteLegacyAsync(1, mtto.Value!.Id);
        mttoRoute.Value!.HasFollowUpPicker.Should().BeFalse();
        mttoRoute.Value.Message.Should().Contain("Sin observaciones");

        var patio = await govSvc.UpsertUnitTraceabilityMovementLegacyAsync(new UpsertUnitTraceabilityMovementLegacyRequest(
            0, 1, 20, "PATIO", "T-01", "ACOMODO", "TRACTO", DateTime.UtcNow, "Patio A", "Anden 2", "JUAN", "OK", "admin"));
        var patioRoute = await govSvc.ResolveUnitTraceabilityFollowUpRouteLegacyAsync(1, patio.Value!.Id);
        patioRoute.Value!.HasFollowUpPicker.Should().BeTrue();
        patioRoute.Value.PickerKey.Should().Be("PickComentariosPatioSeguimiento");

        await govSvc.UpsertTravelExpenseReceiptHistoryLegacyAsync(new UpsertTravelExpenseReceiptHistoryLegacyRequest(
            0, 1, 501, "LUIS VEGA", "LAREDO", DateTime.UtcNow, "Alimentos", 1200m, 1000m, "AUTORIZADO", "admin"));
        await govSvc.UpsertTravelExpenseReceiptHistoryLegacyAsync(new UpsertTravelExpenseReceiptHistoryLegacyRequest(
            0, 1, 502, "LUIS VEGA", "LAREDO", DateTime.UtcNow, "Caseta", 850m, 850m, "AUTORIZADO", "admin"));

        var summary = await govSvc.QueryTravelExpenseReceiptsHistoryLegacyAsync(1, workerName: "LUIS");
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalCount.Should().Be(2);
        summary.Value.TotalReceiptAmount.Should().Be(2050m);
        summary.Value.TotalAuthorizedAmount.Should().Be(1850m);
    }

    [Fact]
    public async Task L855_UnitAccessoryHistory_ShouldGenerateQrPayloadAndFilter()
    {
        await using var db = CreateDbContext();
        var fleetSvc = new FleetMasterService(
            db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());

        var saved = await fleetSvc.UpsertUnitAccessoryHistoryLegacyAsync(new UpsertUnitAccessoryHistoryLegacyRequest(
            0, 1, "ACC-901", "T-99", "MARCO RUIZ", "Bandas, Gato Hidraulico", DateTime.UtcNow, "almacen"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.QrPayload.Should().Be("ACC-901|1|1");

        var list = await fleetSvc.QueryUnitAccessoryHistoryLegacyAsync(1, accessory: "Gato");
        list.Value.Should().ContainSingle(x => x.TransactionFolio == "ACC-901");
    }
}
