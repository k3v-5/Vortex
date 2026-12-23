using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;

namespace Vortex.Tests.Features;

public class BankingTreasuryTests : BankingTreasuryTestBase
{
    [Fact]
    public async Task GetDashboardSummaryAsync_ReturnsAggregatedMetrics()
    {
        var result = await _service.GetDashboardSummaryAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalActiveBankAccounts.Should().Be(2);
        result.Value.TotalBookBalanceMxn.Should().Be(1_950_000.00m);
        result.Value.PendingMovementsToReconcileCount.Should().Be(2);
        result.Value.PendingMovementsAmount.Should().Be(165_000.00m);
    }

    [Fact]
    public async Task GetCompanyBankAccountsAsync_ReturnsConfiguredAccounts()
    {
        var result = await _service.GetCompanyBankAccountsAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().Be(2);
        result.Value.Should().Contain(a => a.BankName == "BBVA México" && a.CurrentBalance == 1_500_000.00m);
        result.Value.Should().Contain(a => a.BankName == "Citibanamex" && a.CurrentBalance == 450_000.00m);
    }

    [Fact]
    public async Task CreateInternalTransferAsync_ValidTransfer_DecreasesSourceAndIncreasesDestination()
    {
        var request = new CreateBankInternalTransferRequest(
            CompanyId: 1,
            SourceBankAccountId: 1,
            DestinationBankAccountId: 2,
            TransferAmount: 100_000.00m,
            ExchangeRate: 1.0m,
            Concept: "Fondeo de cuenta de dispersión operativa",
            PurposeCategory: "FONDEO_CUENTAS",
            SpeiTrackingKey: "SPEI-TRASP-20261015-01",
            DualApprovalGranted: true,
            AuthorizedByUsername: "tesorero_director",
            Notes: "Traspaso aprobado por comité de tesorería"
        );

        var result = await _service.CreateInternalTransferAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TransferAmount.Should().Be(100_000.00m);
        result.Value.Status.Should().Be("APLICADO");
        result.Value.AccountingJournalEntryFolio.Should().StartWith("POL-DIARIO-TRASP-");

        var sourceAcc = await _dbContext.BankAccounts.FindAsync(1);
        var destAcc = await _dbContext.BankAccounts.FindAsync(2);

        sourceAcc!.CurrentBalance.Should().Be(1_400_000.00m);
        destAcc!.CurrentBalance.Should().Be(550_000.00m);
    }

    [Fact]
    public async Task CreateInternalTransferAsync_ExceedsLimitWithoutDualApproval_ReturnsFailureInE1()
    {
        var request = new CreateBankInternalTransferRequest(
            CompanyId: 1,
            SourceBankAccountId: 1,
            DestinationBankAccountId: 2,
            TransferAmount: 300_000.00m,
            ExchangeRate: 1.0m,
            Concept: "Traspaso de alta cuantía",
            PurposeCategory: "INVERSION",
            SpeiTrackingKey: "SPEI-TEST-001",
            DualApprovalGranted: false,
            AuthorizedByUsername: "analista_tesoreria",
            Notes: "Sin doble firma"
        );

        var result = await _service.CreateInternalTransferAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("requieren autorización dual");
    }

    [Fact]
    public async Task CreateInternalTransferAsync_ExceedsLimitWithoutDualApproval_ReturnsFailureInE2()
    {
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(2);

        var request = new CreateBankInternalTransferRequest(
            CompanyId: 2,
            SourceBankAccountId: 3,
            DestinationBankAccountId: 1,
            TransferAmount: 75_000.00m,
            ExchangeRate: 1.0m,
            Concept: "Traspaso intercompañía",
            PurposeCategory: "PAGO_SERVICIOS",
            SpeiTrackingKey: "SPEI-E2-TEST",
            DualApprovalGranted: false,
            AuthorizedByUsername: "operador_bancos",
            Notes: "Sin doble firma en E2"
        );

        var result = await _service.CreateInternalTransferAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("firma dual mancomunada");
    }

    [Fact]
    public async Task CreateInternalTransferAsync_InsufficientBalance_ReturnsFailure()
    {
        var request = new CreateBankInternalTransferRequest(
            CompanyId: 1,
            SourceBankAccountId: 2,
            DestinationBankAccountId: 1,
            TransferAmount: 600_000.00m,
            ExchangeRate: 1.0m,
            Concept: "Intento de sobregiro",
            PurposeCategory: "FONDEO",
            SpeiTrackingKey: "SPEI-OVERDRAFT",
            DualApprovalGranted: true,
            AuthorizedByUsername: "tesorero_director",
            Notes: "Fondos insuficientes"
        );

        var result = await _service.CreateInternalTransferAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Saldo insuficiente");
    }

    [Fact]
    public async Task CreateInternalTransferAsync_SameSourceAndDestination_ReturnsFailure()
    {
        var request = new CreateBankInternalTransferRequest(
            CompanyId: 1,
            SourceBankAccountId: 1,
            DestinationBankAccountId: 1,
            TransferAmount: 10_000.00m,
            ExchangeRate: 1.0m,
            Concept: "Traspaso circular inválido",
            PurposeCategory: "FONDEO",
            SpeiTrackingKey: "SPEI-SAME-ACC",
            DualApprovalGranted: true,
            AuthorizedByUsername: "tesorero",
            Notes: null
        );

        var result = await _service.CreateInternalTransferAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("La cuenta destino debe ser diferente a la cuenta origen");
    }
}
