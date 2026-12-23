using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01169OrderContainersDeviationsColdChainAndCfdiTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01169B_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L898_And_L899_OrderContainerPermissionAndRouteDeviationLocks_ShouldBeEnforced()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var created = await gov.SaveAssignmentOrderContainerEditLegacyAsync(new(
            1, 310, 910, "TR-40", "DO-12", "C1", "C2", true, "MSCU1234567", "40HC", "SEL-99", "PED-01", 21500m,
            "EN_TRANSITO", false, "Alta inicial sin permiso de cambio posterior", "dispatch"));
        created.IsSuccess.Should().BeTrue();

        var forbiddenEdit = await gov.SaveAssignmentOrderContainerEditLegacyAsync(new(
            1, 310, 910, "TR-40", "DO-12", "C1", "C2", true, "MSCU7654321", "40HC", "SEL-99", "PED-01", 22000m,
            "EN_TRANSITO", false, "Intento bloqueado", "dispatch"));
        forbiddenEdit.IsSuccess.Should().BeFalse();
        forbiddenEdit.ErrorCode.Should().Be("ORDER_STATUS_EDIT_FORBIDDEN");

        var rebuilt = await gov.RebuildAssignmentCartaPortePdfLegacyAsync(1, created.Value!.Id, "cfdi-user");
        rebuilt.IsSuccess.Should().BeTrue();
        rebuilt.Value!.CartaPortePdfRebuildCount.Should().Be(1);
        rebuilt.Value.RebuiltByUser.Should().Be("cfdi-user");

        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());

        var oversize = await fleet.SaveAssignmentRouteDeviationLegacyAsync(new(
            1, 310, "VJ-310", "MTY-LAREDO", "MTY-COLOMBIA", "Cierre federal", 35m, 850m,
            40, 20, 20, 0, false, "coord", null, "dispatch"));
        oversize.IsSuccess.Should().BeFalse();

        var fullCapacity = await fleet.SaveAssignmentRouteDeviationLegacyAsync(new(
            1, 310, "VJ-310", "MTY-LAREDO", "MTY-COLOMBIA", "Cierre federal", 35m, 850m,
            20, 20, 20, 20, true, "coord", null, "dispatch"));
        fullCapacity.IsSuccess.Should().BeTrue();
        fullCapacity.Value!.ContainerCapacityLockFlag.Should().Be("C");

        var lockedBitacora = await fleet.SaveAssignmentRouteDeviationLegacyAsync(new(
            1, 310, "VJ-310", "MTY-LAREDO", "MTY-NUEVO", "Otro desvio", 12m, 100m,
            20, 20, 0, 0, false, "coord", null, "dispatch"));
        lockedBitacora.IsSuccess.Should().BeFalse();
        lockedBitacora.ErrorCode.Should().Be("BITACORA_LOCKED");
    }

    [Fact]
    public async Task L900_And_L901_ColdChainExcursionsAndCfdiStampingMonitor_ShouldComputeAlertsAndAverages()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var okReading = await gov.RecordColdChainTemperatureReadingLegacyAsync(new(
            1, "FO-100", "THK-01", "TR-10", "RM-10", "Pedro Gomez", "Carne Congelada", "CONGELADO", -18m, -17.5m, 80m, 2.5m, "telemetria"));
        okReading.IsSuccess.Should().BeTrue();
        okReading.Value!.HasActiveThermalExcursion.Should().BeFalse();
        okReading.Value.ColdChainStatus.Should().Be("EN_RANGO");

        var alertReading = await gov.RecordColdChainTemperatureReadingLegacyAsync(new(
            1, "FO-101", "THK-02", "TR-11", "RM-11", "Mario Perez", "Biologicos", "REFRIGERADO", 4m, 9.2m, 65m, 2.5m, "telemetria"));
        alertReading.IsSuccess.Should().BeTrue();
        alertReading.Value!.HasActiveThermalExcursion.Should().BeTrue();
        alertReading.Value.ColdChainStatus.Should().Be("ALERTA_TERMICA");

        var coldSummary = await gov.QueryColdChainTemperatureMonitorLegacyAsync(1, null, true, null);
        coldSummary.IsSuccess.Should().BeTrue();
        coldSummary.Value!.ActiveExcursionCount.Should().Be(1);
        coldSummary.Value.Items.Should().ContainSingle(i => i.AssignmentOrderFolio == "FO-101");

        var inv = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        var now = DateTime.UtcNow.Date.AddHours(10);

        await inv.RecordCfdiStampingAttemptLegacyAsync(new(
            1, "TX-001", "F-5001", "Finkok", now, 120, "200", string.Empty, string.Empty, "cfdi"));
        await inv.RecordCfdiStampingAttemptLegacyAsync(new(
            1, "TX-002", "F-5002", "Finkok", now.AddMinutes(5), 380, "401", "ERROR_PAC", "Sello vencido", "cfdi"));

        var invalidRange = await inv.QueryCfdiStampingMonitorLegacyAsync(1, now.AddDays(2), now, null, null);
        invalidRange.IsSuccess.Should().BeFalse();
        invalidRange.ErrorCode.Should().Be("INVALID_DATE_RANGE");

        var cfdiSummary = await inv.QueryCfdiStampingMonitorLegacyAsync(1, null, null, null, null);
        cfdiSummary.IsSuccess.Should().BeTrue();
        cfdiSummary.Value!.TotalTransactions.Should().Be(2);
        cfdiSummary.Value.StampedCount.Should().Be(1);
        cfdiSummary.Value.ErrorCount.Should().Be(1);
        cfdiSummary.Value.AverageLatencyMs.Should().Be(250m);
    }
}
