using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class BankingAndReconciliationPhase114Tests
{
    private readonly VortexDbContext _db;
    private readonly Mock<ILogger<BankingAndReconciliationService>> _loggerMock;
    private readonly BankingAndReconciliationService _service;

    public BankingAndReconciliationPhase114Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"BankingTreasury_TestDb_{Guid.NewGuid()}")
            .Options;

        _db = new VortexDbContext(options);
        TenantTestRuleHelper.SeedStrictProfile(_db, 2);
        BankingAndReconciliationCatalogSeeder.SeedAsync(_db, 1).GetAwaiter().GetResult();
        BankingAndReconciliationCatalogSeeder.SeedAsync(_db, 2).GetAwaiter().GetResult();
        _loggerMock = new Mock<ILogger<BankingAndReconciliationService>>();
        _service = new BankingAndReconciliationService(_db, _loggerMock.Object);
    }

    [Fact]
    public async Task GetBankingInstitutions_ShouldSeedDefaultBanks_AndReturnList()
    {
        var result = await _service.GetBankingInstitutionsAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Count.Should().BeGreaterThanOrEqualTo(5);
        result.Value.Should().Contain(b => b.BankCode == "012" && b.Name == "BBVA");
        result.Value.Should().Contain(b => b.BankCode == "072" && b.Name == "BANORTE");
    }

    [Fact]
    public async Task UpsertBankingInstitution_WithValidData_ShouldSucceed()
    {
        var dto = new UpsertBankingInstitutionDto(
            BankCode: "058",
            Name: "BANREGIO",
            BusinessName: "Banco Regional, S.A., Institución de Banca Múltiple",
            Rfc: "BRM940216EQ1",
            TaxName: "BANREGIO",
            FiscalCodeXml: "058",
            Comments: "Banco regional operaciones norte"
        );

        var result = await _service.UpdateBankingInstitutionAsync(companyId: 1, dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.BankCode.Should().Be("058");
        result.Value.Name.Should().Be("BANREGIO");

        var inDb = await _db.BankingInstitutions.FirstOrDefaultAsync(b => b.BankCode == "058");
        inDb.Should().NotBeNull();
    }

    [Fact]
    public async Task UpsertCompanyBankAccount_WithInvalidBank_ShouldFail()
    {
        var dto = new UpsertCorporateBankAccountDto(
            BankId: 99999,
            AccountNumber: "9988776655",
            Clabe: "012180009988776655",
            Currency: "MXN",
            Alias: "Cuenta Inexistente",
            AccountType: "CHEQUES",
            AccountingAccount: "1120-099-001",
            ComplementaryAccountingAccount: null,
            InitialBalance: 1000m,
            ContactName: "Tester",
            ContactPhone: "8181000000",
            AffinityGroup: "TEST",
            VisibleInMobile: true,
            VisibleInPayrollFiscal: true,
            VisibleInPayables: true,
            Comments: "Test"
        );

        var result = await _service.UpdateCompanyBankAccountAsync(companyId: 1, dto);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("no es válida");
    }

    [Fact]
    public async Task RegisterTreasuryMovement_ShouldUpdateAccountBalance_AndCreateAuditLog()
    {
        var accounts = await _service.GetCompanyBankAccountsAsync(companyId: 1);
        var bbva = accounts.Value!.First(a => a.Alias.Contains("BBVA"));
        var initialBalance = bbva.CurrentBalance;

        var dto = new RegisterTreasuryMovementDto(
            BankAccountId: bbva.Id,
            OperationDate: DateTime.UtcNow,
            MovementType: "INGRESO",
            Amount: 50000m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Reference: "CLI-PAGO-5544",
            Concept: "Pago de Flete Cliente Whirlpool México",
            CheckNumber: null,
            BeneficiaryRfc: "WME880101XX1",
            BeneficiaryName: "Whirlpool México S.A. de C.V."
        );

        var result = await _service.CreateTreasuryMovementAsync(companyId: 1, dto, "TEST_USER");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Folio.Should().StartWith("MOV-BNC-");

        var updatedAccount = await _db.CompanyBankAccounts.FindAsync(bbva.Id);
        updatedAccount!.CurrentBalance.Should().Be(initialBalance + 50000m);

        var audit = await _db.BankingAuditLogs.FirstOrDefaultAsync(a => a.EventType == "MOVIMIENTO_REGISTRADO");
        audit.Should().NotBeNull();
    }

    [Fact]
    public async Task ExecuteInterbankTransfer_WithInsufficientBalance_ShouldFail()
    {
        var accounts = await _service.GetCompanyBankAccountsAsync(companyId: 1);
        var bbva = accounts.Value!.First(a => a.Alias.Contains("BBVA"));
        var banorte = accounts.Value!.First(a => a.Alias.Contains("Banorte"));

        var dto = new ExecuteInterbankTransferDto(
            SourceBankAccountId: bbva.Id,
            TargetBankAccountId: banorte.Id,
            Amount: 999999999m, 
            Currency: "MXN",
            ExchangeRate: 1.0m,
            BankFee: 15m,
            Reference: "TRF-EXCEDE",
            Concept: "Traspaso fondos fallido"
        );

        var result = await _service.ProcessInterbankTransferAsync(companyId: 1, dto, "USER_TEST");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("Saldo insuficiente");
    }

    [Fact]
    public async Task ExecuteInterbankTransfer_WithSufficientBalance_ShouldDebitSourceAndCreditTarget()
    {
        var accounts = await _service.GetCompanyBankAccountsAsync(companyId: 1);
        var bbva = accounts.Value!.First(a => a.Alias.Contains("BBVA"));
        var banorte = accounts.Value!.First(a => a.Alias.Contains("Banorte"));

        var initialSource = bbva.CurrentBalance;
        var initialTarget = banorte.CurrentBalance;
        var transferAmount = 250000m;
        var fee = 10m;
        var feeVat = 1.6m;

        var dto = new ExecuteInterbankTransferDto(
            SourceBankAccountId: bbva.Id,
            TargetBankAccountId: banorte.Id,
            Amount: transferAmount,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            BankFee: fee,
            Reference: "TRF-TEST-OK",
            Concept: "Traspaso de fondos operativos"
        );

        var result = await _service.ProcessInterbankTransferAsync(companyId: 1, dto, "TESORERO");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TransferFolio.Should().StartWith("TRF-");

        var updatedSource = await _db.CompanyBankAccounts.FindAsync(bbva.Id);
        var updatedTarget = await _db.CompanyBankAccounts.FindAsync(banorte.Id);

        updatedSource!.CurrentBalance.Should().Be(initialSource - (transferAmount + fee + feeVat));
        updatedTarget!.CurrentBalance.Should().Be(initialTarget + transferAmount);
    }

    [Fact]
    public async Task CloseReconciliationPeriod_UnderCompany1_WithAllowedCentDiscrepancy_ShouldSucceed()
    {
        var accounts = await _service.GetCompanyBankAccountsAsync(companyId: 1);
        var bbva = accounts.Value!.First(a => a.Alias.Contains("BBVA"));

        var openDto = new OpenBankReconciliationPeriodDto(
            BankAccountId: bbva.Id,
            Year: 2025,
            Month: 12,
            StatementOpeningBalance: 100000m,
            StatementClosingBalance: 120000.50m,
            LedgerOpeningBalance: 100000m,
            LedgerClosingBalance: 120000.00m 
        );

        var openRes = await _service.OpenReconciliationPeriodAsync(companyId: 1, openDto, "AUDITOR");
        openRes.IsSuccess.Should().BeTrue();

        var closeDto = new CloseBankReconciliationPeriodDto(
            PeriodId: openRes.Value!.Id,
            SupervisorToken: null
        );

        var closeRes = await _service.CloseReconciliationPeriodAsync(companyId: 1, closeDto, "AUDITOR");

        closeRes.IsSuccess.Should().BeTrue();
        closeRes.Value!.Status.Should().Be("CERRADA_DEFINITIVA");
    }

    [Fact]
    public async Task CloseReconciliationPeriod_UnderCompany2_WithoutSupervisorToken_ShouldFailSOX()
    {
        var accounts = await _service.GetCompanyBankAccountsAsync(companyId: 2);
        var bbva = accounts.Value!.First(a => a.Alias.Contains("BBVA"));

        var openDto = new OpenBankReconciliationPeriodDto(
            BankAccountId: bbva.Id,
            Year: 2026,
            Month: 1,
            StatementOpeningBalance: 100000m,
            StatementClosingBalance: 100000m,
            LedgerOpeningBalance: 100000m,
            LedgerClosingBalance: 100000m 
        );

        var openRes = await _service.OpenReconciliationPeriodAsync(companyId: 2, openDto, "AUDITOR");
        openRes.IsSuccess.Should().BeTrue();

        var closeDto = new CloseBankReconciliationPeriodDto(
            PeriodId: openRes.Value!.Id,
            SupervisorToken: null 
        );

        var closeRes = await _service.CloseReconciliationPeriodAsync(companyId: 2, closeDto, "AUDITOR");

        closeRes.IsFailure.Should().BeTrue();
        closeRes.Error.Should().Contain("Control Interno");
        closeRes.Error.Should().Contain("token criptográfico");
    }

    [Fact]
    public async Task ExecuteAutoReconciliation_ShouldMatchStatementAndBookMovements_AndCalculateDiscrepancy()
    {
        var accounts = await _service.GetCompanyBankAccountsAsync(companyId: 1);
        var bbva = accounts.Value!.First(a => a.Alias.Contains("BBVA"));

        var openDto = new OpenBankReconciliationPeriodDto(
            BankAccountId: bbva.Id,
            Year: 2026,
            Month: 5,
            StatementOpeningBalance: 50000m,
            StatementClosingBalance: 130000m,
            LedgerOpeningBalance: 50000m,
            LedgerClosingBalance: 130000m
        );

        var periodRes = await _service.OpenReconciliationPeriodAsync(companyId: 1, openDto, "ADMIN");
        var periodId = periodRes.Value!.Id;

        var movDto = new RegisterTreasuryMovementDto(
            BankAccountId: bbva.Id,
            OperationDate: new DateTime(2026, 5, 10),
            MovementType: "INGRESO",
            Amount: 80000m,
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Reference: "DEP-MAY-01",
            Concept: "Cobro Flete Mayo",
            CheckNumber: null,
            BeneficiaryRfc: null,
            BeneficiaryName: "Cliente Prueba"
        );
        await _service.CreateTreasuryMovementAsync(companyId: 1, movDto, "ADMIN");

        var importReq = new ImportBankStatementRequestDto(
            PeriodId: periodId,
            BankAccountId: bbva.Id,
            Rows: new List<BankStatementRowDto>
            {
                new(
                    OperationDate: new DateTime(2026, 5, 10),
                    Reference: "DEP-MAY-01",
                    TransactionCode: "03",
                    Description: "DEPOSITO EN EFECTIVO O CHEQUE",
                    DebitAmount: 0m,
                    CreditAmount: 80000m,
                    Balance: 130000m
                )
            }
        );
        var importRes = await _service.ImportBankStatementAsync(companyId: 1, importReq, "ADMIN");
        importRes.IsSuccess.Should().BeTrue();
        importRes.Value.Should().Be(1);

        var autoRecRes = await _service.ProcessAutoReconciliationAsync(companyId: 1, periodId, "MOTOR_TEST");

        autoRecRes.IsSuccess.Should().BeTrue();
        autoRecRes.Value.Should().NotBeNull();
        autoRecRes.Value!.TotalMatchedItems.Should().Be(1);
        autoRecRes.Value.MatchedVolumeAmount.Should().Be(80000m);
    }

    [Fact]
    public async Task GetKpiSummary_ShouldReturnConsistentTotals()
    {
        var kpis = await _service.GetKpiSummaryAsync(companyId: 1);

        kpis.IsSuccess.Should().BeTrue();
        kpis.Value.Should().NotBeNull();
        kpis.Value!.TotalInstitutions.Should().BeGreaterThanOrEqualTo(5);
        kpis.Value.TotalActiveAccounts.Should().BeGreaterThanOrEqualTo(3);
        kpis.Value.TotalLiquidityMxn.Should().BeGreaterThan(0m);
    }
}
