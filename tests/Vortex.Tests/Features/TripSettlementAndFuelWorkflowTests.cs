using System;
using System.Threading.Tasks;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Application.Features.Settlement.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class TripSettlementAndFuelWorkflowTests
{
    private readonly SettlementService _service;

    public TripSettlementAndFuelWorkflowTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexSettlementDb_Workflow_{Guid.NewGuid()}")
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);
        tenantContextMock.Setup(t => t.CurrentUser).Returns("auditor@vortextransportes.mx");

        var dbContext = new VortexDbContext(options, tenantContextMock.Object);

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddTransient<DefaultTripSettlementPolicy>();
        serviceCollection.AddTransient<StrictProfileTripSettlementPolicy>();
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(serviceProvider);

        var createSettlementValidator = new CreateTripSettlementValidator();
        var addExpenseValidator = new AddSettlementExpenseValidator();
        var addAdvanceValidator = new AddSettlementAdvanceValidator();
        var createFuelLoadValidator = new CreateFuelLoadValidator();
        var logger = NullLogger<SettlementService>.Instance;

        _service = new SettlementService(
            dbContext,
            policyProvider,
            tenantContextMock.Object,
            logger,
            createSettlementValidator,
            addExpenseValidator,
            addAdvanceValidator,
            createFuelLoadValidator);
    }

    [Fact]
    public async Task SettlementService_FullWorkflow_CreateExpenseAdvanceAuthorizeAndPay()
    {
        var createRequest = new CreateTripSettlementRequest(
            CompanyId: 1,
            AssignmentOrderId: 101,
            OperatorId: 1,
            UnitId: 1,
            InitialOdometerKm: 50000m,
            FinalOdometerKm: 51000m,
            BaseFreightAmount: 16000m,
            RouteDescription: "Monterrey -> Laredo",
            TotalBonusesAmount: 800m);

        var createResult = await _service.CreateSettlementAsync(createRequest);
        createResult.IsSuccess.Should().BeTrue();
        var settlementId = createResult.Value.Id;
        createResult.Value.TotalKmTraveled.Should().Be(1000m);
        createResult.Value.Status.Should().Be("BORRADOR");

        var expenseRequest = new AddSettlementExpenseRequest(
            ExpenseType: "CASETA_PEAJE",
            Amount: 1100m,
            VoucherOrTicketNumber: "TK-0992",
            ElectronicTagOrUuid: "TAG-IAVE-1122",
            Notes: "Casetas Autopista");

        var expenseResult = await _service.CreateExpenseAsync(settlementId, expenseRequest);
        expenseResult.IsSuccess.Should().BeTrue();
        expenseResult.Value.TotalExpensesAmount.Should().Be(1100m);

        var advanceRequest = new AddSettlementAdvanceRequest(
            Amount: 3000m,
            PaymentMethod: "TRANSFERENCIA",
            ReferenceNumber: "ANT-8811",
            Comments: "Viáticos");

        var advanceResult = await _service.CreateAdvanceAsync(settlementId, advanceRequest);
        advanceResult.IsSuccess.Should().BeTrue();
        advanceResult.Value.TotalAdvancesAmount.Should().Be(3000m);
        advanceResult.Value.NetAmountToPay.Should().Be(14900m);

        var excessiveAdvance = new AddSettlementAdvanceRequest(Amount: 3000m);
        var excessiveResult = await _service.CreateAdvanceAsync(settlementId, excessiveAdvance);
        excessiveResult.IsSuccess.Should().BeFalse();
        excessiveResult.Error.Should().Contain("$5,000.00");

        var authRequest = new AuthorizeSettlementRequest(
            BankDepositReference: "DISP-PRE-001",
            Comments: "Aprobada para dispersión");

        var authResult = await _service.AuthorizeSettlementAsync(settlementId, authRequest);
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.Status.Should().Be("AUTORIZADA");

        var payResult = await _service.PaySettlementAsync(settlementId, "BBVA-TRANSFER-998822");
        payResult.IsSuccess.Should().BeTrue();
        payResult.Value.Status.Should().Be("PAGADA");
        payResult.Value.PaidAtUtc.Should().NotBeNull();
        payResult.Value.BankDepositReference.Should().Be("BBVA-TRANSFER-998822");
    }

    [Fact]
    public async Task SettlementService_FuelAudit_ShouldEvaluateEfficiencyAndAdjustSettlementTotals()
    {
        var createRequest = new CreateTripSettlementRequest(
            CompanyId: 1,
            AssignmentOrderId: 202,
            OperatorId: 2,
            UnitId: 2,
            InitialOdometerKm: 80000m,
            FinalOdometerKm: 81200m,
            BaseFreightAmount: 20000m);

        var settlementRes = await _service.CreateSettlementAsync(createRequest);
        var settlementId = settlementRes.Value.Id;

        var fuelLoadRequest = new CreateFuelLoadRequest(
            CompanyId: 1,
            AssignmentOrderId: 202,
            UnitId: 2,
            OperatorId: 2,
            OdometerKm: 80600m,
            Liters: 600m,
            PricePerLiter: 24.50m,
            SourceType: "AUTOCONSUMO_PATIO");

        await _service.CreateFuelLoadAsync(fuelLoadRequest);

        var auditResult = await _service.AuditSettlementFuelAsync(settlementId, fuelPricePerLiter: 24.50m);

        auditResult.IsSuccess.Should().BeTrue();
        auditResult.Value.IsConforming.Should().BeFalse();
        auditResult.Value.ActualEfficiencyKmPerLiter.Should().Be(2.0m);
        auditResult.Value.FuelDeductionAmount.Should().Be(1837.50m);
        auditResult.Value.Status.Should().Be("SOBRECONSUMO_PENALIZABLE");

        var updatedSettlement = await _service.GetSettlementByIdAsync(settlementId);
        updatedSettlement.IsSuccess.Should().BeTrue();
        updatedSettlement.Value.FuelDeductionAmount.Should().Be(1837.50m);
        updatedSettlement.Value.NetAmountToPay.Should().Be(18162.50m);
    }

    [Fact]
    public async Task SettlementService_CreateFuelLoad_WithVoucher_ShouldPersistSuccessfully()
    {
        var request = new CreateFuelLoadRequest(
            CompanyId: 1,
            AssignmentOrderId: 303,
            UnitId: 1,
            OperatorId: 1,
            OdometerKm: 90000m,
            Liters: 250m,
            PricePerLiter: 24.60m,
            SourceType: "ESTACION_CONVENIO",
            StationName: "Gasolinera Monterrey Norte",
            TicketOrInvoiceUuid: "UUID-SAT-998877",
            VoucherNumber: "VALE-2026-901");

        var result = await _service.CreateFuelLoadAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("CD-");
        result.Value.Liters.Should().Be(250m);
        result.Value.PricePerLiter.Should().Be(24.60m);
        result.Value.SubtotalAmount.Should().Be(6150.00m);
        result.Value.TaxAmount.Should().Be(984.00m);
        result.Value.TotalAmount.Should().Be(7134.00m);
        result.Value.Voucher.Should().NotBeNull();
        result.Value.Voucher!.VoucherNumber.Should().Be("VALE-2026-901");
        result.Value.Voucher.AuthorizedLiters.Should().Be(250m);
        result.Value.Voucher.IsRedeemed.Should().BeTrue();
    }
}
