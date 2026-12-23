using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01183TelemetryAndPreInvoicesTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01183_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        new CreateUnitValidator(),
        new UpdateUnitValidator(),
        new CreateCompanyValidator(),
        new UpdateCompanyValidator());

    private static InvoiceService CreateInvoiceService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IPacTimbradoService>());

    [Fact]
    public async Task L980_To_L984_ExtendedAvlPositionsAndGpsTelemetry_ShouldFilterExportAndTrackEngineMetrics()
    {
        await using var ctx = CreateDbContext();
        var fleet = CreateFleetService(ctx);
        var today = DateTime.UtcNow.Date;

        await fleet.SaveAvlAssetPositionExtendedLegacyAsync(new(
            null, 1, 10, "TR-183", "TRACTOCAMION", 1, "BASE MTY", "SAMSARA", "CONECTADO", "EN_RUTA", true, 82m, "KM 45 Carretera 57", 25.5m, -100.2m, "LightBlue", "BIT-183", "Juan Op", "CAJ-18", "MTY - NLD", "Cliente 1", "mon"));
        await fleet.SaveAvlAssetPositionExtendedLegacyAsync(new(
            null, 1, 11, "CAJ-184", "REMOLQUE", 2, "BASE NLD", "TRAILGPS", "DESCONECTADO", "DETENIDO", false, 0m, "Patio NLD", 27.4m, -99.5m, "#", "", "", "", "", "", "mon"));

        // BrwPosicionDeActivos_2 initial load omits rows while preserving dropdown lists
        var initLoad = await fleet.QueryAvlAssetPositionsExtendedLegacyAsync(1, isInitialLoad: true);
        initLoad.Value!.AvailableAssetTypes.Should().BeEquivalentTo(new[] { "REMOLQUE", "TRACTOCAMION" });
        initLoad.Value.AvailableBases.Should().BeEquivalentTo(new[] { "BASE MTY", "BASE NLD" });
        initLoad.Value.Rows.Should().BeEmpty();

        var v2Filtered = await fleet.QueryAvlAssetPositionsExtendedLegacyAsync(1, minSpeedKmH: 50m, baseId: 1, assetType: "TRACTOCAMION");
        v2Filtered.Value!.Rows.Should().ContainSingle(r => r.AssetName == "TR-183" && r.BitacoraFolio == "BIT-183" && r.DriverName == "Juan Op");

        (await fleet.ExportAvlAssetPositionsExtendedLegacyAsync(1, assetName: "INEXISTENTE")).ErrorCode.Should().Be("NO_ROWS_TO_EXPORT");
        (await fleet.ExportAvlAssetPositionsExtendedLegacyAsync(1, providerName: "SAMSARA")).Value!.Should().HaveCount(1);

        // L983 & L984
        await fleet.SaveFleetGpsTelemetryPingLegacyAsync(new(1, 10, "TR-183", "DEV-183", "SAMSARA", 25.6, -100.3, 88.5, 180.0, "Ramos Arizpe", true, true, 125400.5, 68.0, 1550, 13.9, today, "gps"));
        var panicLive = await fleet.QueryFleetGpsLivePositionsLegacyAsync(1, onlyPanic: true);
        panicLive.Value!.Should().ContainSingle(p => p.UnitEconomicNumber == "TR-183" && p.IsMoving && p.PanicButtonPressed);

        var history = await fleet.QueryFleetEngineTelemetryHistoryLegacyAsync(1, unitEconomicNumber: "TR-183", startDateUtc: today);
        history.Value!.Should().ContainSingle(h => h.OdometerKm == 125400.5 && h.FuelLevelPercent == 68.0 && h.EngineRpm == 1550);
    }

    [Fact]
    public async Task L985_PendingPreInvoicesList_ShouldIgnoreMaskFilterAllColumnsAndAllowDeleteOnlyWhenPrefacturado()
    {
        await using var ctx = CreateDbContext();
        var inv = CreateInvoiceService(ctx);
        var today = DateTime.UtcNow.Date;

        var pf1 = new PendingStampPreInvoiceRecord
        {
            CompanyId = 1,
            CustomerId = 30,
            ClientChannel = "GENERAL",
            Serie = "PF",
            Folio = "9001",
            CustomerName = "Automotriz Norte",
            CustomerRfc = "ANO010101AAA",
            OriginCity = "Monterrey",
            DestinationCity = "Laredo",
            OriginDistributor = "D1",
            DestinationDistributor = "D2",
            IssueDateUtc = today,
            BaseAmount = 10000m,
            TotalAmount = 10000m,
            Status = "PREFACTURADO",
            CreatedBy = "facturista1"
        };
        var pf2 = new PendingStampPreInvoiceRecord
        {
            CompanyId = 1,
            CustomerId = 30,
            ClientChannel = "GENERAL",
            Serie = "PF",
            Folio = "9002",
            CustomerName = "Automotriz Norte",
            CustomerRfc = "ANO010101AAA",
            OriginCity = "Saltillo",
            DestinationCity = "Silao",
            OriginDistributor = "D3",
            DestinationDistributor = "D4",
            IssueDateUtc = today,
            BaseAmount = 15000m,
            TotalAmount = 15000m,
            Status = "TIMBRADO",
            CreatedBy = "facturista2"
        };
        ctx.PendingStampPreInvoiceRecords.AddRange(pf1, pf2);
        await ctx.SaveChangesAsync();

        // Ignores empty placeholder "__/__/____"
        var allMasked = await inv.QueryPendingPreInvoicesListLegacyAsync(1, dateFilter: "__/__/____", status: "PREFACTURADO", modifiedBy: "facturista1");
        allMasked.Value!.Should().ContainSingle(r => r.Folio == "9001" && r.ShowDeleteButton);

        (await inv.CancelPendingPreInvoiceLegacyAsync(1, pf2.Id, "admin")).ErrorCode.Should().Be("SOLO_PREFACTURADO_CANCELABLE");
        var cancelOk = await inv.CancelPendingPreInvoiceLegacyAsync(1, pf1.Id, "admin");
        cancelOk.IsSuccess.Should().BeTrue();
        (await inv.QueryPendingPreInvoicesListLegacyAsync(1, folio: "9001")).Value!.Should().BeEmpty();
    }
}
