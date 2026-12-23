using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class ElectronicAccountingPhase141Tests
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly ElectronicAccountingService _service;

    public ElectronicAccountingPhase141Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"ElectronicAccountingTestDb_{Guid.NewGuid()}")
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(0);

        _context = new VortexDbContext(options, tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IElectronicAccountingPolicy>(1))
            .Returns(new DefaultElectronicAccountingPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IElectronicAccountingPolicy>(2))
            .Returns(new StrictProfileElectronicAccountingPolicy());

        _service = new ElectronicAccountingService(_context, _policyProviderMock.Object);
    }

    [Fact]
    public void Policy_Default_AllowsSmallRoundingDiscrepancy_AndBlocksClosedPeriods()
    {
        var policy = new DefaultElectronicAccountingPolicy();
        policy.EnforceStrictZeroDiscrepancy(1).Should().BeFalse();
        policy.RequireSatGroupingCodeOnAllAccounts(1).Should().BeFalse();
        policy.AllowPostingInClosedPeriod(1).Should().BeFalse();

        var voucher = new JournalVoucher
        {
            VoucherType = "DIARIO",
            Items = new List<JournalVoucherItem>
            {
                new() { LineNumber = 1, MovementType = "CARGO", DebitAmount = 1000.00m, CreditAmount = 0m },
                new() { LineNumber = 2, MovementType = "ABONO", DebitAmount = 0m, CreditAmount = 999.99m }
            }
        };

        var validRes = policy.ValidateVoucher(voucher, isPeriodClosed: false);
        validRes.IsValid.Should().BeTrue();

        var closedRes = policy.ValidateVoucher(voucher, isPeriodClosed: true);
        closedRes.IsValid.Should().BeFalse();
        closedRes.Message.Should().Contain("cerrado");
    }

    [Fact]
    public void Policy_Specialized_EnforcesZeroDiscrepancy_AndMandatoryFiscalUuid()
    {
        var policy = new StrictProfileElectronicAccountingPolicy();
        policy.EnforceStrictZeroDiscrepancy(2).Should().BeTrue();
        policy.RequireSatGroupingCodeOnAllAccounts(2).Should().BeTrue();
        policy.RequireFiscalUuidOnExpenseVouchers(2).Should().BeTrue();

        var voucherRounding = new JournalVoucher
        {
            VoucherType = "DIARIO",
            Items = new List<JournalVoucherItem>
            {
                new() { LineNumber = 1, MovementType = "CARGO", DebitAmount = 1000.00m, CreditAmount = 0m },
                new() { LineNumber = 2, MovementType = "ABONO", DebitAmount = 0m, CreditAmount = 999.99m }
            }
        };

        var roundRes = policy.ValidateVoucher(voucherRounding, isPeriodClosed: false);
        roundRes.IsValid.Should().BeFalse();
        roundRes.Message.Should().Contain("TOLERANCIA CERO");

        var voucherExpenseNoUuid = new JournalVoucher
        {
            VoucherType = "EGRESOS",
            Items = new List<JournalVoucherItem>
            {
                new() { LineNumber = 1, MovementType = "CARGO", DebitAmount = 5000.00m, CreditAmount = 0m, FiscalUuid = null },
                new() { LineNumber = 2, MovementType = "ABONO", DebitAmount = 0m, CreditAmount = 5000.00m }
            }
        };

        var expenseRes = policy.ValidateVoucher(voucherExpenseNoUuid, isPeriodClosed: false);
        expenseRes.IsValid.Should().BeFalse();
        expenseRes.Message.Should().Contain("UUID fiscal SAT");

        var voucherExpenseWithUuid = new JournalVoucher
        {
            VoucherType = "EGRESOS",
            Items = new List<JournalVoucherItem>
            {
                new() { LineNumber = 1, MovementType = "CARGO", DebitAmount = 5000.00m, CreditAmount = 0m, FiscalUuid = "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d" },
                new() { LineNumber = 2, MovementType = "ABONO", DebitAmount = 0m, CreditAmount = 5000.00m }
            }
        };

        var validExpenseRes = policy.ValidateVoucher(voucherExpenseWithUuid, isPeriodClosed: false);
        validExpenseRes.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Service_CreateAccount_SuccessfullyRegistersAccount_AndRejectsDuplicates()
    {
        var req = new CreateAccountingAccountRequest(
            CompanyId: 1,
            ParentAccountId: null,
            AccountNumber: "1150-001-000",
            AccountName: "Inversiones Temporales en Valores",
            AccountType: "ACTIVO",
            AccountSubtype: "CIRCULANTE",
            Level: 2,
            Nature: "DEUDORA",
            IsAffectable: true,
            SatGroupingCodeId: 103,
            SatGroupingCode: "103.01",
            Currency: "MXN"
        );

        var result = await _service.CreateAccountAsync(req);
        result.IsSuccess.Should().BeTrue();
        result.Value!.AccountNumber.Should().Be("1150-001-000");
        result.Value.AccountName.Should().Be("Inversiones Temporales en Valores");
        result.Value.SatGroupingCode.Should().Be("103.01");

        var dupResult = await _service.CreateAccountAsync(req);
        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Contain("ya se encuentra registrada");
    }

    [Fact]
    public async Task Service_CreateJournalVoucher_UpdatesBalancesAndPeriodCounters()
    {

        var accountsRes = await _service.GetAccountsAsync(1);
        accountsRes.IsSuccess.Should().BeTrue();
        var bankAcc = accountsRes.Value!.First(a => a.AccountNumber == "1102-001-000"); 
        var clientAcc = accountsRes.Value!.First(a => a.AccountNumber == "1103-001-000"); 

        var initialBankBalance = bankAcc.CurrentBalance;
        var initialClientBalance = clientAcc.CurrentBalance;

        var voucherReq = new CreateJournalVoucherRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            PeriodNumber: 10,
            VoucherType: "INGRESOS",
            Series: "ING",
            Folio: 1001,
            Concept: "Cobro transferencia bancaria SPEI Cliente Fletes Logísticos S.A.",
            VoucherDateUtc: DateTime.UtcNow,
            Beneficiary: "Cliente Fletes Logísticos S.A.",
            BeneficiaryType: "CLIENTE",
            SourceModule: "CXC",
            Items: new List<CreateJournalVoucherItemRequest>
            {
                new(LineNumber: 1, AccountId: bankAcc.Id, AccountNumber: bankAcc.AccountNumber, AccountName: bankAcc.AccountName, MovementType: "CARGO", DebitAmount: 50000m, CreditAmount: 0m, Concept: "Depósito bancario BBVA", Reference: "SPEI-789123", FiscalUuid: null, CostCenter: null),
                new(LineNumber: 2, AccountId: clientAcc.Id, AccountNumber: clientAcc.AccountNumber, AccountName: clientAcc.AccountName, MovementType: "ABONO", DebitAmount: 0m, CreditAmount: 50000m, Concept: "Liquidación factura flete", Reference: "FAC-9842", FiscalUuid: null, CostCenter: null)
            }
        );

        var voucherRes = await _service.CreateJournalVoucherAsync(voucherReq);
        voucherRes.IsSuccess.Should().BeTrue();
        voucherRes.Value!.IsBalanced.Should().BeTrue();
        voucherRes.Value.TotalDebits.Should().Be(50000m);
        voucherRes.Value.TotalCredits.Should().Be(50000m);

        var updatedAccounts = await _service.GetAccountsAsync(1);
        var updatedBank = updatedAccounts.Value!.First(a => a.Id == bankAcc.Id);
        var updatedClient = updatedAccounts.Value!.First(a => a.Id == clientAcc.Id);

        updatedBank.CurrentBalance.Should().Be(initialBankBalance + 50000m);
        updatedClient.CurrentBalance.Should().Be(initialClientBalance - 50000m);

        var periods = await _service.GetPeriodsAsync(1, 2026);
        var p10 = periods.Value!.First(p => p.PeriodNumber == 10);
        p10.IncomeVoucherCount.Should().BeGreaterOrEqualTo(1);
    }

    [Fact]
    public async Task Service_PeriodStatus_CanCloseAndReopenPeriod()
    {

        var closeReq = new ChangeAccountingPeriodStatusRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            PeriodNumber: 10,
            TargetStatus: "CERRADO",
            User: "AUDITOR_FISCAL_SAT"
        );

        var closeRes = await _service.ChangePeriodStatusAsync(closeReq);
        closeRes.IsSuccess.Should().BeTrue();
        closeRes.Value!.Status.Should().Be("CERRADO");
        closeRes.Value.ClosedBy.Should().Be("AUDITOR_FISCAL_SAT");

        var reopenReq = new ChangeAccountingPeriodStatusRequest(
            CompanyId: 1,
            FiscalYear: 2026,
            PeriodNumber: 10,
            TargetStatus: "ABIERTO",
            User: "DIRECTOR_FINANZAS"
        );

        var reopenRes = await _service.ChangePeriodStatusAsync(reopenReq);
        reopenRes.IsSuccess.Should().BeTrue();
        reopenRes.Value!.Status.Should().Be("ABIERTO");
    }

    [Fact]
    public async Task Service_GetTrialBalance_CalculatesDebitsCreditsAndBalancesAccurately()
    {
        var trialRes = await _service.GetTrialBalanceAsync(companyId: 1, fiscalYear: 2026, periodNumber: 10);
        trialRes.IsSuccess.Should().BeTrue();
        trialRes.Value!.Entries.Should().NotBeEmpty();
        trialRes.Value.Entries.Any(e => e.AccountNumber == "1102-001-000").Should().BeTrue();
        trialRes.Value.IsBalanced.Should().BeTrue();
    }

    [Fact]
    public async Task Service_GenerateSatXml_CreatesValidXmlForAnexo24_CatalogoBalanzaAndPolizas()
    {
        const string rfc = "VTX980101AA1";

        var catReq = new GenerateSatXmlRequest(1, 2026, 10, "CATALOGO_CUENTAS", rfc);
        var catRes = await _service.GenerateSatXmlAsync(catReq);
        catRes.IsSuccess.Should().BeTrue();
        catRes.Value!.GeneratedXmlContent.Should().Contain("Catalogo");
        catRes.Value.GeneratedXmlContent.Should().Contain("Version=\"1.3\"");
        catRes.Value.GeneratedXmlContent.Should().Contain(rfc);
        catRes.Value.TotalAccountsOrVouchers.Should().BeGreaterThan(0);

        var balReq = new GenerateSatXmlRequest(1, 2026, 10, "BALANZA_COMPROBACION", rfc);
        var balRes = await _service.GenerateSatXmlAsync(balReq);
        balRes.IsSuccess.Should().BeTrue();
        balRes.Value!.GeneratedXmlContent.Should().Contain("Balanza");
        balRes.Value.GeneratedXmlContent.Should().Contain("TipoEnvio=\"N\"");

        var polReq = new GenerateSatXmlRequest(1, 2026, 10, "POLIZAS_PERIODO", rfc);
        var polRes = await _service.GenerateSatXmlAsync(polReq);
        polRes.IsSuccess.Should().BeTrue();
        polRes.Value!.GeneratedXmlContent.Should().Contain("Polizas");
        polRes.Value.GeneratedXmlContent.Should().Contain("TipoSolicitud=\"AF\"");
    }
}
