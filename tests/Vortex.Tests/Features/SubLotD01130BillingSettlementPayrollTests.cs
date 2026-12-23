using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01130BillingSettlementPayrollTests
{
    private static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: "SubLotD01130BSP_" + Guid.NewGuid().ToString())
            .Options;
        var context = new VortexDbContext(options);

        context.Companies.Add(new Company(1, "Vortex Logistics Uno SA", "Vortex Uno", "VLU010101AAA", "VL1"));
        context.Companies.Add(new Company(2, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
        context.SaveChanges();

        return context;
    }

    private static (TreasuryService Service, VortexDbContext Context) CreateTreasuryService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);
        var pacService = new Mock<IPacTimbradoService>();
        var logger = new Mock<ILogger<TreasuryService>>();

        var v1 = new Mock<IValidator<CreateBankAccountRequest>>();
        var v2 = new Mock<IValidator<CreateBankMovementRequest>>();
        var v3 = new Mock<IValidator<ReconcileBankMovementRequest>>();
        var v4 = new Mock<IValidator<CreatePaymentComplementRequest>>();

        var service = new TreasuryService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            pacService.Object,
            logger.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object);

        return (service, context);
    }

    private static (PayrollService Service, VortexDbContext Context) CreatePayrollService()
    {
        var context = CreateInMemoryDbContext();
        var policyProvider = new Mock<ITenantPolicyProvider>();
        var tenantContext = new Mock<ITenantContext>();
        tenantContext.Setup(c => c.CurrentCompanyId).Returns(1);

        var v1 = new Mock<IValidator<CreatePayrollEnginePeriodRequest>>();
        var v2 = new Mock<IValidator<AuthorizePayrollEnginePeriodRequest>>();
        var v3 = new Mock<IValidator<CalculatePayrollEngineReceiptRequest>>();
        var v4 = new Mock<IValidator<CreatePayrollEnginePerceptionRequest>>();
        var v5 = new Mock<IValidator<CreatePayrollEngineDeductionRequest>>();
        var v6 = new Mock<IValidator<PayrollEngineGrossNetSimulationRequest>>();

        var service = new PayrollService(
            context,
            policyProvider.Object,
            tenantContext.Object,
            v1.Object,
            v2.Object,
            v3.Object,
            v4.Object,
            v5.Object,
            v6.Object);

        return (service, context);
    }

    [Fact]
    public async Task L664_VendorInvoiceBatch_RequiresSearchFilter_AndAuthorizesBatch()
    {
        var context = CreateInMemoryDbContext();
        var service = new BillingAndCfdiService(context, NullLogger<BillingAndCfdiService>.Instance, null);

        var inv = new VendorInvoiceBatchApprovalRecord
        {
            CompanyId = 1,
            InvoiceFolio = "9988",
            InvoiceSeries = "A",
            FiscalUuid = "4444AAAA-BBBB-CCCC-DDDD-EEEEFFFF0001",
            IssuerRfc = "LLM850101XYZ",
            IssuerName = "LLANTAS Y REFACCIONES DEL NORTE",
            ReceiverRfc = "VLU010101AAA",
            ReceiverName = "VORTEX LOGISTICS",
            InvoiceDate = DateTime.UtcNow,
            SubtotalAmount = 20000.0000m,
            TaxAmount = 3200.0000m,
            TotalAmount = 23200.0000m,
            Status = "PENDIENTE"
        };
        context.VendorInvoiceBatchApprovalRecords.Add(inv);
        await context.SaveChangesAsync();

        // 1. Search without criteria fails
        var emptyFilterResult = await service.SearchVendorInvoicesForAuthorizationAsync(new VendorInvoiceSearchFilterDto(1));
        emptyFilterResult.IsSuccess.Should().BeFalse();
        emptyFilterResult.Error.Should().Contain("Proporciona al menos un criterio de búsqueda");

        // 2. Search with Folio succeeds
        var searchResult = await service.SearchVendorInvoicesForAuthorizationAsync(new VendorInvoiceSearchFilterDto(1, InvoiceFolio: "9988"));
        searchResult.IsSuccess.Should().BeTrue();
        searchResult.Value.Should().HaveCount(1);

        // 3. Authorize batch
        var authBatchResult = await service.AuthorizeVendorInvoiceBatchAsync(new AuthorizeVendorInvoiceBatchRequest(1, new List<int> { inv.Id }, null, "auditor_fiscal"));
        authBatchResult.IsSuccess.Should().BeTrue();
        authBatchResult.Value.AuthorizedCount.Should().Be(1);

        var updatedInv = await context.VendorInvoiceBatchApprovalRecords.FindAsync(inv.Id);
        updatedInv!.Status.Should().Be("AUTORIZADO");
        updatedInv.AuthorizedBy.Should().Be("auditor_fiscal");
    }

    [Fact]
    public async Task L666_DriverSettlement_AccountingPeriodGuard_AndNegativeBalanceAgreements()
    {
        var (service, context) = CreateTreasuryService();

        var posSettlement = new DriverSettlementAuthorizationRecord
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-001",
            OperatorId = 15,
            OperatorName = "JORGE MARTINEZ",
            BaseName = "NUEVO LAREDO",
            GrossAmount = 15000.0000m,
            DeductionsAmount = 3000.0000m,
            NetAmount = 12000.0000m,
            Status = "PENDIENTE"
        };
        var negSettlement = new DriverSettlementAuthorizationRecord
        {
            CompanyId = 1,
            SettlementFolio = "LIQ-2026-002",
            OperatorId = 22,
            OperatorName = "PEDRO RAMIREZ",
            BaseName = "MONTERREY",
            GrossAmount = 4000.0000m,
            DeductionsAmount = 6500.0000m,
            NetAmount = -2500.0000m,
            Status = "PENDIENTE"
        };
        context.DriverSettlementAuthorizationRecords.AddRange(posSettlement, negSettlement);
        await context.SaveChangesAsync();

        // 1. Guard: Cannot authorize if accounting period closed
        var closedPeriodFail = await service.AuthorizeDriverSettlementBatchAsync(new AuthorizeDriverSettlementBatchRequest(
            1, new List<int> { posSettlement.Id, negSettlement.Id }, "admin_liquidaciones", IsAccountingPeriodOpen: false));
        closedPeriodFail.IsSuccess.Should().BeFalse();
        closedPeriodFail.Error.Should().Contain("no hay ningún periodo contable abierto");

        // 2. Authorize batch with open accounting period
        var authResult = await service.AuthorizeDriverSettlementBatchAsync(new AuthorizeDriverSettlementBatchRequest(
            1, new List<int> { posSettlement.Id, negSettlement.Id }, "admin_liquidaciones", IsAccountingPeriodOpen: true));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.TotalAuthorized.Should().Be(2);
        authResult.Value.NetPositiveTotal.Should().Be(12000.0000m);
        authResult.Value.NetNegativeTotal.Should().Be(2500.0000m);
        authResult.Value.NegativeAgreementsAuthorized.Should().Be(1);
        authResult.Value.NotificationsSentCount.Should().Be(2);

        var updatedNeg = await context.DriverSettlementAuthorizationRecords.FindAsync(negSettlement.Id);
        updatedNeg!.AgreementAuthorized.Should().BeTrue();
        updatedNeg.NotificationSent.Should().BeTrue();
        updatedNeg.FiscalUuid.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task L667_PrePayroll_DetailAndSummary_AuthorizeAndRecalculate()
    {
        var (service, context) = CreatePayrollService();

        var rec1 = new PrePayrollAuthorizationRecord
        {
            CompanyId = 1,
            PayrollCatalogId = 1,
            PeriodNumber = 12,
            PeriodType = 1,
            EmployeeNumber = "EMP-001",
            EmployeeName = "LUIS HERNANDEZ",
            CategoryName = "OPERADOR FORANEO",
            GrossSalary = 8000.0000m,
            TotalPerceptions = 2500.0000m,
            TotalDeductions = 1200.0000m,
            NetSalary = 9300.0000m,
            Status = "PENDIENTE"
        };
        var rec2 = new PrePayrollAuthorizationRecord
        {
            CompanyId = 1,
            PayrollCatalogId = 1,
            PeriodNumber = 12,
            PeriodType = 1,
            EmployeeNumber = "EMP-002",
            EmployeeName = "MIGUEL TORRES",
            CategoryName = "MECANICO",
            GrossSalary = 6000.0000m,
            TotalPerceptions = 1500.0000m,
            TotalDeductions = 800.0000m,
            NetSalary = 6700.0000m,
            Status = "PENDIENTE"
        };
        context.PrePayrollAuthorizationRecords.AddRange(rec1, rec2);
        await context.SaveChangesAsync();

        // 1. Query summary
        var summary = await service.GetPrePayrollSummaryAsync(new PrePayrollFilterDto(1, PeriodNumber: 12));
        summary.IsSuccess.Should().BeTrue();
        summary.Value.Should().HaveCount(1);
        summary.Value[0].TotalReceipts.Should().Be(2);

        // 2. Authorize batch
        var authResult = await service.AuthorizePrePayrollBatchAsync(new AuthorizePrePayrollBatchRequest(1, "RESUMEN", 12, "jefe_nomina"));
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.AuthorizedCount.Should().Be(2);

        // 3. Cancel batch
        var cancelResult = await service.CancelPrePayrollBatchAsync(new CancelPrePayrollBatchRequest(1, 12, "jefe_nomina"));
        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.CanceledCount.Should().Be(2);

        // 4. Recalculate
        var recalcResult = await service.RecalculatePrePayrollAmountsAsync(new RecalculatePrePayrollAmountsRequest(1, 12, "jefe_nomina"));
        recalcResult.IsSuccess.Should().BeTrue();
        recalcResult.Value.RecalculatedCount.Should().Be(2);
    }
}
