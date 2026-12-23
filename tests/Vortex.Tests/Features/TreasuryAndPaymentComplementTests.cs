using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Vortex.PacEmulator.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class TreasuryAndPaymentComplementTests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IPacTimbradoService _pacService;
    private readonly TreasuryService _service;

    public TreasuryAndPaymentComplementTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexTreasuryDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(t => t.CurrentUser).Returns("tesoreria@vortextransportes.mx");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultTreasuryPolicy>();
        serviceCollection.AddTransient<StrictProfileTreasuryPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(serviceCollection, 2).BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(serviceProvider);
        _pacService = new PacTimbradoEmulatorService();

        var createAccountValidator = new CreateBankAccountValidator();
        var createMovementValidator = new CreateBankMovementValidator();
        var reconcileMovementValidator = new ReconcileBankMovementValidator();
        var createComplementValidator = new CreatePaymentComplementValidator();
        var logger = NullLogger<TreasuryService>.Instance;

        _service = new TreasuryService(
            _dbContext,
            _policyProvider,
            _tenantContextMock.Object,
            _pacService,
            logger,
            createAccountValidator,
            createMovementValidator,
            reconcileMovementValidator,
            createComplementValidator);

        SeedInitialData();
    }

    private void SeedInitialData()
    {
        var comp1 = new Company(1, "Vortex Transportes S.A. de C.V.", "VTX", "EKU9003173C9", "EMP-01")
        {
            TaxProfile = new CompanyTaxProfile { CompanyId = 1, TaxRegime = "601", PostalCode = "64000" }
        };
        var comp2 = new Company(2, "Vortex Logística Especializada S.A. de C.V.", "VLE", "URE180429TM6", "EMP-02")
        {
            TaxProfile = new CompanyTaxProfile { CompanyId = 2, TaxRegime = "601", PostalCode = "65000" }
        };
        _dbContext.Companies.AddRange(comp1, comp2);

        var acc1 = new BankAccount(1, 1, "BBVA México", "0123456789", "012180001234567890", "Concentradora BBVA", "CONCENTRADORA", "MXN", 100000m)
        {
            CurrentBalance = 100000m,
            Accounting = new BankAccountAccounting
            {
                Id = 1,
                BankAccountId = 1,
                AccountingAccountCode = "1120-001-001",
                FormatCheckNumber = "CHQ-BBVA",
                AllowDirectPayments = true,
                AllowDriverAdvances = true,
                AllowSettlementPayments = true
            }
        };

        var acc2 = new BankAccount(2, 2, "Banorte", "9876543210", "072180009876543219", "Operativa Banorte", "CHEQUES", "MXN", 50000m)
        {
            CurrentBalance = 50000m,
            Accounting = new BankAccountAccounting
            {
                Id = 2,
                BankAccountId = 2,
                AccountingAccountCode = "1120-002-001",
                FormatCheckNumber = "CHQ-BANORTE",
                AllowDirectPayments = true,
                AllowDriverAdvances = true,
                AllowSettlementPayments = true
            }
        };

        _dbContext.BankAccounts.AddRange(acc1, acc2);
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task CreateBankAccount_ValidRequest_CreatesAccountAndAccountingSatellite()
    {

        var request = new CreateBankAccountRequest(
            CompanyId: 1,
            BankName: "SANTANDER",
            AccountNumber: "5544332211",
            Clabe: "014180554433221100",
            Alias: "Nóminas Santander",
            AccountType: "DISPERSION_NOMINA",
            Currency: "MXN",
            InitialBalance: 250000m,
            AccountingAccountCode: "1120-001-003");

        var result = await _service.CreateBankAccountAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.BankName.Should().Be("SANTANDER");
        result.Value.AccountNumber.Should().Be("5544332211");
        result.Value.Clabe.Should().Be("014180554433221100");
        result.Value.CurrentBalance.Should().Be(250000m);
        result.Value.AccountingAccountCode.Should().Be("1120-001-003");
    }

    [Fact]
    public async Task CreateBankAccount_InvalidClabe_FailsValidation()
    {

        var request = new CreateBankAccountRequest(
            CompanyId: 1,
            BankName: "BBVA",
            AccountNumber: "0123456789",
            Clabe: "01218000123456789", 
            Alias: "Cuenta Invalida",
            AccountType: "CHEQUES",
            Currency: "MXN",
            InitialBalance: 0m,
            AccountingAccountCode: "1120-001-001");

        var result = await _service.CreateBankAccountAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("CLABE");
    }

    [Fact]
    public async Task CreateBankMovement_Ingreso_IncreasesAccountBalance()
    {

        var request = new CreateBankMovementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            MovementType: "INGRESO",
            Category: "COBRO_CLIENTE",
            Amount: 35000m,
            Concept: "Cobro por flete ruta Monterrey-Laredo",
            ReferenceNumber: "SPEI-9988776611",
            BeneficiaryOrClientName: "Cliente Monterrey S.A.",
            BeneficiaryRfc: "CMO950101ABC");

        var result = await _service.CreateBankMovementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(35000m);
        result.Value.MovementType.Should().Be("INGRESO");

        var account = await _dbContext.BankAccounts.FindAsync(1);
        account!.CurrentBalance.Should().Be(135000m); 
    }

    [Fact]
    public async Task CreateBankMovement_Egreso_DecreasesAccountBalance()
    {

        var request = new CreateBankMovementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            MovementType: "EGRESO",
            Category: "DISPERSION_NOMINA",
            Amount: 40000m,
            Concept: "Dispersión quincenal de operadores",
            ReferenceNumber: "SPEI-DISP-0012",
            BeneficiaryOrClientName: "Nómina Operadores",
            BeneficiaryRfc: null);

        var result = await _service.CreateBankMovementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(40000m);

        var account = await _dbContext.BankAccounts.FindAsync(1);
        account!.CurrentBalance.Should().Be(60000m); 
    }

    [Fact]
    public async Task ReconcileMovement_ValidStatementFolio_MarksAsReconciled()
    {

        var createRequest = new CreateBankMovementRequest(
            CompanyId: 1,
            BankAccountId: 1,
            MovementType: "INGRESO",
            Category: "COBRO_CLIENTE",
            Amount: 15000m,
            Concept: "Depósito cheque",
            ReferenceNumber: "CHQ-9812",
            BeneficiaryOrClientName: "Cliente A",
            BeneficiaryRfc: "CAA800101XYZ");

        var movementResult = await _service.CreateBankMovementAsync(createRequest);
        movementResult.IsSuccess.Should().BeTrue();

        var reconcileRequest = new ReconcileBankMovementRequest(
            BankStatementFolio: "EDO-CTA-2026-02",
            BankStatementDateUtc: DateTime.UtcNow.AddDays(-1),
            Notes: "Conciliación mensual confirmada con extracto bancario");

        var result = await _service.ReconcileMovementAsync(movementResult.Value.Id, reconcileRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("CONCILIADO");
        result.Value.IsReconciled.Should().BeTrue();
        result.Value.BankStatementFolio.Should().Be("EDO-CTA-2026-02");
    }

    [Fact]
    public async Task CreatePaymentComplement_ValidRequest_CalculatesInstallmentBalances()
    {

        var request = new CreatePaymentComplementRequest(
            CompanyId: 1,
            ClientId: 10,
            ClientRfc: "FME910712ABC",
            ClientBusinessName: "Fletes Monterrey Express S.A. de C.V.",
            PaymentDateUtc: DateTime.UtcNow.AddHours(-12),
            PaymentForm: "03",
            Currency: "MXN",
            BankMovementId: null,
            RelatedDocuments: new List<PaymentComplementDocItemRequest>
            {
                new(
                    RelatedInvoiceId: 101,
                    InstallmentNumber: 1,
                    PreviousBalanceAmount: 80000m,
                    PaidAmount: 50000m)
            });

        var result = await _service.CreatePaymentComplementAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAmountPaid.Should().Be(50000m);
        result.Value.Status.Should().Be("BORRADOR");
        result.Value.RelatedDocuments.Should().HaveCount(1);
        result.Value.RelatedDocuments[0].PreviousBalanceAmount.Should().Be(80000m);
        result.Value.RelatedDocuments[0].PaidAmount.Should().Be(50000m);
        result.Value.RelatedDocuments[0].OutstandingBalanceAmount.Should().Be(30000m); 
    }

    [Fact]
    public async Task StampPaymentComplement_OfflinePacEmulator_TransitionsToTimbradoWithUuid()
    {

        var request = new CreatePaymentComplementRequest(
            CompanyId: 1,
            ClientId: 10,
            ClientRfc: "FME910712ABC",
            ClientBusinessName: "Fletes Monterrey Express S.A. de C.V.",
            PaymentDateUtc: DateTime.UtcNow.AddHours(-5),
            PaymentForm: "03",
            Currency: "MXN",
            BankMovementId: null,
            RelatedDocuments: new List<PaymentComplementDocItemRequest>
            {
                new(
                    RelatedInvoiceId: 102,
                    InstallmentNumber: 1,
                    PreviousBalanceAmount: 40000m,
                    PaidAmount: 40000m)
            });

        var createResult = await _service.CreatePaymentComplementAsync(request);
        createResult.IsSuccess.Should().BeTrue();

        var stampResult = await _service.StampPaymentComplementAsync(createResult.Value.Id);

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Status.Should().Be("TIMBRADO");
        stampResult.Value.Stamp.Should().NotBeNull();
        stampResult.Value.Stamp!.SatUuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.Stamp.CfdiStamp.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.Stamp.SatStamp.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.Stamp.PacProvider.Should().Be("Sandbox");
    }

    [Fact]
    public async Task CancelPaymentComplement_Timbrado_TransitionsToCancelado()
    {

        var request = new CreatePaymentComplementRequest(
            CompanyId: 1,
            ClientId: 10,
            ClientRfc: "FME910712ABC",
            ClientBusinessName: "Fletes Monterrey Express S.A. de C.V.",
            PaymentDateUtc: DateTime.UtcNow.AddHours(-2),
            PaymentForm: "03",
            Currency: "MXN",
            BankMovementId: null,
            RelatedDocuments: new List<PaymentComplementDocItemRequest>
            {
                new(
                    RelatedInvoiceId: 103,
                    InstallmentNumber: 1,
                    PreviousBalanceAmount: 20000m,
                    PaidAmount: 20000m)
            });

        var createResult = await _service.CreatePaymentComplementAsync(request);
        var stampResult = await _service.StampPaymentComplementAsync(createResult.Value.Id);
        stampResult.IsSuccess.Should().BeTrue();

        var cancelResult = await _service.CancelPaymentComplementAsync(stampResult.Value.Id, motive: "02");

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Status.Should().Be("CANCELADO");
    }

    [Fact]
    public void MultiTenantPolicy_Company2Vortex_EnforcesStrict48HourSlaOnComplement()
    {

        var oldDate = DateTime.UtcNow.AddHours(-60); 
        var complement = new PaymentComplement(99, 2, "REP-RL-0099", "REP", 10, "FME910712ABC", "Cliente Vortex", 25000m)
        {
            PaymentDateUtc = oldDate,
            RelatedDocuments = new List<PaymentComplementItem>
            {
                new() { RelatedInvoiceFolio = "F-01", PreviousBalanceAmount = 25000m, PaidAmount = 25000m }
            }
        };

        var policy = _policyProvider.GetPolicy<ITreasuryPolicy>(2);

        var validation = policy.ValidatePaymentComplement(complement, oldDate);

        validation.IsAllowed.Should().BeFalse();
        validation.Message.Should().Contain("48 hrs");
    }

    [Fact]
    public void MultiTenantPolicy_Company2Vortex_EnforcesStrictReconciliationThreshold()
    {

        var account = new BankAccount(2, 2, "Banorte", "9876543210", "072180009876543219", "Operativa", "CHEQUES", "MXN", 50000m);
        var pendingMovements = new List<BankMovement>
        {
            new(100, 2, 2, "MOV-0100", "INGRESO", "COBRO_CLIENTE", 60000m, "Pago de flete", "SPEI-01")
            {
                MovementDateUtc = DateTime.UtcNow.AddDays(-10),
                Status = "REGISTRADO"
            }
        };

        var policy = _policyProvider.GetPolicy<ITreasuryPolicy>(2);

        var health = policy.EvaluateAccountHealth(account, pendingMovements);

        health.IsHealthy.Should().BeFalse();
        health.Status.Should().Be("BLOQUEO_CONCILIACION_ESTRICTA");
        health.Message.Should().Contain("umbral de tolerancia");
    }
}
