using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01194LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01194_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1046_CfdiCancellationReset_ShouldResetPendingRequestsAndRestoreDocument()
    {
        await using var ctx = CreateDbContext();
        var doc = new CfdiBillingDocument
        {
            CompanyId = CompanyOne,
            Serie = "F",
            Folio = "1046-1",
            RfcReceptor = "CLI900101AAA",
            RazonSocialReceptor = "Cliente Cancelacion 194",
            Subtotal = 1000m,
            Total = 1160m,
            EstadoTimbrado = "EnCancelacion",
            CreatedBy = "seed"
        };
        ctx.CfdiBillingDocuments.Add(doc);
        await ctx.SaveChangesAsync();

        var req = new CfdiCancellationRequest
        {
            CompanyId = CompanyOne,
            CfdiBillingDocumentId = doc.Id,
            UuidOriginal = "UUID-1046-ABC",
            MotivoCancelacion = "02",
            JustificacionCancelacion = "Error en concepto",
            EstatusCancelacion = "EnProceso",
            SolicitadoPor = "facturacion"
        };
        ctx.CfdiCancellationRequests.Add(req);
        await ctx.SaveChangesAsync();

        var svc = new BillingAndCfdiService(ctx, NullLogger<BillingAndCfdiService>.Instance);

        var candidates = await svc.QueryCfdisInCancellationProcessLegacyAsync(CompanyOne);
        candidates.IsSuccess.Should().BeTrue();
        candidates.Value.Should().ContainSingle(c => c.BillingDocumentId == doc.Id);

        var reset = await svc.ResetCfdiCancellationProcessLegacyAsync(CompanyOne, doc.Id, "admin");
        reset.IsSuccess.Should().BeTrue();
        reset.Value!.ResetRequestsCount.Should().Be(1);
        reset.Value.RestoredBillingStatus.Should().Be("TimbradoSAT");
        reset.Value.Message.Should().Contain($"[{doc.Id}]");

        var secondReset = await svc.ResetCfdiCancellationProcessLegacyAsync(CompanyOne, doc.Id, "admin");
        secondReset.IsSuccess.Should().BeFalse();
        secondReset.ErrorCode.Should().Be("NO_PENDING_CANCELLATION");
    }

    [Fact]
    public async Task L1047_PayableInvoiceCancellation_ShouldRequireDateRejectPaidAndCancelUnpaid()
    {
        await using var ctx = CreateDbContext();
        var unpaid = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 194,
            VendorRfc = "PROV1940101AA",
            VendorName = "Proveedor Cancelable 194",
            InvoiceSeries = "P",
            InvoiceFolio = "1047-A",
            Subtotal = 1000m,
            TotalAmount = 1160m,
            CurrentBalance = 1160m,
            PaidAmount = 0m,
            IssueDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(15),
            ReceptionDate = DateTime.UtcNow,
            CreatedBy = "seed"
        };
        var paid = new VendorPayableInvoice
        {
            CompanyId = CompanyOne,
            BeneficiaryId = 195,
            VendorRfc = "PROV1940102BB",
            VendorName = "Proveedor Pagado 194",
            InvoiceSeries = "P",
            InvoiceFolio = "1047-B",
            Subtotal = 2000m,
            TotalAmount = 2320m,
            CurrentBalance = 0m,
            PaidAmount = 2320m,
            IssueDate = DateTime.UtcNow,
            DueDate = DateTime.UtcNow.AddDays(15),
            ReceptionDate = DateTime.UtcNow,
            CreatedBy = "seed"
        };
        ctx.VendorPayableInvoices.AddRange(unpaid, paid);
        await ctx.SaveChangesAsync();

        var svc = new VendorAccountsPayableMatchingService(ctx, Mock.Of<ITenantPolicyProvider>());

        var report = await svc.QueryPayableInvoicesForCancellationReportLegacyAsync(CompanyOne, invoiceFolio: "1047-");
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalCount.Should().Be(2);

        var missingDate = await svc.CancelPayableInvoiceWithDateLegacyAsync(
            new CancelPayableInvoiceLegacyRequest(CompanyOne, unpaid.Id, null, "qa"));
        missingDate.IsSuccess.Should().BeFalse();
        missingDate.ErrorCode.Should().Be("MISSING_DATE");

        var paidReject = await svc.CancelPayableInvoiceWithDateLegacyAsync(
            new CancelPayableInvoiceLegacyRequest(CompanyOne, paid.Id, DateTime.UtcNow, "qa"));
        paidReject.IsSuccess.Should().BeFalse();
        paidReject.ErrorCode.Should().Be("CANNOT_CANCEL");

        var okCancel = await svc.CancelPayableInvoiceWithDateLegacyAsync(
            new CancelPayableInvoiceLegacyRequest(CompanyOne, unpaid.Id, DateTime.UtcNow, "qa"));
        okCancel.IsSuccess.Should().BeTrue();
        okCancel.Value!.NewStatus.Should().Be("CANCELADA");
    }

    [Fact]
    public async Task L1048_DieselFuelChargesReport_ShouldFilterByLitersTripAndSettlementMode()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.FuelCharges.AddRange(
            new FuelCharge
            {
                CompanyId = CompanyOne,
                Folio = "DSL-194-01",
                UnitId = 10,
                UnitCode = "ECO-194",
                DriverId = 20,
                DriverFullName = "Operador Diesel A",
                TripFolio = "BIT-194-01",
                StationName = "Estacion Norte",
                TicketNumber = "TK-01",
                LitersCharged = 350m,
                UnitPrice = 24.5m,
                TotalAmount = 8575m,
                Status = FuelChargeStatus.DispersadoLiquidacion,
                SettlementFolio = "LIQ-194",
                DispatchedAtUtc = nowUtc
            },
            new FuelCharge
            {
                CompanyId = CompanyOne,
                Folio = "DSL-194-02",
                UnitId = 11,
                UnitCode = "ECO-195",
                DriverId = 21,
                DriverFullName = "Operador Diesel B",
                TripFolio = "BIT-194-02",
                StationName = "Estacion Sur",
                TicketNumber = "TK-02",
                LitersCharged = 90m,
                UnitPrice = 24.5m,
                TotalAmount = 2205m,
                Status = FuelChargeStatus.Pendiente,
                DispatchedAtUtc = nowUtc
            });
        await ctx.SaveChangesAsync();

        var svc = new FuelAndDieselService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<FuelAndDieselService>.Instance);

        var settledOnly = await svc.QueryDieselFuelChargesReportLegacyAsync(CompanyOne, settledMode: 1, minLiters: 200m);
        settledOnly.IsSuccess.Should().BeTrue();
        settledOnly.Value!.TotalCount.Should().Be(1);
        settledOnly.Value.TotalLiters.Should().Be(350m);
        settledOnly.Value.TotalAmount.Should().Be(8575m);
    }

    [Fact]
    public async Task L1049_To_L1051_CartaPorteReports_ShouldReleaseGenerateTrasladoAndConsolidate()
    {
        await using var ctx = CreateDbContext();
        var orderWithoutCp = new AssignmentOrder(CompanyOne, "OA", "ORD-194-FREE", "SENCILLO", "MTY", "SLW");
        var orderLinked = new AssignmentOrder(CompanyOne, "OA", "ORD-194-LNK", "FULL", "GDL", "MEX");
        ctx.AssignmentOrders.AddRange(orderWithoutCp, orderLinked);
        await ctx.SaveChangesAsync();

        var draftCp = new CfdiCartaPorteDocument
        {
            CompanyId = CompanyOne,
            Series = "CPI",
            Folio = "CP-194-DRAFT",
            DocumentType = "Ingreso",
            RelatedTripOrderId = orderLinked.Id,
            TripReferenceFolio = "BIT-194-LNK",
            ClientName = "Cliente CP 194",
            EconomicNumber = "TR-194",
            OperatorName = "Op CP 194",
            SubtotalAmount = 5000m,
            TotalAmount = 5800m,
            StampingStatus = "BORRADOR",
            CreatedBy = "seed"
        };
        var stampedCp = new CfdiCartaPorteDocument
        {
            CompanyId = CompanyOne,
            Series = "CPI",
            Folio = "CP-194-STAMP",
            DocumentType = "Ingreso",
            ClientName = "Cliente CP 194",
            SubtotalAmount = 7000m,
            TotalAmount = 8120m,
            StampingStatus = "TIMBRADA",
            CreatedBy = "seed"
        };
        ctx.CfdiCartaPorteDocuments.AddRange(draftCp, stampedCp);
        await ctx.SaveChangesAsync();

        var svc = new CfdiCartaPorteService(ctx, Mock.Of<ITenantPolicyProvider>());

        // L1049
        var pending = await svc.QueryCancelledPendingCartaPorteLegacyAsync(CompanyOne, clientName: "Cliente CP 194", sortMode: "1");
        pending.IsSuccess.Should().BeTrue();
        pending.Value.Should().ContainSingle(x => x.CartaPorteId == draftCp.Id);

        var stampedErr = await svc.ReleaseCartaPorteFromInvoiceLegacyAsync(CompanyOne, stampedCp.Id, "qa");
        stampedErr.IsSuccess.Should().BeFalse();
        stampedErr.ErrorCode.Should().Be("ALREADY_STAMPED");

        var released = await svc.ReleaseCartaPorteFromInvoiceLegacyAsync(CompanyOne, draftCp.Id, "qa");
        released.IsSuccess.Should().BeTrue();
        released.Value!.NewStatus.Should().Be("LIBERADA");

        // L1050
        var unlinkedOrders = await svc.QueryOrdersWithoutCartaPorteLegacyAsync(CompanyOne, assignmentFolio: "ORD-194-FREE");
        unlinkedOrders.IsSuccess.Should().BeTrue();
        unlinkedOrders.Value.Should().ContainSingle(o => o.AssignmentOrderId == orderWithoutCp.Id);

        var genCp = await svc.GenerateCartaPorteForOrderLegacyAsync(
            new GenerateCartaPorteForOrderLegacyRequest(CompanyOne, orderWithoutCp.Id, false, "Cliente Nuevo", "XAXX010101000", "TR-194", "Op Traslado", "qa"));
        genCp.IsSuccess.Should().BeTrue();
        genCp.Value!.CartaPorteFolio.Should().StartWith("CP-TR-");

        // L1051
        var consolidated = await svc.QueryConsolidatedCartaPorteReportLegacyAsync(CompanyOne, clientName: "Cliente CP 194");
        consolidated.IsSuccess.Should().BeTrue();
        consolidated.Value!.Items.Should().Contain(i => i.CartaPorteId == stampedCp.Id && i.RowColorHex == "#D4EDDA");
    }
}
