using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01165InvoicesVinsAndGeneralLedgerTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01165_InvVinLed_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L872_And_L874_InvoiceReleaseAndCarrierVinLinks_ShouldToggleLinkAndCancel()
    {
        await using var db = CreateDbContext();
        var invSvc = new InvoiceService(db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());

        var blocked = await invSvc.UpsertInvoiceStartDateReleaseLegacyAsync(new UpsertInvoiceStartDateReleaseLegacyRequest(
            0, 1, 9001, "F", 9001, 10, "Nissan Mexicana", DateTime.UtcNow, 501, 601, "PESOS", 42000m, false, "billing"));
        blocked.Value!.IsReleased.Should().BeFalse();

        var released = await invSvc.ToggleInvoiceStartDateReleaseLegacyAsync(
            new ToggleInvoiceReleaseStatusLegacyRequest(1, 9001, true, "auditor"));
        released.Value!.IsReleased.Should().BeTrue();
        released.Value.LastActionBy.Should().Be("auditor");

        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);
        var govSvc = new CorporateGovernanceService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, NullLogger<CorporateGovernanceService>.Instance);

        var vin = await govSvc.UpsertCarrierRigVinLegacyAsync(new UpsertCarrierRigVinLegacyRequest(
            0, 1, 10, "Nissan Mexicana", "3N1AB8AP5MY100001", "REF-100", "ops"));
        var linked = await govSvc.LinkCarrierRigVinToBitacoraLegacyAsync(
            new LinkVinToBitacoraLegacyRequest(1, vin.Value!.Id, 777, "Asignacion madrina", "ops"));
        linked.Value!.Status.Should().Be("LIGADO");
        linked.Value.BitacoraId.Should().Be(777);

        var canceled = await govSvc.CancelCarrierRigVinLegacyAsync(1, vin.Value.Id, "ops");
        canceled.Value!.Status.Should().Be("ELIMINADO");
        (await govSvc.QueryCarrierRigVinLinksLegacyAsync(1)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task L873_GeneralLedgerMayor_ShouldComputeOpeningDebitsCreditsAndClosingBalance()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var trSvc = new TreasuryService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        await trSvc.UpsertGeneralLedgerMayorEntryLegacyAsync(new UpsertGeneralLedgerMayorEntryLegacyRequest(
            0, 1, 100, "1101-01", "Bancos MXN", "P-10", "INGRESO", DateTime.UtcNow, "CC-01", 10000m, 5000m, 2000m, "conta"));

        var report = await trSvc.QueryGeneralLedgerMayorLegacyAsync(1, majorAccountId: 100);
        report.IsSuccess.Should().BeTrue();
        report.Value!.ClosingBalance.Should().Be(13000m);
        report.Value.ExportFileName.Should().StartWith("RepeaterExport_");
    }
}
