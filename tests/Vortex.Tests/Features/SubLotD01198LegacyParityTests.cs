using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01198LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01198_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1070_ContraReceiptInvoicesReport_ShouldFilterAndAggregateInvoices()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var cr = new CustomerContraReceipt
        {
            CompanyId = CompanyOne,
            ContraReceiptFolio = "CR-198-01",
            CustomerId = 410,
            CustomerName = "Transportes Alpha SA",
            ReceiptDateUtc = nowUtc,
            ReceivedByName = "Mesa Control"
        };
        cr.Invoices.Add(new CustomerContraReceiptInvoice
        {
            CompanyId = CompanyOne,
            FreightInvoiceId = 801,
            InvoiceSeries = "A",
            InvoiceFolio = "801",
            Subtotal = 4000m,
            VatAmount = 640m,
            RetentionVatAmount = 160m,
            TotalAmount = 4480m
        });
        ctx.CustomerContraReceipts.Add(cr);
        await ctx.SaveChangesAsync();

        var svc = new FreightBillingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<FreightBillingService>.Instance);
        var res = await svc.QueryContraReceiptInvoicesReportLegacyAsync(CompanyOne, beneficiaryName: "Alpha", contraReceiptFolio: "CR-198");
        res.IsSuccess.Should().BeTrue();
        res.Value!.RowCount.Should().Be(1);
        res.Value.GrandTotalAmount.Should().Be(4480m);
    }

    [Fact]
    public async Task L1071_And_L1072_AgreementsAndSupports_ShouldQueryConceptsSumTotalsAndDelete()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var sup = new OperatorEconomicSupport
        {
            CompanyId = CompanyOne,
            SupportCode = "CONV-198-01",
            WorkerId = 510,
            WorkerFullName = "Operador Convenio 198",
            SupportType = "UNIFORME",
            TotalAmountApproved = 3000m,
            RecoveredAmount = 1200m,
            BalanceDue = 1800m,
            MonthlyRecoveryAmount = 300m,
            ApprovalDate = nowUtc,
            Status = "ACTIVO"
        };
        ctx.OperatorEconomicSupports.Add(sup);
        await ctx.SaveChangesAsync();

        var svc = new SavingsAndLoansService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<SavingsAndLoansService>.Instance);

        var concepts = await svc.GetSupportAgreementConceptOptionsLegacyAsync(CompanyOne);
        concepts.IsSuccess.Should().BeTrue();
        concepts.Value.Should().Contain("UNIFORME");

        var rep = await svc.QuerySupportAgreementsReportLegacyAsync(CompanyOne, workerName: "Convenio 198", concept: "UNIFORME");
        rep.IsSuccess.Should().BeTrue();
        rep.Value!.RowCount.Should().Be(1);
        rep.Value.TotalApprovedAmount.Should().Be(3000m);
        rep.Value.TotalRecoveredAmount.Should().Be(1200m);

        var del = await svc.DeleteSupportAgreementLegacyAsync(CompanyOne, sup.Id, "nomina");
        del.IsSuccess.Should().BeTrue();
        del.Value!.Message.Should().Be("El Convenio fue Eliminado!.");
    }

    [Fact]
    public async Task L1073_WeeklyMaintenanceCostReport_ShouldComputeBudgetVarianceByIsoWeek()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var wo = new WorkOrder(CompanyOne, "OT-198-01", "PREVENTIVO", 10, "UN-198", 1, "Taller Norte", 120000, "Cambio aceite", "ok", "taller");
        wo.SetCosts(1200m, 2800m, 5000m);
        wo.SetSchedule(nowUtc, nowUtc.AddDays(1));
        ctx.WorkOrders.Add(wo);
        await ctx.SaveChangesAsync();

        var svc = new WorkOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<WorkOrderService>.Instance);
        var res = await svc.QueryWeeklyMaintenanceCostReportLegacyAsync(CompanyOne, nowUtc.AddDays(-1), nowUtc.AddDays(1));
        res.IsSuccess.Should().BeTrue();
        res.Value!.WeeksCount.Should().Be(1);
        res.Value.GrandEstimatedBudgetCost.Should().Be(5000m);
        res.Value.GrandActualTotalCost.Should().Be(4000m);
        res.Value.GrandVarianceAmount.Should().Be(1000m);
        res.Value.OverallUsagePercent.Should().Be(80m);
    }

    [Fact]
    public async Task L1074_And_L1075_CxpApplicationAndTripAdvances_ShouldValidateDatesAndSumTotals()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var inv = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 610,
            VendorRfc = "PRO1980101AAA",
            VendorName = "Proveedor Pagado 198",
            InvoiceSeries = "C",
            InvoiceFolio = "198",
            Subtotal = 2000m,
            TotalAmount = 2320m,
            CurrentBalance = 0m,
            PaidAmount = 2320m,
            IssueDate = nowUtc,
            DueDate = nowUtc.AddDays(10),
            ReceptionDate = nowUtc,
            CreatedBy = "seed"
        };
        ctx.VendorPayableInvoices.Add(inv);
        await ctx.SaveChangesAsync();

        ctx.VendorPayablePaymentApplications.Add(new VendorPayablePaymentApplication
        {
            CompanyId = CompanyOne,
            VendorPayableInvoiceId = inv.Id,
            PaymentReference = "SPEI-198",
            PaymentDate = nowUtc,
            AppliedAmount = 2320m,
            ExchangeRate = 1.0m,
            AppliedAmountMxn = 2320m,
            BankLayoutId = 99,
            TreasuryTransactionFolio = "POL-198",
            Status = "APPLIED",
            CreatedBy = "tesoreria"
        });

        ctx.TripAdvanceRequests.Add(new TripAdvanceRequest
        {
            CompanyId = CompanyOne,
            AdvanceFolio = "ANT-198-01",
            AssignmentOrderId = 50,
            AssignmentOrderFolio = "OA-50",
            OperatorEmployeeId = 710,
            OperatorName = "Operador Anticipo 198",
            UnitEconomicNumber = "TR-198",
            RouteName = "MTY-LAREDO",
            RequestDateUtc = nowUtc,
            TotalRequestedAmount = 3500m,
            TotalAuthorizedAmount = 3200m,
            TotalDisbursedAmount = 3200m,
            Status = "DISPERSADO",
            CreatedBy = "despacho"
        });
        await ctx.SaveChangesAsync();

        var cxpSvc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());
        var cxpRes = await cxpSvc.QueryCxpPaymentApplicationsReportLegacyAsync(CompanyOne, bankLayoutOrVoucherId: 99, beneficiaryId: 610);
        cxpRes.IsSuccess.Should().BeTrue();
        cxpRes.Value!.RowCount.Should().Be(1);
        cxpRes.Value.TotalAppliedAmountMxn.Should().Be(2320m);

        var advSvc = new TripAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);
        var missingDates = await advSvc.QueryTripAdvancesReportLegacyAsync(CompanyOne, null, null);
        missingDates.IsSuccess.Should().BeFalse();
        missingDates.Error.Should().Be("Debes Ingresar la Fecha Inicio y Fecha Fin.");

        var advRes = await advSvc.QueryTripAdvancesReportLegacyAsync(CompanyOne, nowUtc.AddDays(-1), nowUtc.AddDays(1), operatorName: "Anticipo 198");
        advRes.IsSuccess.Should().BeTrue();
        advRes.Value!.RowCount.Should().Be(1);
        advRes.Value.TotalRequestedAmount.Should().Be(3500m);
    }
}
