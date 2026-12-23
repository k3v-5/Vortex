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

public class SubLotD01201LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01201_{Guid.NewGuid():N}")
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
    public async Task L1088_CanceledInvoicesReport_ShouldBlockCancelWhenPaymentsExistAndRefreshStatus()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var invWithPay = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "CAN-201",
            CustomerId = 10,
            CustomerName = "Cliente Con Abono",
            CustomerRfc = "CCA010101AA1",
            Subtotal = 1000m,
            VatAmount = 160m,
            TotalAmount = 1160m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-CAN-201",
            CreatedAtUtc = nowUtc
        };
        var invFree = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "CAN-202",
            CustomerId = 11,
            CustomerName = "Cliente Cancelable",
            CustomerRfc = "CCL010101AA1",
            Subtotal = 2000m,
            VatAmount = 320m,
            TotalAmount = 2320m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-CAN-202",
            CreatedAtUtc = nowUtc
        };
        ctx.FreightInvoices.AddRange(invWithPay, invFree);
        await ctx.SaveChangesAsync();

        var appRec = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            Folio = "PAG-201",
            DepositoId = 1,
            BeneficiarioId = 10,
            ClienteNombre = "Cliente Con Abono",
            FechaAplicacion = nowUtc,
            MontoTotalAplicado = 500m,
            Estatus = "Aplicado"
        };
        appRec.Partidas.Add(new CustomerPaymentApplicationItemRecord
        {
            FacturaId = invWithPay.Id,
            SerieDR = "F",
            FolioDR = "CAN-201",
            ImpPagado = 500m,
            ImpSaldoAnt = 1160m,
            ImpSaldoInsoluto = 660m
        });
        ctx.CustomerPaymentApplicationRecords.Add(appRec);
        await ctx.SaveChangesAsync();

        var svc = new FreightBillingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<FreightBillingService>.Instance);

        var blockedCancel = await svc.SendInvoiceCancellationWithPaymentGuardLegacyAsync(
            new SendInvoiceCancellationLegacyRequest(CompanyOne, invWithPay.Id, "02", "cxc"));
        blockedCancel.IsSuccess.Should().BeFalse();
        blockedCancel.ErrorCode.Should().Be("HAS_PAYMENTS");

        var okCancel = await svc.SendInvoiceCancellationWithPaymentGuardLegacyAsync(
            new SendInvoiceCancellationLegacyRequest(CompanyOne, invFree.Id, "02", "cxc"));
        okCancel.IsSuccess.Should().BeTrue();
        okCancel.Value!.ResultingStatus.Should().Be("Cancelled");

        var report = await svc.QueryCanceledInvoicesReportLegacyAsync(CompanyOne, folio: "CAN-202");
        report.IsSuccess.Should().BeTrue();
        report.Value!.RowCount.Should().Be(1);
        report.Value.TotalCancelledAmount.Should().Be(2320m);

        var refresh = await svc.RefreshCanceledInvoiceSatStatusLegacyAsync(
            new RefreshCanceledInvoiceSatStatusLegacyRequest(CompanyOne, invFree.Id, "EN_PROCESO", "cxc"));
        refresh.IsSuccess.Should().BeTrue();
        refresh.Value!.ResultingStatus.Should().Be("CancellationRequested");
    }

    [Fact]
    public async Task L1089_BillingOperationsReport_ShouldEnforceRevisionDateBeforeBatchContraReceipt()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var inv = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "OP-201",
            CustomerId = 55,
            CustomerName = "Cliente Revision",
            CustomerRfc = "CRE010101AA1",
            Subtotal = 3000m,
            VatAmount = 480m,
            TotalAmount = 3480m,
            Status = FreightInvoiceStatus.Stamped,
            CreatedAtUtc = nowUtc
        };
        ctx.FreightInvoices.Add(inv);
        await ctx.SaveChangesAsync();

        var svc = new FreightBillingService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<FreightBillingService>.Instance);

        var missingRev = await svc.GenerateBatchContraReceiptFromBillingReportLegacyAsync(
            new GenerateBatchContraReceiptFromBillingLegacyRequest(CompanyOne, 55, "Cliente Revision", new List<int> { inv.Id }, RequireRevisionDate: true));
        missingRev.IsSuccess.Should().BeFalse();
        missingRev.ErrorCode.Should().Be("MISSING_REVISION_DATE");

        var setRev = await svc.UpdateBillingInvoiceControlMetadataLegacyAsync(
            new UpdateBillingInvoiceControlMetadataLegacyRequest(CompanyOne, new List<int> { inv.Id }, "SET_REVISION_DATE", nowUtc, null, "facturista"));
        setRev.IsSuccess.Should().BeTrue();

        var setRef = await svc.UpdateBillingInvoiceControlMetadataLegacyAsync(
            new UpdateBillingInvoiceControlMetadataLegacyRequest(CompanyOne, new List<int> { inv.Id }, "SET_REFERENCE_CODE", null, "REF-WAL-201", "facturista"));
        setRef.IsSuccess.Should().BeTrue();

        var listRes = await svc.QueryBillingOperationsReportLegacyAsync(CompanyOne, customerId: 55, hasRevisionDate: true);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value!.WithRevisionDateCount.Should().Be(1);
        listRes.Value.Items[0].ReferenceCode.Should().Be("REF-WAL-201");

        var batchCr = await svc.GenerateBatchContraReceiptFromBillingReportLegacyAsync(
            new GenerateBatchContraReceiptFromBillingLegacyRequest(CompanyOne, 55, "Cliente Revision", new List<int> { inv.Id }, RequireRevisionDate: true, "facturista"));
        batchCr.IsSuccess.Should().BeTrue();
        batchCr.Value!.ContraReceiptId.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task L1090_AssetsBillingReport_ShouldRespectClosedPeriodOnRecoverAndSumCurrencies()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var docOpen = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "ACT",
            Folio = "201",
            TipoComprobante = "I",
            RfcReceptor = "REC201",
            RazonSocialReceptor = "Comprador Activo Open",
            Moneda = "MXN",
            TipoCambio = 1.0m,
            Subtotal = 10000m,
            Total = 11600m,
            EstadoTimbrado = "Cancelado",
            FechaEmision = nowUtc
        };
        var docClosed = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "ACT",
            Folio = "202",
            TipoComprobante = "I",
            RfcReceptor = "REC202",
            RazonSocialReceptor = "Comprador Periodo Cerrado",
            Moneda = "USD",
            TipoCambio = 20.0m,
            Subtotal = 500m,
            Total = 580m,
            EstadoTimbrado = "Cancelado",
            FechaEmision = nowUtc.AddMonths(-2)
        };
        ctx.CfdiBillingDocuments.AddRange(docOpen, docClosed);
        ctx.GeneralLedgerPeriods.Add(new GeneralLedgerPeriod
        {
            CompanyId = CompanyOne,
            FiscalYear = docClosed.FechaEmision.Year,
            FiscalMonth = docClosed.FechaEmision.Month,
            Status = GeneralLedgerPeriodStatus.Closed
        });
        await ctx.SaveChangesAsync();

        var svc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance);

        var qRes = await svc.QueryAssetsBillingReportLegacyAsync(CompanyOne, serie: "ACT");
        qRes.IsSuccess.Should().BeTrue();
        qRes.Value!.TotalAmountMxn.Should().Be(11600m);
        qRes.Value.TotalAmountUsd.Should().Be(580m);

        var closedRec = await svc.RecoverCanceledAssetCfdiPolicyLegacyAsync(CompanyOne, docClosed.Id, "contador");
        closedRec.IsSuccess.Should().BeFalse();
        closedRec.ErrorCode.Should().Be("PERIOD_CLOSED_OR_INVALID");

        var openRec = await svc.RecoverCanceledAssetCfdiPolicyLegacyAsync(CompanyOne, docOpen.Id, "contador");
        openRec.IsSuccess.Should().BeTrue();
        openRec.Value!.Status.Should().Be("TimbradoSAT");
    }

    [Fact]
    public async Task L1091_To_L1093_BillingBalancesSeriesAndPaymentsBreakdown_ShouldFilterAndAggregate()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var invPartial = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "SA",
            Folio = "1001",
            CustomerId = 80,
            CustomerName = "Cliente Saldo SA",
            CustomerRfc = "CSS010101AA1",
            Currency = "MXN",
            Subtotal = 4000m,
            VatAmount = 640m,
            RetentionVatAmount = 160m,
            TotalAmount = 4480m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-SA-1001",
            CreatedAtUtc = nowUtc
        };
        var invPaid = new FreightInvoice
        {
            CompanyId = CompanyOne,
            Serie = "SB",
            Folio = "1002",
            CustomerId = 81,
            CustomerName = "Cliente Liquidado SB",
            CustomerRfc = "CLS010101AA1",
            Currency = "MXN",
            Subtotal = 1000m,
            VatAmount = 160m,
            RetentionVatAmount = 40m,
            TotalAmount = 1120m,
            Status = FreightInvoiceStatus.Stamped,
            FiscalUuid = "UUID-SB-1002",
            CreatedAtUtc = nowUtc
        };
        ctx.FreightInvoices.AddRange(invPartial, invPaid);
        await ctx.SaveChangesAsync();

        var app1 = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            Folio = "AB-101",
            BeneficiarioId = 80,
            ClienteNombre = "Cliente Saldo SA",
            FechaAplicacion = nowUtc.AddDays(-2),
            MontoTotalAplicado = 2000m,
            Estatus = "Aplicado"
        };
        app1.Partidas.Add(new CustomerPaymentApplicationItemRecord
        {
            FacturaId = invPartial.Id,
            SerieDR = "SA",
            FolioDR = "1001",
            NumParcialidad = 1,
            ImpSaldoAnt = 4480m,
            ImpPagado = 2000m,
            ImpSaldoInsoluto = 2480m
        });
        var app2 = new CustomerPaymentApplicationRecord
        {
            CompanyId = CompanyOne,
            Folio = "AB-102",
            BeneficiarioId = 81,
            ClienteNombre = "Cliente Liquidado SB",
            FechaAplicacion = nowUtc.AddDays(-1),
            MontoTotalAplicado = 1120m,
            Estatus = "Aplicado"
        };
        app2.Partidas.Add(new CustomerPaymentApplicationItemRecord
        {
            FacturaId = invPaid.Id,
            SerieDR = "SB",
            FolioDR = "1002",
            NumParcialidad = 1,
            ImpSaldoAnt = 1120m,
            ImpPagado = 1120m,
            ImpSaldoInsoluto = 0m
        });
        ctx.CustomerPaymentApplicationRecords.AddRange(app1, app2);
        await ctx.SaveChangesAsync();

        var svc = CreateTreasuryService(ctx);

        var seriesRes = await svc.GetBillingSeriesOptionsLegacyAsync(CompanyOne);
        seriesRes.IsSuccess.Should().BeTrue();
        seriesRes.Value!.Should().Contain(new[] { "SA", "SB" });

        var openRes = await svc.QueryBillingBalancesReportLegacyAsync(
            CompanyOne,
            balanceFilterMode: 1,
            serie: "SA",
            paymentStartDateUtc: nowUtc.AddDays(-5),
            paymentEndDateUtc: nowUtc);
        openRes.IsSuccess.Should().BeTrue();
        openRes.Value!.RowCount.Should().Be(1);
        openRes.Value.TotalPaidAmount.Should().Be(2000m);
        openRes.Value.TotalOutstandingBalance.Should().Be(2480m);
        openRes.Value.Items[0].PaymentApplications.Should().ContainSingle(p => p.PaymentFolio == "AB-101");
    }
}
