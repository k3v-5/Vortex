using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01141WorkshopAndBillingTollTests
{
    private static (VortexDbContext db, WorkshopService workshopService, InvoiceService invoiceService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01141WkspToll_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var workshopService = new WorkshopService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(),
            Mock.Of<IValidator<UpdateWorkshopStandardTaskRequest>>());

        var invoiceService = new InvoiceService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IPacTimbradoService>());

        return (db, workshopService, invoiceService);
    }

    [Fact]
    public async Task L728_PositionalChecklist_ShouldRenderCoordinatesSanitizeHtmlAndCloseDraft()
    {
        var (db, workshopService, _) = CreateHarness();

        var elementsJson = """
            [
              {"id":"s1","type":"section","text":"Sección Motor","x":20,"y":30,"width":320},
              {"id":"t1","type":"checkbox-text","text":"Nivel Aceite","x":20,"y":80,"width":400},
              {"id":"r1","type":"radio-group-horizontal","text":"Estado","x":20,"y":130,"width":450,"options":[{"text":"Bueno","selected":false},{"text":"Malo","selected":false}]}
            ]
            """;

        var tpl = await workshopService.SaveDynamicChecklistTemplateAsync(
            new SaveDynamicChecklistTemplateLegacyRequest(0, 1, "Checklist Posicional", "Inspección L728", elementsJson, "designer"));
        tpl.IsSuccess.Should().BeTrue();

        await workshopService.SaveChecklistDraftProgressAsync(
            new SaveChecklistDraftProgressLegacyRequest(1, tpl.Value.Id, "[{\"elementId\":\"t1\",\"checked\":true}]", "tecnico"));

        var form = await workshopService.GetPositionalChecklistFormAsync(1, tpl.Value.Id);
        form.IsSuccess.Should().BeTrue();
        form.Value.ElementsCount.Should().Be(3);
        form.Value.Elements[1].X.Should().Be(20);
        form.Value.Elements[1].Y.Should().Be(80);
        form.Value.DraftFormDataJson.Should().Contain("t1");

        var answersJson = """
            [
              {"elementId":"s1"},
              {"elementId":"t1","checked":true,"textValue":"OK <script>alert(9)</script>"},
              {"elementId":"r1","selectedOptions":[{"text":"Bueno","selected":true}]}
            ]
            """;

        var completed = await workshopService.GeneratePositionalChecklistHtmlAsync(
            new CompletePositionalChecklistLegacyRequest(1, tpl.Value.Id, "Checklist Completo TR-728", answersJson, "inspector"));
        completed.IsSuccess.Should().BeTrue();
        completed.Value.RenderedHtml.Should().Contain("left: 20px; top: 80px; width: 400px;");
        completed.Value.RenderedHtml.Should().Contain("☑️");
        completed.Value.RenderedHtml.Should().Contain("&lt;script&gt;alert(9)&lt;/script&gt;");
        completed.Value.RenderedHtml.Should().NotContain("<script>");

        var progress = await db.DynamicChecklistProgressRecords.FirstAsync(p => p.ChecklistTemplateId == tpl.Value.Id);
        progress.Status.Should().Be("COMPLETADO");
    }

    [Fact]
    public async Task L733_MonthlyTollPayableReconciliation_ShouldDetectDiscrepanciesAndAuthorize()
    {
        var (db, _, invoiceService) = CreateHarness();
        var start = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 11, 30, 23, 59, 59, DateTimeKind.Utc);

        db.IaveTagTransactions.AddRange(
            new IaveTagTransaction
            {
                CompanyId = 1,
                TagNumber = "IAVE-1001",
                VehicleUnitNumber = "TR-100",
                TollBoothName = "Caseta Tepotzotlán",
                CrossingDateTimeUtc = start.AddDays(2),
                DebitedAmount = 450m,
                CreatedBy = "seed"
            },
            new IaveTagTransaction
            {
                CompanyId = 1,
                TagNumber = "IAVE-1002",
                VehicleUnitNumber = "TR-101",
                TollBoothName = "Caseta Querétaro",
                CrossingDateTimeUtc = start.AddDays(5),
                DebitedAmount = 550m,
                CreatedBy = "seed"
            });

        var exactInvoice = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 300,
            VendorLegalName = "CAPUFE TELEPEAJE",
            Series = "PJ",
            Folio = "1001",
            Uuid = "UUID-TOLL-1000",
            IssueDateUtc = start.AddDays(10),
            DueDateUtc = end,
            TotalAmount = 1000m,
            CurrentBalance = 1000m,
            Status = "RECIBIDA",
            CreatedBy = "seed"
        };
        var diffInvoice = new VendorInvoice
        {
            CompanyId = 1,
            VendorId = 300,
            VendorLegalName = "PASE TELEPEAJE",
            Series = "PJ",
            Folio = "1002",
            Uuid = "UUID-TOLL-1250",
            IssueDateUtc = start.AddDays(10),
            DueDateUtc = end,
            TotalAmount = 1250m,
            CurrentBalance = 1250m,
            Status = "RECIBIDA",
            CreatedBy = "seed"
        };
        db.VendorInvoices.AddRange(exactInvoice, diffInvoice);
        await db.SaveChangesAsync();

        var exactRecon = await invoiceService.CreateOrRecalculateMonthlyTollPayableReconciliationAsync(
            new CreateOrRecalculateMonthlyTollPayableReconciliationRequest(
                1, "IAVE", exactInvoice.Id, exactInvoice.Uuid, start, end, "Cierre exacto", "cxp_user"));
        exactRecon.IsSuccess.Should().BeTrue();
        exactRecon.Value.TotalCrossingsCount.Should().Be(2);
        exactRecon.Value.CalculatedTollAmount.Should().Be(1000m);
        exactRecon.Value.AmountDiscrepancy.Should().Be(0m);
        exactRecon.Value.ReconciliationStatus.Should().Be("CONCILIADO");

        var diffRecon = await invoiceService.CreateOrRecalculateMonthlyTollPayableReconciliationAsync(
            new CreateOrRecalculateMonthlyTollPayableReconciliationRequest(
                1, "PASE", diffInvoice.Id, diffInvoice.Uuid, start, end, "Cruce extra sin tag", "cxp_user"));
        diffRecon.IsSuccess.Should().BeTrue();
        diffRecon.Value.AmountDiscrepancy.Should().Be(250m);
        diffRecon.Value.ReconciliationStatus.Should().Be("DIFERENCIA");

        var authorized = await invoiceService.AuthorizeMonthlyTollPayableDiscrepancyAsync(
            new AuthorizeMonthlyTollPayableDiscrepancyRequest(1, diffRecon.Value.Id, "Aprobado por gerencia", "gerente_cxp"));
        authorized.IsSuccess.Should().BeTrue();
        authorized.Value.ReconciliationStatus.Should().Be("AUTORIZADO");

        var list = await invoiceService.BrowseMonthlyTollPayableReconciliationsAsync(
            new MonthlyTollPayableReconciliationFilterLegacyRequest(1, TagProvider: "PASE", ReconciliationStatus: "AUTORIZADO"));
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().ContainSingle(x => x.Id == diffRecon.Value.Id);
    }
}
