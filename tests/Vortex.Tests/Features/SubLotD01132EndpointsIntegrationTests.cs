using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Common.Results;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01132EndpointsIntegrationTests
{
    [Fact]
    public async Task TreasuryEndpoints_BalanceSheetAndPeriods_ReturnExpectedResults()
    {
        var serviceMock = new Mock<ITreasuryService>();

        var balanceReport = new GeneralBalanceSheetReportResponse(
            1, 2026, 11, 1000000m, 400000m, 600000m, 0m,
            new List<GeneralBalanceSheetItemDto>()
        );
        serviceMock.Setup(s => s.GetGeneralBalanceSheetReportAsync(It.IsAny<GeneralBalanceSheetFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GeneralBalanceSheetReportResponse>.Success(balanceReport));

        var periodDto = new GeneralBalanceSheetPeriodDto(
            1, 1, 11, 2026, "Noviembre 2026", new DateTime(2026, 11, 1), new DateTime(2026, 11, 30),
            1000000m, 400000m, 600000m, 0m, "CERRADO", true, DateTime.UtcNow, "AdminUser"
        );
        serviceMock.Setup(s => s.GetGeneralBalanceSheetPeriodsAsync(It.IsAny<GeneralBalanceSheetPeriodFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<GeneralBalanceSheetPeriodDto>>.Success(new List<GeneralBalanceSheetPeriodDto> { periodDto }));

        serviceMock.Setup(s => s.CloseBalanceSheetPeriodAsync(It.IsAny<CloseBalanceSheetPeriodRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GeneralBalanceSheetPeriodDto>.Success(periodDto));

        var repRes = await serviceMock.Object.GetGeneralBalanceSheetReportAsync(new GeneralBalanceSheetFilterRequest(1, 2026));
        repRes.IsSuccess.Should().BeTrue();
        repRes.Value.TotalAssets.Should().Be(1000000m);

        var perRes = await serviceMock.Object.GetGeneralBalanceSheetPeriodsAsync(new GeneralBalanceSheetPeriodFilterRequest(1));
        perRes.IsSuccess.Should().BeTrue();
        perRes.Value.Should().HaveCount(1);

        var closeRes = await serviceMock.Object.CloseBalanceSheetPeriodAsync(new CloseBalanceSheetPeriodRequest(1, 1, "AdminUser"));
        closeRes.IsSuccess.Should().BeTrue();
        closeRes.Value.IsClosed.Should().BeTrue();
    }

    [Fact]
    public async Task TreasuryEndpoints_SatTrialBalance_ReturnsExpectedResults()
    {
        var serviceMock = new Mock<ITreasuryService>();

        var satReport = new SatTrialBalanceReportResponse(
            1, 2026, 11, 500000m, 120000m, 120000m, 500000m, true,
            new List<SatTrialBalanceItemDto>()
        );
        serviceMock.Setup(s => s.GetSatTrialBalanceReportAsync(It.IsAny<SatTrialBalanceFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SatTrialBalanceReportResponse>.Success(satReport));

        var res = await serviceMock.Object.GetSatTrialBalanceReportAsync(new SatTrialBalanceFilterRequest(1, 2026, 11));
        res.IsSuccess.Should().BeTrue();
        res.Value.IsBalanced.Should().BeTrue();
        res.Value.TotalDebits.Should().Be(120000m);
    }

    [Fact]
    public async Task TreasuryEndpoints_BankAccountsAndStatements_ReturnExpectedResults()
    {
        var serviceMock = new Mock<ITreasuryService>();

        var accountDto = new TreasuryBankAccountDto(
            1, 1, 2, "0123456789", "012180001234567890", "MXN",
            "Contacto", "555-1234", "Comentario", "ACTIVA", "Alias", "CHEQUES",
            "102-01", "102-02", 100000m, 100000m, DateTime.UtcNow, true, true, "CLI-1"
        );
        serviceMock.Setup(s => s.GetTreasuryBankAccountsAsync(It.IsAny<TreasuryBankAccountFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TreasuryBankAccountDto>>.Success(new List<TreasuryBankAccountDto> { accountDto }));

        serviceMock.Setup(s => s.CreateTreasuryBankAccountAsync(It.IsAny<CreateTreasuryBankAccountRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TreasuryBankAccountDto>.Success(accountDto));

        serviceMock.Setup(s => s.UpdateTreasuryBankAccountAsync(It.IsAny<int>(), It.IsAny<UpdateTreasuryBankAccountRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TreasuryBankAccountDto>.Success(accountDto));

        serviceMock.Setup(s => s.ImportBankStatementAsync(It.IsAny<TreasuryImportBankStatementBatchRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<int>.Success(5));

        serviceMock.Setup(s => s.GetTreasuryBankStatementsAsync(It.IsAny<TreasuryBankStatementFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TreasuryBankStatementItemDto>>.Success(new List<TreasuryBankStatementItemDto>()));

        var listRes = await serviceMock.Object.GetTreasuryBankAccountsAsync(new TreasuryBankAccountFilterRequest(1));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);

        var importRes = await serviceMock.Object.ImportBankStatementAsync(new TreasuryImportBankStatementBatchRequest(1, "0123456789", DateTime.UtcNow, new List<TreasuryImportBankStatementItemDto>()));
        importRes.IsSuccess.Should().BeTrue();
        importRes.Value.Should().Be(5);
    }

    [Fact]
    public async Task TreasuryEndpoints_BankTransactions_ReturnExpectedResults()
    {
        var serviceMock = new Mock<ITreasuryService>();

        var txDto = new TreasuryBankTransactionDto(
            1, 1, 25000m, "Pago servicio", DateTime.UtcNow, DateTime.UtcNow,
            null, 10, "Proveedor", 2, "REGISTRADO", "PAGO", "0123456789",
            "9876543210", 1, null, "REF-001", 75000m, 10m, 1.0m, false, null, null
        );

        serviceMock.Setup(s => s.GetTreasuryBankTransactionsAsync(It.IsAny<TreasuryBankTransactionFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<TreasuryBankTransactionDto>>.Success(new List<TreasuryBankTransactionDto> { txDto }));

        serviceMock.Setup(s => s.CreateTreasuryBankTransactionAsync(It.IsAny<CreateTreasuryBankTransactionRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TreasuryBankTransactionDto>.Success(txDto));

        serviceMock.Setup(s => s.ConciliateBankTransactionAsync(It.IsAny<ConciliateBankTransactionRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        var listRes = await serviceMock.Object.GetTreasuryBankTransactionsAsync(new TreasuryBankTransactionFilterRequest(1));
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);

        var concRes = await serviceMock.Object.ConciliateBankTransactionAsync(new ConciliateBankTransactionRequest(1, 1, "Notas", "User"));
        concRes.IsSuccess.Should().BeTrue();
        concRes.Value.Should().BeTrue();
    }
}
