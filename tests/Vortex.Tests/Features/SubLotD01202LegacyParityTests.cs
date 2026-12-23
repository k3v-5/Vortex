using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01202LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01202_{Guid.NewGuid():N}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    [Fact]
    public async Task L1094_LogisticsBillingBalancesReport_ShouldFilterBySaldoModeAndAggregate()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.LogisticsAgingBalanceItems.AddRange(
            new LogisticsAgingBalanceItem
            {
                CompanyId = CompanyOne,
                ClientId = 202,
                ClientName = "Logistica Sur SA",
                InvoiceId = 5001,
                InvoiceFolio = "LOG-5001",
                FiscalUuid = "UUID-LOG-5001",
                InvoiceDateUtc = nowUtc,
                DueDateUtc = nowUtc.AddDays(15),
                TotalAmountMxn = 6000m,
                CurrentBalanceMxn = 2500m,
                DaysOverdue = 10,
                AgingBucket = "1_A_15"
            },
            new LogisticsAgingBalanceItem
            {
                CompanyId = CompanyOne,
                ClientId = 203,
                ClientName = "Logistica Pagada",
                InvoiceId = 5002,
                InvoiceFolio = "LOG-5002",
                FiscalUuid = "UUID-LOG-5002",
                InvoiceDateUtc = nowUtc,
                DueDateUtc = nowUtc.AddDays(15),
                TotalAmountMxn = 3000m,
                CurrentBalanceMxn = 0m,
                DaysOverdue = 0,
                AgingBucket = "CORRIENTE"
            });
        await ctx.SaveChangesAsync();

        var svc = CreateTreasuryService(ctx);
        var res = await svc.QueryLogisticsBillingBalancesReportLegacyAsync(CompanyOne, balanceFilterMode: 1, alias: "Sur");
        res.IsSuccess.Should().BeTrue();
        res.Value!.RowCount.Should().Be(1);
        res.Value.TotalBilledMxn.Should().Be(6000m);
        res.Value.TotalPaidMxn.Should().Be(3500m);
        res.Value.TotalOutstandingMxn.Should().Be(2500m);
    }

    [Fact]
    public async Task L1095_To_L1097_MasterInvoicesReport_ShouldQueryUpdateAdditionalDataAndRespectPeriodCancel()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var openDoc = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "MS",
            Folio = "901",
            TipoComprobante = "I",
            RfcReceptor = "MAS901",
            RazonSocialReceptor = "Cliente Master Abierto",
            Moneda = "MXN",
            TipoCambio = 1.0m,
            Subtotal = 8000m,
            ImpuestosTrasladados = 1280m,
            ImpuestosRetenidos = 320m,
            Total = 8960m,
            EstadoTimbrado = "TimbradoSAT",
            UuidSat = "UUID-MAS-901",
            FechaEmision = nowUtc
        };
        var closedDoc = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "MS",
            Folio = "902",
            TipoComprobante = "I",
            RfcReceptor = "MAS902",
            RazonSocialReceptor = "Cliente Master Cerrado",
            Moneda = "USD",
            TipoCambio = 20m,
            Subtotal = 1000m,
            Total = 1000m,
            EstadoTimbrado = "TimbradoSAT",
            FechaEmision = nowUtc.AddMonths(-2)
        };
        ctx.CfdiBillingDocuments.AddRange(openDoc, closedDoc);
        ctx.GeneralLedgerPeriods.Add(new GeneralLedgerPeriod
        {
            CompanyId = CompanyOne,
            FiscalYear = closedDoc.FechaEmision.Year,
            FiscalMonth = closedDoc.FechaEmision.Month,
            Status = GeneralLedgerPeriodStatus.Closed
        });
        await ctx.SaveChangesAsync();

        var svc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance);

        var updRes = await svc.UpdateMasterInvoiceAdditionalDataLegacyAsync(
            new UpdateMasterInvoiceAdditionalDataLegacyRequest(CompanyOne, new List<long> { openDoc.Id }, "REQ-202", "PO-881", "CONF-10", "facturista"));
        updRes.IsSuccess.Should().BeTrue();

        var qryRes = await svc.QueryMasterInvoicesReportLegacyAsync(CompanyOne, additionalRefFilter: "PO-881", statusMode: 1);
        qryRes.IsSuccess.Should().BeTrue();
        qryRes.Value!.RowCount.Should().Be(1);
        qryRes.Value.TotalAmountMxn.Should().Be(8960m);

        var failCancel = await svc.CancelMasterInvoicePolicyLegacyAsync(CompanyOne, closedDoc.Id, "contador");
        failCancel.IsSuccess.Should().BeFalse();
        failCancel.ErrorCode.Should().Be("PERIOD_CLOSED");

        var okCancel = await svc.CancelMasterInvoicePolicyLegacyAsync(CompanyOne, openDoc.Id, "contador");
        okCancel.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L1098_And_L1099_CxpInvoicesReport_ShouldValidateDecisionScheduleContraReceiptAndComments()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var inv = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 410,
            VendorRfc = "VND4100101AA1",
            VendorName = "Proveedor Diesel CXP 202",
            InvoiceSeries = "CP",
            InvoiceFolio = "410",
            UuidFiscal = "UUID-CXP-410",
            IssueDate = nowUtc,
            DueDate = nowUtc.AddDays(30),
            ReceptionDate = nowUtc,
            Currency = "MXN",
            Subtotal = 4000m,
            TaxIva = 640m,
            TaxRetIva = 160m,
            TotalAmount = 4480m,
            CurrentBalance = 4480m,
            PaidAmount = 0m,
            Status = "REGISTERED",
            CreatedBy = "cxp"
        };
        ctx.VendorPayableInvoices.Add(inv);
        await ctx.SaveChangesAsync();

        var svc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());

        var qRes = await svc.QueryCxpInvoicesReportLegacyAsync(CompanyOne, vendorName: "Diesel CXP");
        qRes.IsSuccess.Should().BeTrue();
        qRes.Value!.RowCount.Should().Be(1);
        qRes.Value.TotalCurrentBalanceMxn.Should().Be(4480m);

        var missingDateApprove = await svc.DecideVendorSubmittedCxpInvoiceLegacyAsync(
            new DecideVendorSubmittedCxpInvoiceLegacyRequest(CompanyOne, inv.Id, IsApproved: true, TentativePaymentDateUtc: null));
        missingDateApprove.IsSuccess.Should().BeFalse();
        missingDateApprove.ErrorCode.Should().Be("TENTATIVE_DATE_REQUIRED");

        var okApprove = await svc.DecideVendorSubmittedCxpInvoiceLegacyAsync(
            new DecideVendorSubmittedCxpInvoiceLegacyRequest(CompanyOne, inv.Id, IsApproved: true, TentativePaymentDateUtc: nowUtc.AddDays(10), Comment: "Aprobado CXP", PerformedBy: "tesoreria"));
        okApprove.IsSuccess.Should().BeTrue();
        okApprove.Value!.Status.Should().Be("APPROVED");

        var overPay = await svc.ScheduleCxpInvoicePaymentLegacyAsync(
            new ScheduleCxpPaymentWithAdvanceLegacyRequest(CompanyOne, inv.Id, 5000m));
        overPay.IsSuccess.Should().BeFalse();
        overPay.ErrorCode.Should().Be("EXCEEDS_BALANCE");

        var okPay = await svc.ScheduleCxpInvoicePaymentLegacyAsync(
            new ScheduleCxpPaymentWithAdvanceLegacyRequest(CompanyOne, inv.Id, 2000m, AdvanceDepositId: 12, PaymentReference: "ANT-12", PerformedBy: "tesoreria"));
        okPay.IsSuccess.Should().BeTrue();
        okPay.Value!.CurrentBalance.Should().Be(2480m);
        okPay.Value.Status.Should().Be("PARTIALLY_PAID");

        var crRes = await svc.GenerateCxpBatchContraReceiptLegacyAsync(
            new GenerateCxpContraReceiptLegacyRequest(CompanyOne, new List<int> { inv.Id }, "tesoreria"));
        crRes.IsSuccess.Should().BeTrue();
        crRes.Value!.IncludedInvoicesCount.Should().Be(1);

        var cmtAdd = await svc.AddCxpInvoiceCommentLegacyAsync(
            new AddCxpInvoiceCommentLegacyRequest(CompanyOne, inv.Id, "Revisado por CXP", "auditor"));
        cmtAdd.IsSuccess.Should().BeTrue();
        cmtAdd.Value!.Comments.Should().ContainSingle(c => c.Contains("Revisado por CXP"));
    }
}
