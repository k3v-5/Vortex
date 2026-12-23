using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.GeneralLedger;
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

public class GeneralLedgerTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly GeneralLedgerService _service;
    private readonly DefaultGeneralLedgerPolicy _defaultPolicy;
    private readonly StrictProfileGeneralLedgerPolicy _specializedPolicy;

    public GeneralLedgerTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_GeneralLedgerTests_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _defaultPolicy = new DefaultGeneralLedgerPolicy();
        _specializedPolicy = new StrictProfileGeneralLedgerPolicy();

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock
            .Setup(p => p.GetPolicy<IGeneralLedgerPolicy>(1))
            .Returns(_defaultPolicy);
        _policyProviderMock
            .Setup(p => p.GetPolicy<IGeneralLedgerPolicy>(2))
            .Returns(_specializedPolicy);

        _service = new GeneralLedgerService(
            _dbContext,
            _policyProviderMock.Object,
            new CreateJournalEntryCommandValidator(),
            new ApplyJournalEntryCommandValidator(),
            new CancelJournalEntryCommandValidator(),
            new CreateAccountingAccountCommandValidator(),
            new UpdatePeriodStatusAndLocksCommandValidator(),
            new GenerateDiotLayoutCommandValidator()
        );
    }

    [Fact]
    public void Test01_DefaultPolicy_ValidateJournalEntry_AcceptsBalancedEntry()
    {

        var entry = new AccountingJournalEntry
        {
            CompanyId = 1,
            EntryType = JournalEntryType.Diario,
            Items = new List<AccountingJournalEntryItem>
            {
                new() { LineNumber = 1, AccountCode = "102.01", Debit = 5000m, Credit = 0m },
                new() { LineNumber = 2, AccountCode = "201.01", Debit = 0m, Credit = 5000m }
            }
        };

        var result = _defaultPolicy.ValidateJournalEntryForApplication(entry);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Test02_DefaultPolicy_ValidateJournalEntry_RejectsUnbalancedEntry()
    {

        var entry = new AccountingJournalEntry
        {
            CompanyId = 1,
            EntryType = JournalEntryType.Diario,
            Items = new List<AccountingJournalEntryItem>
            {
                new() { LineNumber = 1, AccountCode = "102.01", Debit = 5000m, Credit = 0m },
                new() { LineNumber = 2, AccountCode = "201.01", Debit = 0m, Credit = 4900m }
            }
        };

        var result = _defaultPolicy.ValidateJournalEntryForApplication(entry);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("desbalanceada");
    }

    [Fact]
    public void Test03_StrictProfilePolicy_ValidateJournalEntry_StrictZeroBalance_RejectsCentDifference()
    {

        var entry = new AccountingJournalEntry
        {
            CompanyId = 2,
            EntryType = JournalEntryType.Diario,
            Items = new List<AccountingJournalEntryItem>
            {
                new() { LineNumber = 1, AccountCode = "102.01", Debit = 1000.05m, Credit = 0m },
                new() { LineNumber = 2, AccountCode = "201.01", Debit = 0m, Credit = 1000.04m }
            }
        };

        var result = _specializedPolicy.ValidateJournalEntryForApplication(entry);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("POLIZA_CUADRE_ESTRICTO_CERO_DESBALANCE");
    }

    [Fact]
    public void Test04_StrictProfilePolicy_ValidateJournalEntry_EgresoRequiresCfdiVoucher()
    {

        var entryWithoutCfdi = new AccountingJournalEntry
        {
            CompanyId = 2,
            EntryType = JournalEntryType.Egreso,
            Items = new List<AccountingJournalEntryItem>
            {
                new() { LineNumber = 1, AccountCode = "601.01", Debit = 2500m, Credit = 0m },
                new() { LineNumber = 2, AccountCode = "102.01", Debit = 0m, Credit = 2500m }
            },
            Vouchers = new List<AccountingJournalEntryVoucher>()
        };

        var result = _specializedPolicy.ValidateJournalEntryForApplication(entryWithoutCfdi);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("POLIZA_EGRESO_CFDI_OBLIGATORIO");
    }

    [Fact]
    public void Test05_StrictProfilePolicy_ValidatePeriodOperation_RejectsClosedPeriod()
    {

        var period = new GeneralLedgerPeriod
        {
            CompanyId = 2,
            FiscalYear = 2026,
            FiscalMonth = 1,
            Status = GeneralLedgerPeriodStatus.Closed
        };

        var result = _specializedPolicy.ValidatePeriodOperation(period, "Bancos");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("BLOQUEO_MODULO_PERIODO_CERRADO");
    }

    [Fact]
    public void Test06_StrictProfilePolicy_ValidatePeriodOperation_RejectsLockedModule()
    {

        var period = new GeneralLedgerPeriod
        {
            CompanyId = 2,
            FiscalYear = 2026,
            FiscalMonth = 2,
            Status = GeneralLedgerPeriodStatus.Open,
            IsAccountsPayableClosed = true
        };

        var result = _specializedPolicy.ValidatePeriodOperation(period, "CxP");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("CxP");
    }

    [Fact]
    public async Task Test07_CreateJournalEntryAsync_PersistsEntry_ComputesSha256Hash()
    {

        var command = new CreateJournalEntryCommand(
            CompanyId: 1,
            Series: "DR",
            EntryType: JournalEntryType.Diario,
            EntryDateUtc: DateTime.UtcNow,
            FiscalYear: 2026,
            FiscalMonth: 3,
            Concept: "Asiento mensual de depreciación de equipo de transporte",
            SourceModule: "ActivosFijos",
            SourceEntityId: 101,
            BeneficiaryName: null,
            BankAccount: null,
            Items: new List<CreateJournalEntryItemRequest>
            {
                new(1, "601.80.001", "Gasto Depreciación Tractocamiones", "CC-01", 15000m, 0m, "REF-DEP-01", "Depreciación Tracto 101"),
                new(2, "158.01.001", "Depreciación Acumulada Equipo Transporte", "CC-01", 0m, 15000m, "REF-DEP-01", "Depreciación Acumulada Tracto 101")
            },
            Vouchers: null
        );

        var result = await _service.CreateJournalEntryAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Summary.Folio.Should().StartWith("DR-");
        result.Value.Summary.TotalDebits.Should().Be(15000m);
        result.Value.Summary.TotalCredits.Should().Be(15000m);
        result.Value.Summary.IsBalanced.Should().BeTrue();
        result.Value.Summary.CryptographicHash.Should().NotBeNullOrWhiteSpace();
        result.Value.Items.Should().HaveCount(2);

        var persisted = await _dbContext.AccountingJournalEntries.FirstOrDefaultAsync(e => e.Id == result.Value.Summary.Id);
        persisted.Should().NotBeNull();
        persisted!.CryptographicHash.Length.Should().Be(64);
    }

    [Fact]
    public async Task Test08_ApplyJournalEntryAsync_TransitionsToApplied_ValidatesPolicy()
    {

        var createCommand = new CreateJournalEntryCommand(
            CompanyId: 1,
            Series: "IN",
            EntryType: JournalEntryType.Ingreso,
            EntryDateUtc: DateTime.UtcNow,
            FiscalYear: 2026,
            FiscalMonth: 3,
            Concept: "Cobro flete internacional Cliente A",
            SourceModule: "Bancos",
            SourceEntityId: 55,
            BeneficiaryName: "Cliente A Logistica",
            BankAccount: "0123456789",
            Items: new List<CreateJournalEntryItemRequest>
            {
                new(1, "102.01.001", "Bancos Santander MXN", null, 34800m, 0m, "TRANSF-987", "Abono transferencia"),
                new(2, "105.01.001", "Clientes Nacionales", null, 0m, 34800m, "FAC-4001", "Liquidación de factura")
            },
            Vouchers: null
        );

        var created = await _service.CreateJournalEntryAsync(createCommand);
        created.IsSuccess.Should().BeTrue();

        var applyCommand = new ApplyJournalEntryCommand(created.Value.Summary.Id, "CONTADOR_GENERAL");

        var applyResult = await _service.ApplyJournalEntryAsync(applyCommand);

        applyResult.IsSuccess.Should().BeTrue();
        applyResult.Value.Status.Should().Be(JournalEntryStatus.Applied);
    }

    [Fact]
    public async Task Test09_GetTrialBalanceAsync_CalculatesDebitsCreditsAndBalances()
    {

        await _service.CreateAccountingAccountAsync(new CreateAccountingAccountCommand(
            CompanyId: 1,
            AccountCode: "102.01.001",
            AccountName: "BBVA Bancomer Operativa",
            ParentAccountCode: "102.01",
            Level: 2,
            Nature: AccountNature.Deudora,
            Classification: AccountClassification.Activo,
            IsPostable: true,
            SatGroupCode: "102.01",
            SatGroupDescription: "Bancos Nacionales"
        ));

        await _service.CreateAccountingAccountAsync(new CreateAccountingAccountCommand(
            CompanyId: 1,
            AccountCode: "201.01.001",
            AccountName: "Proveedores Refacciones",
            ParentAccountCode: "201.01",
            Level: 2,
            Nature: AccountNature.Acreedora,
            Classification: AccountClassification.Pasivo,
            IsPostable: true,
            SatGroupCode: "201.01",
            SatGroupDescription: "Proveedores Nacionales"
        ));

        var entryCmd = new CreateJournalEntryCommand(
            CompanyId: 1,
            Series: "EG",
            EntryType: JournalEntryType.Egreso,
            EntryDateUtc: new DateTime(2026, 4, 15, 12, 0, 0, DateTimeKind.Utc),
            FiscalYear: 2026,
            FiscalMonth: 4,
            Concept: "Pago a proveedores refacciones",
            SourceModule: "Tesorería",
            SourceEntityId: null,
            BeneficiaryName: "Refaccionaria San Marcos",
            BankAccount: "9876543210",
            Items: new List<CreateJournalEntryItemRequest>
            {
                new(1, "201.01.001", "Proveedores Refacciones", null, 11600m, 0m, "CH-100", "Cargo por pago"),
                new(2, "102.01.001", "BBVA Bancomer Operativa", null, 0m, 11600m, "CH-100", "Salida de bancos")
            },
            Vouchers: null
        );

        var created = await _service.CreateJournalEntryAsync(entryCmd);
        await _service.ApplyJournalEntryAsync(new ApplyJournalEntryCommand(created.Value.Summary.Id, "ADMIN"));

        var balanceResult = await _service.GetTrialBalanceAsync(1, 2026, 4);

        balanceResult.IsSuccess.Should().BeTrue();
        balanceResult.Value.Should().NotBeEmpty();

        var bankAccount = balanceResult.Value.FirstOrDefault(a => a.AccountCode == "102.01.001");
        bankAccount.Should().NotBeNull();
        bankAccount!.PeriodCredits.Should().Be(11600m);
        bankAccount.FinalCredit.Should().Be(11600m);

        var vendorAccount = balanceResult.Value.FirstOrDefault(a => a.AccountCode == "201.01.001");
        vendorAccount.Should().NotBeNull();
        vendorAccount!.PeriodDebits.Should().Be(11600m);
        vendorAccount.FinalDebit.Should().Be(11600m);
    }

    [Fact]
    public async Task Test10_GenerateDiotLayoutAsync_ProducesPipeDelimitedLayout_AndRegistersRecords()
    {

        var invoice = new VendorFiscalInvoice
        {
            CompanyId = 1,
            VendorId = 77,
            VendorName = "COMBUSTIBLES DEL NORTE SA DE CV",
            VendorRfc = "CNO980101XYZ",
            FiscalUuid = Guid.NewGuid().ToString(),
            InvoiceDateUtc = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
            DueDateUtc = new DateTime(2026, 5, 25, 0, 0, 0, DateTimeKind.Utc),
            TotalAmount = 58000m,
            VatRetentionAmount = 0m,
            Status = VendorInvoiceStatus.Paid,
            SatStatus = SatValidationStatus.ValidActive
        };
        _dbContext.VendorFiscalInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync();

        var command = new GenerateDiotLayoutCommand(1, 2026, 5);

        var result = await _service.GenerateDiotLayoutAsync(command);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalRecords.Should().BeGreaterThanOrEqualTo(1);
        result.Value.TotalErogaciones.Should().Be(58000m);
        result.Value.PipeDelimitedLayoutText.Should().Contain("CNO980101XYZ");
        result.Value.PipeDelimitedLayoutText.Should().Contain("50000"); 

        const int targetCompanyId = 1;
        var diotInDb = await _dbContext.DiotVendorOperationRecords
            .Where(r => r.CompanyId == targetCompanyId && r.FiscalYear == 2026 && r.FiscalMonth == 5)
            .ToListAsync();

        diotInDb.Should().NotBeEmpty();
        diotInDb.First().VendorRfc.Should().Be("CNO980101XYZ");
        diotInDb.First().CryptographicHash.Length.Should().Be(64);
    }
}
