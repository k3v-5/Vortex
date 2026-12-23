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
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01177MassPaymentsAndPanelTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01177B_{Guid.NewGuid():N}")
            .Options);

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
    public async Task L947_MassPayments_ShouldValidateInputsZeroBalancesAndGenerateBatchFolio()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);

        var i1 = await treasury.SaveMassPaymentCandidateInvoiceLegacyAsync(new(1, 9001, "FA-9001", 70, "Logistica Norte SA", 1000m, 1000m, "MXN", "cxc"));
        var i2 = await treasury.SaveMassPaymentCandidateInvoiceLegacyAsync(new(1, 9002, "FA-9002", 70, "Logistica Norte SA", 2500m, 2500m, "MXN", "cxc"));
        var i3 = await treasury.SaveMassPaymentCandidateInvoiceLegacyAsync(new(1, 9003, "FA-9003", 70, "Logistica Norte SA", 500m, 500m, "MXN", "cxc"));
        await treasury.SaveMassPaymentCandidateInvoiceLegacyAsync(new(1, 9004, "FA-9004", 71, "Otro Cliente SA", 800m, 800m, "MXN", "cxc"));

        var list = await treasury.QueryMassPaymentCandidateInvoicesLegacyAsync(1, 70);
        list.IsSuccess.Should().BeTrue();
        list.Value!.Should().HaveCount(3);

        var noClient = await treasury.GenerateMassPaymentsLegacyAsync(new(1, 0, 5, "03", DateTime.UtcNow, new() { i1.Value!.Id }, "cxc"));
        noClient.ErrorCode.Should().Be("MISSING_CLIENT");

        var noBank = await treasury.GenerateMassPaymentsLegacyAsync(new(1, 70, 0, "03", DateTime.UtcNow, new() { i1.Value!.Id }, "cxc"));
        noBank.ErrorCode.Should().Be("MISSING_BANK_ACCOUNT");

        var noForm = await treasury.GenerateMassPaymentsLegacyAsync(new(1, 70, 5, "-1", DateTime.UtcNow, new() { i1.Value!.Id }, "cxc"));
        noForm.ErrorCode.Should().Be("MISSING_PAYMENT_FORM");

        var noInv = await treasury.GenerateMassPaymentsLegacyAsync(new(1, 70, 5, "03", DateTime.UtcNow, new(), "cxc"));
        noInv.ErrorCode.Should().Be("EMPTY_INVOICE_SELECTION");

        var paid = await treasury.GenerateMassPaymentsLegacyAsync(new(1, 70, 5, "03", DateTime.UtcNow, new() { i1.Value!.Id, i2.Value!.Id }, "cxc"));
        paid.IsSuccess.Should().BeTrue();
        paid.Value!.Message.Should().Be("Depositos generados correctamente");
        paid.Value.PaidInvoicesCount.Should().Be(2);
        paid.Value.TotalPaidAmount.Should().Be(3500m);
        paid.Value.PaymentBatchFolio.Should().StartWith("PM-1-70-");
        paid.Value.UpdatedInvoices.Should().OnlyContain(x => x.PendingBalance == 0m && x.PaymentStatus == "PAGADO");

        var remaining = await treasury.QueryMassPaymentCandidateInvoicesLegacyAsync(1, 70, pendingOnly: true);
        remaining.Value!.Should().ContainSingle(x => x.Id == i3.Value!.Id);
    }

    [Fact]
    public async Task L948_DirectDepositsPendingPolicy_ShouldEnforce90DayDefaultToggleColumnsAndBlockDoublePolicy()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var today = DateTime.UtcNow.Date;

        var pending = await treasury.SaveDirectDepositPendingPolicyLegacyAsync(new(
            1, 8801, today.AddDays(-10), "Proveedor Alfa", "01234567890", "BBVA-01", 4200m, "tesorero", "REF-8801", "PENDIENTE", "sys"));
        await treasury.SaveDirectDepositPendingPolicyLegacyAsync(new(
            1, 8802, today.AddDays(-5), "Proveedor Beta", "09876543210", "BBVA-01", 1500m, "tesorero", "REF-8802", "PAGADO", "sys"));
        await treasury.SaveDirectDepositPendingPolicyLegacyAsync(new(
            1, 8803, today.AddDays(-120), "Proveedor Antiguo", "01122334455", "BBVA-01", 900m, "tesorero", "REF-8803", "PENDIENTE", "sys"));

        var summary = await treasury.QueryDirectDepositsPendingPolicyLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.DefaultWindowStartUtc.Should().Be(today.AddDays(-90));
        summary.Value.DefaultWindowEndUtc.Should().Be(today);
        summary.Value.Items.Should().HaveCount(2);
        summary.Value.Items.Should().Contain(x => x.DepositId == 8801 && x.ShowPayButton && !x.ShowPolicyColumn);
        summary.Value.Items.Should().Contain(x => x.DepositId == 8802 && !x.ShowPayButton && x.ShowPolicyColumn);

        var gen = await treasury.GenerateDirectDepositAccountingPolicyLegacyAsync(1, pending.Value!.Id, "contador");
        gen.IsSuccess.Should().BeTrue();
        gen.Value!.Status.Should().Be("PAGADO");
        gen.Value.AccountingPolicyId.Should().BeGreaterThan(5000);
        gen.Value.ShowPayButton.Should().BeFalse();
        gen.Value.ShowPolicyColumn.Should().BeTrue();

        var dup = await treasury.GenerateDirectDepositAccountingPolicyLegacyAsync(1, pending.Value!.Id, "contador");
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("ALREADY_HAS_POLICY");
    }

    [Fact]
    public async Task L949_MonitoringPanel_ShouldSeparateCardsWithSlotVisibilityFromSummaryRows()
    {
        await using var ctx = CreateDbContext();
        var fleet = CreateFleetService(ctx);

        await fleet.SaveMonitoringPanelIndicatorLegacyAsync(new(
            1, "PANEL_CARD", "En Ruta", "18", "En Patio", "6", "", "", "", "", SortOrder: 1, User: "mon"));
        await fleet.SaveMonitoringPanelIndicatorLegacyAsync(new(
            1, "PANEL_CARD", "Cargadas", "12", "Vacias", "4", "Taller", "2", "Alerta", "1", SortOrder: 2, User: "mon"));
        await fleet.SaveMonitoringPanelIndicatorLegacyAsync(new(
            1, "SUMMARY_ROW", "N/A", "0", SummaryCategory: "UNIDADES DISPONIBLES", SummaryCount: 24, SortOrder: 1, User: "mon"));

        var dash = await fleet.QueryMonitoringPanelDashboardLegacyAsync(1);
        dash.IsSuccess.Should().BeTrue();
        dash.Value!.PanelCards.Should().HaveCount(2);
        dash.Value.PanelCards[0].Slot1Visible.Should().BeTrue();
        dash.Value.PanelCards[0].Slot2Visible.Should().BeTrue();
        dash.Value.PanelCards[0].Slot3Visible.Should().BeFalse();
        dash.Value.PanelCards[0].Slot4Visible.Should().BeFalse();
        dash.Value.PanelCards[1].Slot3Visible.Should().BeTrue();
        dash.Value.PanelCards[1].Slot4Visible.Should().BeTrue();
        dash.Value.SummaryRows.Should().ContainSingle(x => x.SummaryCategory == "UNIDADES DISPONIBLES" && x.SummaryCount == 24);
    }
}
