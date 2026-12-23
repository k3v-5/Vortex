using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01159PendingVinBillingAndPreInvoicesTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01159_BillPay_{Guid.NewGuid():N}")
            .Options);

    private static InvoiceService CreateInvoiceService(VortexDbContext db) => new(
        db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());

    private static PayrollService CreatePayrollService(VortexDbContext db)
    {
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);
        return new PayrollService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
    }

    [Fact]
    public async Task L837_PendingVinBilling_ShouldMatchVinsRecalculateTariffAndGeneratePreInvoice()
    {
        await using var db = CreateDbContext();
        var svc = CreateInvoiceService(db);

        await svc.UpsertPendingVinBillingItemLegacyAsync(new UpsertPendingVinBillingItemLegacyRequest(
            0, 1, 90, "HONDA DE MEXICO", "NORTE", "HONDA GDL", "BIT-1001", 501, DateTime.UtcNow,
            "EL SALTO", "MONTERREY", "MONTERREY", "REF-1", 8001, "3HGGK5880KM000001", 10000m, "MXN", 750m, "T-GDL-MTY", "CP-1"));
        await svc.UpsertPendingVinBillingItemLegacyAsync(new UpsertPendingVinBillingItemLegacyRequest(
            0, 1, 90, "HONDA DE MEXICO", "NORTE", "HONDA GDL", "BIT-1002", 502, DateTime.UtcNow,
            "EL SALTO", "SALTILLO", "SALTILLO", "REF-2", 8002, "3HGGK5880KM000001", 8000m, "MXN", 690m, "T-GDL-SLW", "CP-2"));

        var match = await svc.MatchUploadedVinsLegacyAsync(new MatchUploadedVinsLegacyRequest(
            1, 90, ["3HGGK5880KM000001", "NOEXISTEVIN999"]));
        match.IsSuccess.Should().BeTrue();
        match.Value!.FoundVinIds.Should().BeEquivalentTo([8001, 8002]);
        match.Value.DuplicateVins.Should().ContainSingle("3HGGK5880KM000001");
        match.Value.NotFoundVins.Should().ContainSingle("NOEXISTEVIN999");

        var recalc = await svc.RecalculatePendingVinTariffsLegacyAsync(
            new RecalculatePendingVinTariffsLegacyRequest(1, [8001], 1.10m, "billing"));
        recalc.IsSuccess.Should().BeTrue();
        recalc.Value.Should().Be(1);

        var pre = await svc.GeneratePreInvoiceFromPendingVinsLegacyAsync(
            new GeneratePreInvoiceFromPendingVinsLegacyRequest(1, 90, [8001, 8002], "billing"));
        pre.IsSuccess.Should().BeTrue();
        pre.Value!.BilledVinCount.Should().Be(2);
        pre.Value.TotalBilledAmount.Should().Be(19000m);

        var pendingAfter = await svc.QueryPendingVinBillingQueueLegacyAsync(1, clienteId: 90, includePreInvoiced: false);
        pendingAfter.Value!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task L838_L839_PendingStampPreInvoices_ShouldComputeNissanFuelTotalAndAttachSupport()
    {
        await using var db = CreateDbContext();
        var svc = CreateInvoiceService(db);

        var nissan = await svc.UpsertPendingStampPreInvoiceLegacyAsync(new UpsertPendingStampPreInvoiceLegacyRequest(
            0, 1, 3, "NISSAN", "NV", "PF-900", "NISSAN MEXICANA", "NME920202AA1",
            "AGUASCALIENTES", "CDMX", "PLANTA AGS", "DIST CDMX", DateTime.UtcNow, 15000m, 1250m, true, false, "NISSAN_V3"));
        nissan.IsSuccess.Should().BeTrue();
        nissan.Value!.TotalAmount.Should().Be(16250m);
        nissan.Value.HasCartaPorteComplement.Should().BeTrue();

        var badExt = await svc.AttachSupportToPendingStampPreInvoiceLegacyAsync(
            new AttachSupportToPendingStampPreInvoiceLegacyRequest(1, nissan.Value.Id, "soporte", "exe", "billing"));
        badExt.IsSuccess.Should().BeFalse();

        var okSupport = await svc.AttachSupportToPendingStampPreInvoiceLegacyAsync(
            new AttachSupportToPendingStampPreInvoiceLegacyRequest(1, nissan.Value.Id, "soporte_nissan", "xlsx", "billing"));
        okSupport.IsSuccess.Should().BeTrue();
        okSupport.Value!.Status.Should().Be("SOPORTE_CARGADO");
        okSupport.Value.SupportDocumentFolio.Should().Be("soporte_nissan (xlsx)");
    }

    [Fact]
    public async Task L840_SettlementCfdiReport_ShouldStampReadDocsAndCancelWithUuidValidation()
    {
        await using var db = CreateDbContext();
        var svc = CreatePayrollService(db);

        var item = await svc.UpsertSettlementCfdiReportItemLegacyAsync(new UpsertSettlementCfdiReportItemLegacyRequest(
            0, 1, "FIN-501", "FN", "2026-48", "EMP-44", "CARLOS RUIZ", "RUIC850101AA1", 10, "BBVA-77", 25000m, 3500m, "PAC-FINKOK"));
        item.IsSuccess.Should().BeTrue();
        item.Value!.NetSettlementAmount.Should().Be(21500m);

        var cancelBeforeStamp = await svc.CancelSettlementCfdiLegacyAsync(
            new CancelSettlementCfdiLegacyRequest(1, [item.Value.Id], "03", "payroll"));
        cancelBeforeStamp.IsSuccess.Should().BeFalse();

        var stamped = await svc.StampSettlementCfdiLegacyAsync(
            new StampSettlementCfdiLegacyRequest(1, [item.Value.Id], "PAC-FINKOK", "payroll"));
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value.Should().Be(1);

        var docs = await svc.GetSettlementCfdiDocumentPacketLegacyAsync(1, item.Value.Id);
        docs.IsSuccess.Should().BeTrue();
        docs.Value!.HasPdf.Should().BeTrue();
        docs.Value.HasXml.Should().BeTrue();

        var cancelled = await svc.CancelSettlementCfdiLegacyAsync(
            new CancelSettlementCfdiLegacyRequest(1, [item.Value.Id], "03", "payroll"));
        cancelled.IsSuccess.Should().BeTrue();

        var errRecord = await svc.RecordSettlementStampErrorLegacyAsync(
            new RecordSettlementStampErrorLegacyRequest(1, item.Value.Id, "SAT 305: Certificado fuera de vigencia", "payroll"));
        errRecord.IsSuccess.Should().BeTrue();
        errRecord.Value!.StampStatus.Should().Be("ERROR");
    }
}
