using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01137BillingTollCfdiTests
{
    private static (VortexDbContext db, BillingAndCfdiService billingService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01137BillToll_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);

        var billingService = new BillingAndCfdiService(
            db,
            NullLogger<BillingAndCfdiService>.Instance,
            Mock.Of<ITenantPolicyProvider>()
        );

        return (db, billingService);
    }

    [Fact]
    public async Task TollConcessionCfdiReconciliation_ShouldLinkQueryAndDelete()
    {
        var (_, billingService) = CreateHarness();

        // 1. Vincular gasto con CFDI
        var linkReq = new LinkTollCfdiExpenseLegacyRequest(
            CompanyId: 1,
            TripLogId: 801,
            TollExpenseId: 10,
            CfdiInvoiceId: 200,
            FiscalUuid: "UUID-CFDI-CASETA-001",
            Series: "CAS",
            Folio: "9001",
            ConcessionaireRfc: "CAP650101XYZ",
            ExpenseAmount: 500.00m,
            CfdiAmount: 500.00m,
            User: "admin");

        var linkRes = await billingService.LinkTollCfdiExpenseAsync(linkReq);
        linkRes.IsSuccess.Should().BeTrue();
        linkRes.Value.VarianceAmount.Should().Be(0m);
        linkRes.Value.TolerancePercentage.Should().Be(0m);
        linkRes.Value.ReconciliationStatus.Should().Be("VINCULADO");

        // 2. Consultar conciliaciones por viaje y UUID
        var listRes = await billingService.GetTollConcessionCfdiReconciliationsAsync(1, 801, "CASETA-001");
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].ConcessionaireRfc.Should().Be("CAP650101XYZ");

        // 3. Eliminar relación para todo el viaje
        var delReq = new DeleteTollCfdiRelationLegacyRequest(
            Id: linkRes.Value.Id,
            CompanyId: 1,
            DeleteAllForTrip: true,
            User: "admin");

        var delRes = await billingService.DeleteTollCfdiRelationAsync(delReq);
        delRes.IsSuccess.Should().BeTrue();

        // 4. Verificar que no aparece como activa
        var afterDel = await billingService.GetTollConcessionCfdiReconciliationsAsync(1, 801);
        afterDel.IsSuccess.Should().BeTrue();
        afterDel.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task TollCfdiAuthorization_ShouldAuthorizeBatchAndStampRecords()
    {
        var (_, billingService) = CreateHarness();

        // 1. Vincular dos gastos de caseta
        var r1 = await billingService.LinkTollCfdiExpenseAsync(new LinkTollCfdiExpenseLegacyRequest(
            1, 802, 11, 201, "UUID-AUTH-01", "CAS", "9011", "CAP650101XYZ", 300m, 300m, "admin"));
        var r2 = await billingService.LinkTollCfdiExpenseAsync(new LinkTollCfdiExpenseLegacyRequest(
            1, 802, 12, 202, "UUID-AUTH-02", "CAS", "9012", "CAP650101XYZ", 450m, 450m, "admin"));

        r1.IsSuccess.Should().BeTrue();
        r2.IsSuccess.Should().BeTrue();

        // 2. Autorizar por lote
        var batchReq = new AuthorizeTollCfdiReconciliationBatchLegacyRequest(
            CompanyId: 1,
            ReconciliationIds: new List<int> { r1.Value.Id, r2.Value.Id },
            AuthorizeAction: 1, // 1 = AUTORIZADO
            User: "auditor_fiscal");

        var batchRes = await billingService.AuthorizeTollCfdiReconciliationBatchAsync(batchReq);
        batchRes.IsSuccess.Should().BeTrue();
        batchRes.Value.Should().Be(2);

        // 3. Consultar autorizaciones generadas
        var auths = await billingService.GetTollCfdiAuthorizationsAsync(1, "802");
        auths.IsSuccess.Should().BeTrue();
        auths.Value.Should().HaveCount(2);
        auths.Value.Should().OnlyContain(x => x.AuthorizationStatus == "AUTORIZADO" && x.AuthorizedBy == "auditor_fiscal");
    }

    [Fact]
    public async Task TollConcessionCfdiComplement_ShouldUploadAndValidateEvidence()
    {
        var (_, billingService) = CreateHarness();

        // 1. Subir evidencia solo con PDF -> PENDIENTE_DOC
        var compReqPdfOnly = new UploadTollCfdiEvidenceLegacyRequest(
            CompanyId: 1,
            ReconciliationId: 100,
            TripLogFolio: "BIT-805",
            TicketFolio: "TCK-805-01",
            FiscalUuid: "UUID-EXP-805",
            PdfStoragePath: "/evidence/tolls/805_ticket.pdf",
            XmlStoragePath: null,
            User: "capturista");

        var compRes1 = await billingService.UploadTollCfdiEvidenceAsync(compReqPdfOnly);
        compRes1.IsSuccess.Should().BeTrue();
        compRes1.Value.ValidationStatus.Should().Be("PENDIENTE_DOC");
        compRes1.Value.HasPdfAttachment.Should().BeTrue();
        compRes1.Value.HasXmlAttachment.Should().BeFalse();

        // 2. Subir evidencia con ambos PDF y XML -> VALIDADO
        var compReqComplete = new UploadTollCfdiEvidenceLegacyRequest(
            CompanyId: 1,
            ReconciliationId: 101,
            TripLogFolio: "BIT-806",
            TicketFolio: "TCK-806-01",
            FiscalUuid: "UUID-EXP-806",
            PdfStoragePath: "/evidence/tolls/806_ticket.pdf",
            XmlStoragePath: "/evidence/tolls/806_cfdi.xml",
            User: "capturista");

        var compRes2 = await billingService.UploadTollCfdiEvidenceAsync(compReqComplete);
        compRes2.IsSuccess.Should().BeTrue();
        compRes2.Value.ValidationStatus.Should().Be("VALIDADO");
        compRes2.Value.HasPdfAttachment.Should().BeTrue();
        compRes2.Value.HasXmlAttachment.Should().BeTrue();

        // 3. Consultar filtrando por validación
        var listValidated = await billingService.GetTollConcessionCfdiComplementsAsync(1, null, "VALIDADO");
        listValidated.IsSuccess.Should().BeTrue();
        listValidated.Value.Should().HaveCount(1);
        listValidated.Value[0].FiscalUuid.Should().Be("UUID-EXP-806");
    }
}
