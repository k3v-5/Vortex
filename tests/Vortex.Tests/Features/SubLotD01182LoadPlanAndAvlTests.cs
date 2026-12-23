using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01182LoadPlanAndAvlTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01182_{Guid.NewGuid():N}")
            .Options);

    private static AssignmentOrderService CreateOrderService(VortexDbContext ctx) => new(
        ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);

    private static TreasuryService CreateTreasuryService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        new CreateUnitValidator(),
        new UpdateUnitValidator(),
        new CreateCompanyValidator(),
        new UpdateCompanyValidator());

    [Fact]
    public async Task L974_L975_LoadPlanOrderGeneration_ShouldEnforceGuardsReplicateDatesAndValidateLoadConfirmation()
    {
        await using var ctx = CreateDbContext();
        var svc = CreateOrderService(ctx);
        ctx.Units.AddRange(
            new Unit(1, "CAJ-100", "VIN100", "PL100", "Wabash", 2022, "REMOLQUE", 1),
            new Unit(2, "TR-100", "VIN101", "PL101", "Freightliner", 2023, "TRACTOCAMION", 1));
        await ctx.SaveChangesAsync();

        var baseLoad = new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc); // Friday

        (await svc.GenerateLoadPlanOrdersLegacyAsync(new(
            1, 10, "CONV-10", 5, "Cliente Plan", "MTY", "NLD", "CAJ-100", "TR-100", baseLoad, baseLoad.AddDays(1), 2, "dias", 1, "", false)))
            .ErrorCode.Should().Be("MISSING_DAY_SELECTION");

        (await svc.GenerateLoadPlanOrdersLegacyAsync(new(
            1, 0, "CONV-10", 5, "Cliente Plan", "MTY", "NLD", "CAJ-100", "TR-100", baseLoad, baseLoad.AddDays(1), 2, "dias", 1, "DOMINGO", false)))
            .ErrorCode.Should().Be("MISSING_AGREEMENT");

        (await svc.GenerateLoadPlanOrdersLegacyAsync(new(
            1, 10, "CONV-10", 5, "Cliente Plan", "MTY", "NLD", "CAJ-BAD", "TR-100", baseLoad, baseLoad.AddDays(1), 2, "dias", 1, "DOMINGO", false, ValidateEquipmentCatalog: true)))
            .ErrorCode.Should().Be("TRAILER_NOT_FOUND");

        (await svc.GenerateLoadPlanOrdersLegacyAsync(new(
            1, 10, "CONV-10", 5, "Cliente Plan", "MTY", "NLD", "CAJ-100", "TR-100", baseLoad, baseLoad.AddDays(1), 2, "dias", 1, "DOMINGO", false, ValidateEquipmentCatalog: true, IsEquipmentDispatchable: false)))
            .ErrorCode.Should().Be("EQUIPMENT_NOT_DISPATCHABLE");

        (await svc.GenerateLoadPlanOrdersLegacyAsync(new(
            1, 10, "CONV-10", 5, "Cliente Plan", "MTY", "NLD", "CAJ-100", "TR-100", baseLoad, baseLoad.AddDays(1), 2, "dias", 1, "DOMINGO", false, ValidateEquipmentCatalog: true, ValidateClientCredit: true, ClientCreditValid: false)))
            .ErrorCode.Should().Be("CREDIT_LIMIT_EXCEEDED");

        // Skip Saturday & Sunday when advancing from Friday -> 2nd order lands on Monday Dec 7
        var gen = await svc.GenerateLoadPlanOrdersLegacyAsync(new(
            1, 10, "CONV-10", 5, "Cliente Plan", "MTY", "NLD", "CAJ-100", "TR-100", baseLoad, baseLoad.AddDays(1), 2, "dias", 1, "SABADO,DOMINGO", false, ValidateEquipmentCatalog: true, ValidateClientCredit: true, ClientCreditValid: true, PerformedBy: "ops"));
        gen.IsSuccess.Should().BeTrue();
        gen.Value!.Orders.Should().HaveCount(2);
        gen.Value.Orders[1].LoadAppointmentUtc.Date.Should().Be(new DateTime(2026, 12, 7));

        int id1 = gen.Value.Orders[0].Id;
        int id2 = gen.Value.Orders[1].Id;

        (await svc.SaveLoadPlanOrderInlineLegacyAsync(new(
            1, id1, baseLoad, baseLoad.AddDays(1), null, "", null, null, null, null, null, null, null, ValidateLoadRequired: true)))
            .ErrorCode.Should().Be("EMPTY_LOAD_REFERENCE");

        var saved1 = await svc.SaveLoadPlanOrderInlineLegacyAsync(new(
            1, id1, baseLoad, baseLoad.AddDays(1), null, "LC-999", "SL1", "SH1", "SU1", "PO-1", "OTM-1", "CAJ-100", "TR-100", ValidateLoadRequired: true));
        saved1.IsSuccess.Should().BeTrue();
        saved1.Value!.FolioOtm.Should().Be("OTM-1");

        (await svc.SaveLoadPlanOrderInlineLegacyAsync(new(
            1, id2, baseLoad, baseLoad.AddDays(1), null, "LC-999", null, null, null, null, null, null, null)))
            .ErrorCode.Should().Be("DUPLICATE_LOAD_CONFIRMATION");

        var del = await svc.DeleteLoadPlanOrdersLegacyAsync(1, new[] { id2 }, "ops");
        del.Value.Should().Be(1);
    }

    [Fact]
    public async Task L976_To_L979_CalendarPoliciesAndAvlPositions_ShouldAggregateFilterAndClassify()
    {
        await using var ctx = CreateDbContext();
        var orders = CreateOrderService(ctx);
        var treasury = CreateTreasuryService(ctx);
        var fleet = CreateFleetService(ctx);
        var day = new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Utc);

        await orders.SaveLoadPlanCalendarEntryLegacyAsync(new(
            null, 1, day, "EXPORTACION", "Cliente A", "DEDICADO", "FRIO", "MTY", "LDO", "CAJ-1", "LC-1", "PU-1", "TR-1", "Op 1", "ACTIVO", "#D9EDF7", "plan"));
        await orders.SaveLoadPlanCalendarEntryLegacyAsync(new(
            null, 1, day, "IMPORTACION", "Cliente B", "SPOT", "SECO", "LDO", "MTY", "CAJ-2", "LC-2", "PU-2", "TR-2", "Op 2", "PENDIENTE", "#FFFFFF", "plan"));

        var cal = await orders.QueryLoadPlanCalendarSummaryLegacyAsync(1, day);
        cal.Value!.TripTypes.Should().BeEquivalentTo(new[] { "EXPORTACION", "IMPORTACION" });
        cal.Value.Days.Should().ContainSingle(d => d.DateUtc == day.Date && d.TotalCount == 2 && d.ActiveCount == 1);

        var grid = await orders.QueryLoadPlanCalendarGridLegacyAsync(1, day, status: "ACTIVO", businessLine: "DEDICADO");
        grid.Value!.Should().ContainSingle(x => x.RowColor == "#D9EDF7" && x.ClientName == "Cliente A");

        ctx.JournalVouchers.AddRange(
            new JournalVoucher { CompanyId = 1, FiscalYear = 2026, PeriodNumber = 12, VoucherType = "DIARIO", Series = "DR", Folio = 10, Concept = "Poliza Cuadrada", TotalDebits = 1500m, TotalCredits = 1500m, IsBalanced = true, Status = "PUBLICADA", SourceModule = "BILLING" },
            new JournalVoucher { CompanyId = 1, FiscalYear = 2026, PeriodNumber = 12, VoucherType = "EGRESO", Series = "EG", Folio = 11, Concept = "Poliza Descuadrada", TotalDebits = 2000m, TotalCredits = 1800m, IsBalanced = false, Status = "BORRADOR", SourceModule = "TREASURY" });
        await ctx.SaveChangesAsync();

        var polSummary = await treasury.QueryAccountingPoliciesBrowseLegacyAsync(1, fiscalYear: 2026, onlyUnbalanced: true);
        polSummary.Value!.UnbalancedCount.Should().Be(1);
        polSummary.Value.Policies.Should().ContainSingle(p => p.Folio == 11 && !p.IsBalanced);

        await fleet.SaveAvlAssetLastPositionLegacyAsync(new(null, 1, 10, "TR-888", true, "Autopista 57 KM 90", 25.6m, -100.3m, "LightSalmon", 2, 4, 15m, day, "mon"));
        await fleet.SaveAvlAssetLastPositionLegacyAsync(new(null, 1, 11, "TR-889", false, "Patio Monterrey", 25.7m, -100.2m, "#", 0, 5, 50m, day, "mon"));

        var avlOn = await fleet.QueryAvlAssetLastPositionsLegacyAsync(1, ignitionState: 1, maxDistanceKm: 20m);
        avlOn.Value!.Should().ContainSingle(p => p.AssetName == "TR-888" && p.AlertSeverity == "PANIC");
    }
}
