using System;
using System.Text;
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

public class SubLotD01152TreasuryDepositsAndApiFilesTests
{
    private static (VortexDbContext Db, TreasuryService TreasurySvc, CorporateGovernanceService GovSvc) CreateSut()
    {
        var db = new VortexDbContext(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01152_TrGov_{Guid.NewGuid():N}")
            .Options);

        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(1);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        var treasurySvc = new TreasuryService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IPacTimbradoService>().Object,
            NullLogger<TreasuryService>.Instance,
            new Mock<IValidator<CreateBankAccountRequest>>().Object,
            new Mock<IValidator<CreateBankMovementRequest>>().Object,
            new Mock<IValidator<ReconcileBankMovementRequest>>().Object,
            new Mock<IValidator<CreatePaymentComplementRequest>>().Object);

        var govSvc = new CorporateGovernanceService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        return (db, treasurySvc, govSvc);
    }

    [Fact]
    public async Task L797_DirectBankDeposits_ShouldRequireOwnAccountIncrementCheckAndBlockReconciledDelete()
    {
        var (db, treasurySvc, _) = CreateSut();

        var created = await treasurySvc.CreateTreasuryDirectDepositLegacyAsync(
            new CreateTreasuryDirectDepositLegacyRequest(1, "Transportadora Aliada", "012180001234567890", "Solicitante 1", DateTime.UtcNow, 18500m, "tesorero"));
        created.IsSuccess.Should().BeTrue();

        var missingOwn = await treasurySvc.ExecuteTreasuryDirectDepositPaymentLegacyAsync(
            new ExecuteTreasuryDirectDepositPaymentLegacyRequest(1, created.Value!.Id, "", "tesorero"));
        missingOwn.IsSuccess.Should().BeFalse();
        missingOwn.ErrorCode.Should().Be("OWN_ACCOUNT_REQUIRED");

        var paid = await treasurySvc.ExecuteTreasuryDirectDepositPaymentLegacyAsync(
            new ExecuteTreasuryDirectDepositPaymentLegacyRequest(1, created.Value.Id, "CTA-BBVA-01", "tesorero"));
        paid.IsSuccess.Should().BeTrue();
        paid.Value!.Status.Should().Be("PAGADO");

        var referenced = await treasurySvc.RegisterDirectDepositBankReferenceLegacyAsync(
            new RegisterDirectDepositBankReferenceLegacyRequest(1, created.Value.Id, "CHQ-1001", "CHEQUE", DateTime.UtcNow, null, "tesorero"));
        referenced.IsSuccess.Should().BeTrue();
        referenced.Value!.CheckConsecutive.Should().Be(1);
        referenced.Value.PolicyId.Should().NotBeNull();

        // Mark reconciled -> block delete parity ("Depósito conciliado, favor de revisar")
        var entity = await db.TreasuryDirectDepositRequestRecords.FindAsync(created.Value.Id);
        entity!.IsReconciled = true;
        await db.SaveChangesAsync();

        var delBlocked = await treasurySvc.DeleteTreasuryDirectDepositLegacyAsync(1, created.Value.Id, "tesorero");
        delBlocked.IsSuccess.Should().BeFalse();
        delBlocked.ErrorCode.Should().Be("RECONCILED_LOCK");
    }

    [Fact]
    public async Task L798_ApiFilesDownloadQueue_ShouldGenerateBase64DownloaderUrlOnlyWhenAvailable()
    {
        var (_, _, govSvc) = CreateSut();

        var pending = await govSvc.QueueApiFileDownloadLegacyAsync(
            new QueueApiFileDownloadLegacyRequest(1, "TOK-100", "COMPROBANTES", "user1", "https://files.vortex.local/", "VTX01", false, "user1"));
        pending.IsSuccess.Should().BeTrue();
        pending.Value!.IsFileAvailable.Should().BeFalse();
        pending.Value.DownloadUrl.Should().BeNull();

        var ready = await govSvc.QueueApiFileDownloadLegacyAsync(
            new QueueApiFileDownloadLegacyRequest(1, "TOK-100", "COMPROBANTES", "user1", "https://files.vortex.local/", "VTX01", true, "user1"));
        ready.IsSuccess.Should().BeTrue();
        ready.Value!.IsFileAvailable.Should().BeTrue();
        var expectedPayload = Convert.ToBase64String(Encoding.UTF8.GetBytes("TOK-100VTX01"));
        ready.Value.DownloadUrl.Should().Be($"https://files.vortex.local/api/downloader/{expectedPayload}");
    }
}
