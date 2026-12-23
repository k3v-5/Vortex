using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Tests.Features;

public class PettyCashTests
{
    private readonly VortexDbContext _context;
    private readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    private readonly PettyCashService _service;

    public PettyCashTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PettyCashTestsDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();

        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IPettyCashPolicy>(1))
            .Returns(new DefaultPettyCashPolicy());

        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IPettyCashPolicy>(2))
            .Returns(new StrictProfilePettyCashPolicy());

        _service = new PettyCashService(_context, _mockPolicyProvider.Object);
    }

    [Fact]
    public void DefaultPolicy_AllowsExpenseBelowLimitWithoutCfdi()
    {
        var policy = new DefaultPettyCashPolicy();
        var (isAllowed, error) = policy.ValidateExpense(1500m, false, null);

        isAllowed.Should().BeTrue();
        error.Should().BeNull();
    }

    [Fact]
    public void DefaultPolicy_RejectsExpenseAboveLimitWithoutCfdi()
    {
        var policy = new DefaultPettyCashPolicy();
        var (isAllowed, error) = policy.ValidateExpense(2500m, false, null);

        isAllowed.Should().BeFalse();
        error.Should().Contain("CFDI");
    }

    [Fact]
    public void SpecializedPolicy_RejectsExpenseAbove500WithoutCfdi()
    {
        var policy = new StrictProfilePettyCashPolicy();
        var (isAllowed, error) = policy.ValidateExpense(800m, false, null);

        isAllowed.Should().BeFalse();
        error.Should().Contain("Control Interno/Seguridad");
    }

    [Fact]
    public void SpecializedPolicy_RequiresZeroAuditDiscrepancy()
    {
        var policy = new StrictProfilePettyCashPolicy();
        var (isCompliant, verdict) = policy.EvaluateAuditResult(10.0m);

        isCompliant.Should().BeFalse();
        verdict.Should().Be("SOBRANTE_NO_PERMITIDO");

        var (isCompliantZero, verdictZero) = policy.EvaluateAuditResult(0.0m);
        isCompliantZero.Should().BeTrue();
        verdictZero.Should().Be("CUADRADA");
    }

    [Fact]
    public void DefaultPolicy_AllowsAuditDiscrepancyWithinTolerance()
    {
        var policy = new DefaultPettyCashPolicy();
        var (isCompliant, verdict) = policy.EvaluateAuditResult(35.0m);

        isCompliant.Should().BeTrue();
        verdict.Should().Be("SOBRANTE_TOLERABLE");

        var (isCompliantExcess, verdictExcess) = policy.EvaluateAuditResult(-80.0m);
        isCompliantExcess.Should().BeFalse();
        verdictExcess.Should().Be("FALTANTE_CRITICO");
    }

    [Fact]
    public async Task CreateFund_GeneratesNewActiveFund()
    {
        var dto = new CreatePettyCashFundDto(
            CompanyId: 1,
            FundCode: "CC-TEST-01",
            FundName: "Caja Chica Patio Test",
            CustodianEmployeeId: 15,
            CustodianFullName: "Carlos Méndez",
            AssignedLimitAmount: 10000m,
            GeneralLedgerAccount: "1105-001-099",
            BankAccountId: 1,
            OperatingYardCode: "PATIO-TEST",
            Notes: "Fondo de prueba para taller"
        );

        var result = await _service.CreateFundAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.FundCode.Should().Be("CC-TEST-01");
        result.Value.CurrentBalance.Should().Be(10000m);
        result.Value.Status.Should().Be("ACTIVA");
    }

    [Fact]
    public async Task RegisterTransaction_DecrementsCurrentBalance()
    {

        var fundDto = new CreatePettyCashFundDto(
            CompanyId: 1,
            FundCode: "CC-EXP-01",
            FundName: "Caja Chica Gastos",
            CustodianEmployeeId: 15,
            CustodianFullName: "Carlos Méndez",
            AssignedLimitAmount: 5000m,
            GeneralLedgerAccount: "1105-001-099",
            BankAccountId: 1,
            OperatingYardCode: "PATIO-EXP",
            Notes: null
        );
        var fund = await _service.CreateFundAsync(fundDto);

        var txDto = new RegisterPettyCashTransactionDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            TransactionType: "GASTO_COMPROBADO",
            ExpenseCategoryId: null,
            BeneficiaryEmployeeId: null,
            BeneficiaryName: "Tornillos y Herramientas S.A.",
            SupplierRfc: "TYH990101AB1",
            SupplierName: "Tornillos y Herramientas S.A.",
            ConceptDescription: "Compra de abrazaderas y tuercas grado 8",
            Subtotal: 1034.48m,
            TaxAmount: 165.52m,
            RetainedTaxAmount: 0m,
            TotalAmount: 1200m,
            ProofTicketFolio: "TICK-8841",
            CfdiUuid: null,
            RequiresWorkOrder: false,
            WorkOrderId: null,
            UnitEconomicNumber: "T-101",
            Notes: "Comprobado con ticket",
            Items: null
        );

        var txResult = await _service.CreateTransactionAsync(txDto);

        txResult.IsSuccess.Should().BeTrue();
        txResult.Value.Status.Should().Be("COMPROBADO");

        var updatedFund = await _service.GetFundByIdAsync(fund.Value.Id, 1);
        updatedFund.Value.CurrentBalance.Should().Be(3800m);
        updatedFund.Value.PendingReplenishmentAmount.Should().Be(1200m);
    }

    [Fact]
    public async Task RegisterTransaction_RejectsWhenInsufficientBalance()
    {
        var fundDto = new CreatePettyCashFundDto(
            CompanyId: 1,
            FundCode: "CC-LOW-01",
            FundName: "Caja Chica Bajo Saldo",
            CustodianEmployeeId: 15,
            CustodianFullName: "Carlos Méndez",
            AssignedLimitAmount: 500m,
            GeneralLedgerAccount: "1105-001-099",
            BankAccountId: 1,
            OperatingYardCode: "PATIO-LOW",
            Notes: null
        );
        var fund = await _service.CreateFundAsync(fundDto);

        var txDto = new RegisterPettyCashTransactionDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            TransactionType: "GASTO_COMPROBADO",
            ExpenseCategoryId: null,
            BeneficiaryEmployeeId: null,
            BeneficiaryName: "Refaccionaria del Centro",
            SupplierRfc: "RDC990101AB1",
            SupplierName: "Refaccionaria del Centro",
            ConceptDescription: "Compra de alternador",
            Subtotal: 800m,
            TaxAmount: 128m,
            RetainedTaxAmount: 0m,
            TotalAmount: 928m,
            ProofTicketFolio: "FAC-123",
            CfdiUuid: "11111111-2222-3333-4444-555555555555",
            RequiresWorkOrder: false,
            WorkOrderId: null,
            UnitEconomicNumber: null,
            Notes: null,
            Items: null
        );

        var txResult = await _service.CreateTransactionAsync(txDto);

        txResult.IsSuccess.Should().BeFalse();
        txResult.Error.Should().Contain("Saldo insuficiente");
    }

    [Fact]
    public async Task AuthorizeTransaction_UpdatesStatusToAuthorized()
    {
        var fund = await _service.CreateFundAsync(new CreatePettyCashFundDto(
            CompanyId: 1,
            FundCode: "CC-AUTH-01",
            FundName: "Caja Chica Autorización",
            CustodianEmployeeId: 15,
            CustodianFullName: "Carlos Méndez",
            AssignedLimitAmount: 8000m,
            GeneralLedgerAccount: "1105-001-099",
            BankAccountId: 1,
            OperatingYardCode: "PATIO-AUTH",
            Notes: null
        ));

        var tx = await _service.CreateTransactionAsync(new RegisterPettyCashTransactionDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            TransactionType: "VALE_PROVISIONAL",
            ExpenseCategoryId: null,
            BeneficiaryEmployeeId: 1,
            BeneficiaryName: "Juan Pérez",
            SupplierRfc: null,
            SupplierName: null,
            ConceptDescription: "Vale para maniobras",
            Subtotal: 1000m,
            TaxAmount: 0m,
            RetainedTaxAmount: 0m,
            TotalAmount: 1000m,
            ProofTicketFolio: "VALE-01",
            CfdiUuid: null,
            RequiresWorkOrder: false,
            WorkOrderId: null,
            UnitEconomicNumber: null,
            Notes: null,
            Items: null
        ));

        var authResult = await _service.AuthorizeTransactionAsync(new AuthorizePettyCashTransactionDto(
            TransactionId: tx.Value.Id,
            AuthorizedBy: "Ing. Alberto Morales",
            Action: "AUTORIZAR",
            Notes: "Aprobado para despacho urgente"
        ), 1);

        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADO");
        authResult.Value.AuthorizedBy.Should().Be("Ing. Alberto Morales");
    }

    [Fact]
    public async Task RequestAndDisburseReplenishment_RestoresFundBalance()
    {

        var fund = await _service.CreateFundAsync(new CreatePettyCashFundDto(
            CompanyId: 1,
            FundCode: "CC-REP-01",
            FundName: "Caja Chica Reposición Test",
            CustodianEmployeeId: 15,
            CustodianFullName: "Carlos Méndez",
            AssignedLimitAmount: 10000m,
            GeneralLedgerAccount: "1105-001-099",
            BankAccountId: 1,
            OperatingYardCode: "PATIO-REP",
            Notes: null
        ));

        var tx1 = await _service.CreateTransactionAsync(new RegisterPettyCashTransactionDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            TransactionType: "GASTO_COMPROBADO",
            ExpenseCategoryId: null,
            BeneficiaryEmployeeId: null,
            BeneficiaryName: "Ferretería Industrial",
            SupplierRfc: null,
            SupplierName: null,
            ConceptDescription: "Insumos de patio",
            Subtotal: 1500m,
            TaxAmount: 0m,
            RetainedTaxAmount: 0m,
            TotalAmount: 1500m,
            ProofTicketFolio: "TICK-1",
            CfdiUuid: null,
            RequiresWorkOrder: false,
            WorkOrderId: null,
            UnitEconomicNumber: null,
            Notes: null,
            Items: null
        ));

        var tx2 = await _service.CreateTransactionAsync(new RegisterPettyCashTransactionDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            TransactionType: "GASTO_COMPROBADO",
            ExpenseCategoryId: null,
            BeneficiaryEmployeeId: null,
            BeneficiaryName: "Refaccionaria El Águila",
            SupplierRfc: null,
            SupplierName: null,
            ConceptDescription: "Líquido de frenos y lubricante",
            Subtotal: 1800m,
            TaxAmount: 0m,
            RetainedTaxAmount: 0m,
            TotalAmount: 1800m,
            ProofTicketFolio: "TICK-2",
            CfdiUuid: null,
            RequiresWorkOrder: false,
            WorkOrderId: null,
            UnitEconomicNumber: null,
            Notes: null,
            Items: null
        ));

        var repResult = await _service.RequestReplenishmentAsync(new RequestPettyCashReplenishmentDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            RequestedBy: "Carlos Méndez",
            TransactionIdsToInclude: new List<int> { tx1.Value.Id, tx2.Value.Id },
            Notes: "Reposición quincenal"
        ));

        repResult.IsSuccess.Should().BeTrue();
        repResult.Value.TotalReplenishmentAmount.Should().Be(3300m);
        repResult.Value.Status.Should().Be("SOLICITADA");

        var disburseResult = await _service.DisburseReplenishmentAsync(new DisbursePettyCashReplenishmentDto(
            ReplenishmentId: repResult.Value.Id,
            AuthorizedBy: "Lic. Tesorería",
            BankDisbursementReference: "SPEI-BBVA-998811",
            AccountingVoucherNumber: "POL-EG-2026-0044",
            Notes: "Transferencia liquidada exitosamente"
        ), 1);

        disburseResult.IsSuccess.Should().BeTrue();
        disburseResult.Value.Status.Should().Be("DISPERSADA_BANCO");

        var finalFund = await _service.GetFundByIdAsync(fund.Value.Id, 1);
        finalFund.Value.CurrentBalance.Should().Be(10000m);
        finalFund.Value.PendingReplenishmentAmount.Should().Be(0m);
    }

    [Fact]
    public async Task ExecuteAuditCount_EvaluatesSquareOrDiscrepancy()
    {
        var fund = await _service.CreateFundAsync(new CreatePettyCashFundDto(
            CompanyId: 1,
            FundCode: "CC-ARQ-01",
            FundName: "Caja Chica Arqueo",
            CustodianEmployeeId: 15,
            CustodianFullName: "Carlos Méndez",
            AssignedLimitAmount: 20000m,
            GeneralLedgerAccount: "1105-001-099",
            BankAccountId: 1,
            OperatingYardCode: "PATIO-ARQ",
            Notes: null
        ));

        var auditResult = await _service.ProcessAuditCountAsync(new ExecutePettyCashAuditCountDto(
            CompanyId: 1,
            PettyCashFundId: fund.Value.Id,
            AuditorName: "C.P. Auditor Externo",
            CashCountedAmount: 14000m,
            PendingVouchersAmount: 2000m,
            PendingInvoicesAmount: 4000m,
            CustodianSignatureToken: "SIG-CUSTODIO",
            AuditorSignatureToken: "SIG-AUDITOR",
            Notes: "Arqueo sorpresa de fin de mes"
        ));

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value.TotalPhysicalBalance.Should().Be(20000m);
        auditResult.Value.DifferenceAmount.Should().Be(0m);
        auditResult.Value.AuditResult.Should().Be("CUADRADA");
    }
}
