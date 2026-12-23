using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01181BillingAndPermissionsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01181_{Guid.NewGuid():N}")
            .Options);

    private static BillingAndCfdiService CreateBillingService(VortexDbContext ctx) => new(
        ctx, NullLogger<BillingAndCfdiService>.Instance, Mock.Of<ITenantPolicyProvider>());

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

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext ctx) => new(
        ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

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
    public async Task L968_ConsolidatedInvoicing_ShouldCalculateTaxesEnforceGuardsAndGenerateInvoice()
    {
        await using var ctx = CreateDbContext();
        var billing = CreateBillingService(ctx);

        var draftRes = await billing.SaveConsolidatedOrderInvoiceDraftLegacyAsync(new(
            null, 1, "101,102", 101, 15, "Cliente Consolidated", "", "", true, "fact"));
        draftRes.IsSuccess.Should().BeTrue();
        int draftId = draftRes.Value!.Id;

        (await billing.GenerateConsolidatedOrderInvoiceLegacyAsync(new(1, draftId, Array.Empty<int>(), "A", true, "fact")))
            .ErrorCode.Should().Be("MISSING_ORDER_SELECTION");
        (await billing.GenerateConsolidatedOrderInvoiceLegacyAsync(new(1, draftId, new[] { 101 }, "", true, "fact")))
            .ErrorCode.Should().Be("MISSING_SERIES");
        (await billing.GenerateConsolidatedOrderInvoiceLegacyAsync(new(1, draftId, new[] { 101 }, "A", true, "fact")))
            .ErrorCode.Should().Be("EMPTY_CONCEPTS");
        (await billing.UpdateConsolidatedOrdersBookingRefLegacyAsync(new(1, draftId, Array.Empty<int>(), "BK-1", "fact")))
            .ErrorCode.Should().Be("EMPTY_BOOKING_ORDERS");

        var afterConcept = await billing.AddConsolidatedInvoiceConceptLegacyAsync(new(
            1, draftId, null, "78101800", "E48", "Flete Terrestre", "02", 2m, 1000m, 16m, 4m, 0m, 100m, "fact"));
        afterConcept.IsSuccess.Should().BeTrue();
        afterConcept.Value!.SubtotalAmount.Should().Be(2000m);
        afterConcept.Value.IvaAmount.Should().Be(320m);
        afterConcept.Value.RetIvaAmount.Should().Be(80m);
        afterConcept.Value.DiscountAmount.Should().Be(100m);

        var emptyTax = await billing.AddConsolidatedInvoiceLocalTaxLegacyAsync(new(1, draftId, null, "", 50m, true, "fact"));
        emptyTax.ErrorCode.Should().Be("VALIDATION_ERROR");

        await billing.AddConsolidatedInvoiceLocalTaxLegacyAsync(new(1, draftId, null, "ISH Traslado", 50m, true, "fact"));
        var withRetTax = await billing.AddConsolidatedInvoiceLocalTaxLegacyAsync(new(1, draftId, null, "Imp Cedular", 20m, false, "fact"));
        withRetTax.Value!.TotalAmount.Should().Be(2170m);

        await billing.RemoveOrderFromConsolidatedDraftLegacyAsync(1, draftId, 102, "fact");
        var booked = await billing.UpdateConsolidatedOrdersBookingRefLegacyAsync(new(1, draftId, new[] { 101 }, "BK-778", "fact"));
        booked.Value!.ShippingOrderIdsCsv.Should().Be("101");
        booked.Value.BookingRef.Should().Be("BK-778");

        var gen = await billing.GenerateConsolidatedOrderInvoiceLegacyAsync(new(1, draftId, new[] { 101 }, "A", true, "fact"));
        gen.IsSuccess.Should().BeTrue();
        gen.Value!.Status.Should().Be("FACTURADO");
        gen.Value.GeneratedInvoiceFolio.Should().Be($"A-{draftId:D6}");
    }

    [Fact]
    public async Task L969_PendingB1Orders_ShouldEnforceLlcAlreadyInvoicedDefaultWindowAndPdfStorage()
    {
        await using var ctx = CreateDbContext();
        var billing = CreateBillingService(ctx);
        var today = DateTime.UtcNow.Date;

        var nonLlc = await billing.SavePendingBillingB1OrderLegacyAsync(new(
            null, 1, false, 701, "ORD-701", 20, "Cliente MX", "NACIONAL", "CARGA", today, "PENDIENTES", false, true, "pod701.pdf", 1200m, "fact"));
        var llc1 = await billing.SavePendingBillingB1OrderLegacyAsync(new(
            null, 1, true, 702, "ORD-702", 20, "Cliente USA", "USA", "CARGA", today, "PENDIENTES", false, true, "pod702.pdf", 2500m, "fact"));
        var llcOld = await billing.SavePendingBillingB1OrderLegacyAsync(new(
            null, 1, true, 703, "ORD-703", 20, "Cliente USA", "USA", "CARGA", today.AddDays(-20), "TIMBRADOS", true, false, null, 3000m, "fact"));

        var defaultWin = await billing.QueryPendingBillingB1OrdersLegacyAsync(1);
        defaultWin.Value!.EffectiveStartDateUtc.Should().Be(today.AddDays(-7));
        defaultWin.Value.ShowGenerateUsaInvoiceButton.Should().BeTrue();
        defaultWin.Value.Orders.Should().Contain(x => x.Id == llc1.Value!.Id);
        defaultWin.Value.Orders.Should().NotContain(x => x.Id == llcOld.Value!.Id);

        (await billing.GenerateUsaInvoicesB1LegacyAsync(new(1, Array.Empty<int>(), "fact"))).ErrorCode.Should().Be("EMPTY_ORDER_SELECTION");
        (await billing.GenerateUsaInvoicesB1LegacyAsync(new(1, new[] { nonLlc.Value!.Id }, "fact"))).ErrorCode.Should().Be("NON_LLC_COMPANY");
        (await billing.GenerateUsaInvoicesB1LegacyAsync(new(1, new[] { llcOld.Value!.Id }, "fact"))).ErrorCode.Should().Be("ALREADY_INVOICED_USA");

        var ok = await billing.GenerateUsaInvoicesB1LegacyAsync(new(1, new[] { llc1.Value!.Id }, "fact"));
        ok.IsSuccess.Should().BeTrue();
        ok.Value!.GeneratedCount.Should().Be(1);
        ok.Value.UpdatedOrders[0].UsaInvoicePdfStored.Should().BeTrue();
        ok.Value.UpdatedOrders[0].Status.Should().Be("TIMBRADOS");
    }

    [Fact]
    public async Task L970_L971_L972_L973_PermissionsSctAndDeletedVins_ShouldEnforceAllParityRules()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var gov = CreateGovernanceService(ctx);
        var fleet = CreateFleetService(ctx);

        ctx.CorporateBankAccounts.AddRange(
            new CorporateBankAccount { CompanyId = 1, AccountNumber = "1110001", BankName = "BBVA", Currency = "MXN", IsActive = true },
            new CorporateBankAccount { CompanyId = 1, AccountNumber = "2220002", BankName = "Chase", Currency = "USD", IsActive = true });
        await ctx.SaveChangesAsync();

        (await treasury.QueryUserBankAccountPermissionsLegacyAsync(1, "")).ErrorCode.Should().Be("MISSING_USER");
        (await treasury.AssignUserBankAccountPermissionsLegacyAsync(new(1, "tesorero", Array.Empty<int>(), false, "admin")))
            .ErrorCode.Should().Be("EMPTY_ACCOUNT_SELECTION");

        var assignAllBank = await treasury.AssignUserBankAccountPermissionsLegacyAsync(new(1, "tesorero", Array.Empty<int>(), true, "admin"));
        assignAllBank.Value!.ProcessedCount.Should().Be(2);
        assignAllBank.Value.UniverseAccounts.Should().BeEmpty();
        var removeAllBank = await treasury.RemoveUserBankAccountPermissionsLegacyAsync(new(1, "tesorero", Array.Empty<int>(), true, "admin"));
        removeAllBank.Value!.AssignedAccounts.Should().BeEmpty();

        var grpA = await gov.CreateSecurityGroupDirectoryLegacyAsync(new(1, "OPS", "Operaciones", "Ops", "admin"));
        var grpB = await gov.CreateSecurityGroupDirectoryLegacyAsync(new(1, "ADM", "Administracion", "Adm", "admin"));
        await gov.AssignUserGroupPermissionsLegacyAsync(new(1, "usr_src", new[] { grpA.Value!.Id, grpB.Value!.Id }, false, false, "admin"));
        (await gov.AssignUserGroupPermissionsLegacyAsync(new(1, "usr_src", new[] { grpA.Value.Id }, false, true, "admin")))
            .ErrorCode.Should().Be("DUPLICATE_GROUP_PERMISSION");
        (await gov.CloneUserGroupPermissionsLegacyAsync(new(1, "usr_src", "usr_src", "REPLACE", "admin")))
            .ErrorCode.Should().Be("SAME_SOURCE_AND_TARGET_USER");

        var cloned = await gov.CloneUserGroupPermissionsLegacyAsync(new(1, "usr_src", "usr_dst", "REPLACE", "admin"));
        cloned.Value!.PermittedGroups.Should().HaveCount(2);

        var (normCtx, normSvc, _) = NormativeComplianceTests.CreateTestEnvironment();
        normCtx.SctRegulatoryPermits.AddRange(
            new SctRegulatoryPermit { CompanyId = 1, PermitFolio = "SICT-OK-1", EconomicNumber = "TR-90", Status = "VIGENTE", IssuedDateUtc = DateTime.UtcNow.AddMonths(-1), ExpirationDateUtc = DateTime.UtcNow.AddMonths(11) },
            new SctRegulatoryPermit { CompanyId = 1, PermitFolio = "SICT-EXP-2", EconomicNumber = "TR-91", Status = "VENCIDO", IssuedDateUtc = DateTime.UtcNow.AddYears(-2), ExpirationDateUtc = DateTime.UtcNow.AddDays(-5) });
        await normCtx.SaveChangesAsync();

        var sctExpired = await normSvc.GetSctPermitsLegacyBrowseAsync(1, economicNumber: "TR-91", onlyExpired: true);
        sctExpired.IsSuccess.Should().BeTrue();
        sctExpired.Value!.ExpiredCount.Should().Be(1);
        sctExpired.Value.Permits.Should().ContainSingle(p => p.PermitFolio == "SICT-EXP-2");

        await fleet.SaveDeletedUnitVinLegacyAsync(new(null, 1, 501, "1FUJGLDR5CSBM1811", "TR-501", 2022, "Cascadia", "Freightliner", "Siniestro", "admin"));
        var vinSearch = await fleet.SearchDeletedUnitVinsLegacyAsync(1, "CSBM1811");
        vinSearch.Value!.Should().ContainSingle(v => v.Vin == "1FUJGLDR5CSBM1811" && v.ModelName == "CASCADIA");
    }
}
