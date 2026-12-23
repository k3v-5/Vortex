using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using FluentAssertions;
using Vortex.Application.Features.PettyCash.Dtos;
using Vortex.Application.Features.PettyCash.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class PettyCashAndExpensesPhase148Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    private readonly Mock<ITenantContext> _tenantContextMock;
    private readonly PettyCashAndExpensesService _service;

    public PettyCashAndExpensesPhase148Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PettyCashTestDb_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(1);
        _tenantContextMock.Setup(s => s.CurrentUser).Returns("TEST_USER");

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IPettyCashAndExpensesPolicy>(1))
            .Returns(new DefaultPettyCashAndExpensesPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IPettyCashAndExpensesPolicy>(2))
            .Returns(new StrictProfilePettyCashAndExpensesPolicy());

        _service = new PettyCashAndExpensesService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            new CreateOrUpdatePettyCashFundValidator(),
            new CreatePettyCashMovementValidator(),
            new AddVoucherDetailValidator(),
            new RegisterExtraordinaryExpenseValidator(),
            new AuthorizeMovementOrExpenseValidator(),
            NullLogger<PettyCashAndExpensesService>.Instance);
    }

    [Fact]
    public async Task CreateFund_ValidPayload_CreatesPettyCashFund_Successfully()
    {

        var payload = new CreateOrUpdatePettyCashFundPayload(
            FundCode: "CAJA-MTY",
            FundName: "Caja Chica Terminal Monterrey",
            TerminalOrHub: "Terminal Monterrey Norte",
            CustodianEmployeeId: 101,
            CustodianEmployeeName: "Juan Pérez García",
            AssignedAmount: 25000.0m,
            Currency: "MXN",
            BankAccountCode: "BBVA-01928374",
            AccountingAccountCode: "1102-01-001"
        );

        var result = await _service.CreateOrUpdateFundAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.FundCode.Should().Be("CAJA-MTY");
        result.Value.AssignedAmount.Should().Be(25000.0m);
        result.Value.CurrentBalance.Should().Be(25000.0m);
    }

    [Fact]
    public async Task CreateFund_EmptyName_ReturnsValidationError()
    {

        var payload = new CreateOrUpdatePettyCashFundPayload(
            FundCode: "CAJA-ERR",
            FundName: "", 
            TerminalOrHub: "Terminal Querétaro",
            CustodianEmployeeId: 102,
            CustodianEmployeeName: "Pedro López",
            AssignedAmount: 10000m,
            Currency: "MXN",
            BankAccountCode: "",
            AccountingAccountCode: ""
        );

        var result = await _service.CreateOrUpdateFundAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("El nombre del fondo es mandatorio");
    }

    [Fact]
    public async Task CreateMovement_ValidCashVoucher_DecreasesBalance_Successfully()
    {

        var fund = new OperationalCashFund
        {
            CompanyId = 1,
            FundCode = "CAJA-QRO",
            FundName = "Caja Chica Querétaro",
            TerminalOrHub = "CEDIS Querétaro",
            CustodianEmployeeId = 201,
            CustodianEmployeeName = "Carlos Méndez",
            AssignedAmount = 15000m,
            CurrentBalance = 15000m,
            Currency = "MXN"
        };
        _dbContext.OperationalCashFunds.Add(fund);
        await _dbContext.SaveChangesAsync();

        var payload = new CreatePettyCashMovementPayload(
            FundId: fund.Id,
            MovementType: "EGRESO_GASTO",
            MovementDate: DateTime.UtcNow,
            RequestingEmployeeId: 301,
            RequestingEmployeeName: "Operador Roberto Gómez",
            SubtotalAmount: 1200m,
            TaxesAmount: 192m,
            TotalAmount: 1392m,
            BeneficiaryOrPayee: "Taller Mecánico El Águila",
            ConceptReason: "Reparación menor de fuga de manguera de aire en patio",
            ReferenceFolio: "NOTA-789",
            Notes: "Comprobado con nota simple"
        );

        var result = await _service.CreateMovementAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TotalAmount.Should().Be(1392m);

        var updatedFund = await _dbContext.OperationalCashFunds.FindAsync(fund.Id);
        updatedFund!.CurrentBalance.Should().Be(15000m - 1392m);
    }

    [Fact]
    public async Task CreateMovement_ExceedsCashLimit_ReturnsPolicyError()
    {

        var fund = new OperationalCashFund
        {
            CompanyId = 1,
            FundCode = "CAJA-GDL",
            FundName = "Caja Chica Guadalajara",
            TerminalOrHub = "Terminal El Salto",
            CustodianEmployeeId = 202,
            CustodianEmployeeName = "María Fernández",
            AssignedAmount = 20000m,
            CurrentBalance = 20000m,
            Currency = "MXN"
        };
        _dbContext.OperationalCashFunds.Add(fund);
        await _dbContext.SaveChangesAsync();

        var payload = new CreatePettyCashMovementPayload(
            FundId: fund.Id,
            MovementType: "EGRESO_GASTO",
            MovementDate: DateTime.UtcNow,
            RequestingEmployeeId: 302,
            RequestingEmployeeName: "Operador Jorge Ramos",
            SubtotalAmount: 4000m,
            TaxesAmount: 0m,
            TotalAmount: 4000m, 
            BeneficiaryOrPayee: "Ferretería Industrial",
            ConceptReason: "Compra de herramienta especial",
            ReferenceFolio: "FAC-001",
            Notes: null
        );

        var result = await _service.CreateMovementAsync(payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("excede el límite máximo de efectivo");
    }

    [Fact]
    public async Task CreateMovement_InsufficientBalance_ReturnsFailure()
    {

        var fund = new OperationalCashFund
        {
            CompanyId = 1,
            FundCode = "CAJA-SLP",
            FundName = "Caja San Luis Potosí",
            TerminalOrHub = "Patio SLP",
            CustodianEmployeeId = 203,
            CustodianEmployeeName = "Laura Rivas",
            AssignedAmount = 10000m,
            CurrentBalance = 500m, 
            Currency = "MXN"
        };
        _dbContext.OperationalCashFunds.Add(fund);
        await _dbContext.SaveChangesAsync();

        var payload = new CreatePettyCashMovementPayload(
            FundId: fund.Id,
            MovementType: "EGRESO_GASTO",
            MovementDate: DateTime.UtcNow,
            RequestingEmployeeId: 303,
            RequestingEmployeeName: "Operador Luis Morales",
            SubtotalAmount: 1000m,
            TaxesAmount: 0m,
            TotalAmount: 1000m, 
            BeneficiaryOrPayee: "Cerrajería Rápida",
            ConceptReason: "Apertura forzosa de chapa de caja seca",
            ReferenceFolio: "REC-99",
            Notes: null
        );

        var result = await _service.CreateMovementAsync(payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Saldo insuficiente");
    }

    [Fact]
    public async Task AddVoucherDetail_RequiresFiscalCfdi_MissingUuid_ReturnsPolicyError()
    {

        var movement = new OperationalCashMovement
        {
            CompanyId = 1,
            FundId = 1,
            MovementFolio = "MOV-TEST-001",
            ConceptReason = "Carga de combustible de emergencia",
            TotalAmount = 2500m
        };
        _dbContext.OperationalCashMovements.Add(movement);
        await _dbContext.SaveChangesAsync();

        var payload = new AddVoucherDetailPayload(
            MovementId: movement.Id,
            ExpenseConceptId: 10,
            ExpenseConceptCode: "DIESEL", 
            ExpenseConceptName: "Diésel Emergencia",
            FiscalUuid: "", 
            InvoiceFolio: "GAS-1234",
            SupplierTaxId: "GAS901010AB1",
            SupplierName: "Gasolinera Pemex 4521",
            Subtotal: 2155.17m,
            Taxes: 344.83m,
            Total: 2500.0m,
            IsDeductibleSat: true,
            AttachmentFileName: "ticket.pdf",
            Notes: null
        );

        var result = await _service.CreateVoucherDetailAsync(payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("requieren UUID de CFDI fiscal obligatorio");
    }

    [Fact]
    public async Task RegisterExtraordinaryExpense_BelowThreshold_AutoApprovedInDefaultPolicy()
    {

        var payload = new RegisterExtraordinaryExpensePayload(
            TripAssignmentId: 501,
            TripFolio: "VIAJE-2026-999",
            DriverEmployeeId: 401,
            DriverName: "Raúl Sánchez",
            VehicleEconomicNumber: "TR-800",
            ExpenseDate: DateTime.UtcNow,
            ExpenseCategory: "MANIOBRA",
            Amount: 850m, 
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Justification: "Maniobra de descarga nocturna imprevista en patio de cliente",
            HighwayLocationOrZone: "San Nicolás de los Garza, NL",
            IsMassiveLoad: false,
            FiscalUuid: "",
            ReceiptFolio: "REC-MAN-01"
        );

        var result = await _service.CreateExtraordinaryExpenseAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be(ExtraordinaryRouteExpenseStatus.APROBADO.ToString());
        result.Value.ApprovedBy.Should().Be("AUTO_POLICY");
    }

    [Fact]
    public async Task RegisterExtraordinaryExpense_SpecializedPolicy_NeverAutoApproves()
    {

        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(2);

        var payload = new RegisterExtraordinaryExpensePayload(
            TripAssignmentId: 502,
            TripFolio: "EXP-USA-2026-001",
            DriverEmployeeId: 402,
            DriverName: "Esteban Quiroz",
            VehicleEconomicNumber: "TR-USA-50",
            ExpenseDate: DateTime.UtcNow,
            ExpenseCategory: "MANIOBRA",
            Amount: 500m, 
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Justification: "Ajuste de lona en garita aduanal de Nuevo Laredo",
            HighwayLocationOrZone: "Puente Internacional III",
            IsMassiveLoad: false,
            FiscalUuid: "",
            ReceiptFolio: "NOT-99"
        );

        var result = await _service.CreateExtraordinaryExpenseAsync(payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Status.Should().Be(ExtraordinaryRouteExpenseStatus.REGISTRADO.ToString()); 
        result.Value.ApprovedBy.Should().BeNull();
    }

    [Fact]
    public async Task ExecuteInterFundTransfer_DefaultPolicy_TransfersBalance()
    {

        var sourceFund = new OperationalCashFund
        {
            CompanyId = 1,
            FundCode = "CAJA-SUR-1",
            FundName = "Caja Chica Puebla",
            TerminalOrHub = "Terminal Puebla",
            CustodianEmployeeId = 210,
            CustodianEmployeeName = "Mario Casas",
            AssignedAmount = 20000m,
            CurrentBalance = 15000m
        };

        var targetFund = new OperationalCashFund
        {
            CompanyId = 1,
            FundCode = "CAJA-SUR-2",
            FundName = "Caja Chica Orizaba",
            TerminalOrHub = "Terminal Orizaba",
            CustodianEmployeeId = 211,
            CustodianEmployeeName = "Ana Morales",
            AssignedAmount = 10000m,
            CurrentBalance = 1000m
        };

        _dbContext.OperationalCashFunds.AddRange(sourceFund, targetFund);
        await _dbContext.SaveChangesAsync();

        var payload = new InterFundTransferPayload(
            SourceFundId: sourceFund.Id,
            TargetFundId: targetFund.Id,
            TransferAmount: 3000m,
            Reason: "Apoyo temporal para gastos operativos de cierre de mes"
        );

        var result = await _service.ProcessInterFundTransferAsync(payload);

        result.IsSuccess.Should().BeTrue();

        var updatedSource = await _dbContext.OperationalCashFunds.FindAsync(sourceFund.Id);
        var updatedTarget = await _dbContext.OperationalCashFunds.FindAsync(targetFund.Id);

        updatedSource!.CurrentBalance.Should().Be(12000m);
        updatedTarget!.CurrentBalance.Should().Be(4000m);
    }

    [Fact]
    public async Task ExecuteInterFundTransfer_SpecializedPolicy_Prohibited()
    {

        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(2);

        var payload = new InterFundTransferPayload(
            SourceFundId: 1,
            TargetFundId: 2,
            TransferAmount: 2000m,
            Reason: "Traspaso de saldo"
        );

        var result = await _service.ProcessInterFundTransferAsync(payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("La política empresarial corporativa no permite transferencias directas");
    }
}
