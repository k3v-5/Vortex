using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01139WorkshopNom068AndChecklistsTests
{
    private static (VortexDbContext db, WorkshopService workshopService) CreateHarness()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SubLotD01139Workshop_{Guid.NewGuid()}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantCtxMock = new Mock<ITenantContext>();
        tenantCtxMock.Setup(c => c.CurrentCompanyId).Returns(1);
        tenantCtxMock.Setup(c => c.CurrentUser).Returns("test_admin");
        var tenantCtx = tenantCtxMock.Object;

        var service = new WorkshopService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            tenantCtx,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>()
        );

        return (db, service);
    }

    [Fact]
    public async Task TrailerNom068Inspection_ShouldValidateApprovalThresholdsAndDeactivate()
    {
        var (_, workshopService) = CreateHarness();

        // 1. Lights score 85 < 90 -> No aprobado
        var failScore = await workshopService.SaveTrailerNom068CertificateAsync(
            new SaveTrailerNom068InspectionCertificateLegacyRequest(
                0, 1, "REM-5301", "1UYVS2530AM123456", "99AA1A",
                "UVA-NORTE-01", "TEC-778", "HOL-1001",
                85m, 88m, 84m, 85m, null, "Revisar luces gálibo", "inspector"));
        failScore.IsSuccess.Should().BeTrue();
        failScore.Value.IsApproved.Should().BeFalse();

        // 2. Actualizar luces a 95 >= 90 -> Aprobado y vigencia de 6 meses
        var passScore = await workshopService.SaveTrailerNom068CertificateAsync(
            new SaveTrailerNom068InspectionCertificateLegacyRequest(
                failScore.Value.Id, 1, "REM-5301", "1UYVS2530AM123456", "99AA1A",
                "UVA-NORTE-01", "TEC-778", "HOL-1001",
                85m, 88m, 84m, 95m, "/docs/nom068/5301.pdf", "Cumple NOM-068", "inspector"));
        passScore.IsSuccess.Should().BeTrue();
        passScore.Value.IsApproved.Should().BeTrue();
        passScore.Value.IsExpired.Should().BeFalse();

        var approvedList = await workshopService.GetTrailerNom068CertificatesAsync(1, "REM-5301", true);
        approvedList.IsSuccess.Should().BeTrue();
        approvedList.Value.Should().HaveCount(1);

        // 3. Baja lógica
        var deact = await workshopService.DeactivateTrailerNom068CertificateAsync(1, passScore.Value.Id, "admin");
        deact.IsSuccess.Should().BeTrue();
        (await workshopService.GetTrailerNom068CertificatesAsync(1, "REM-5301")).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task DynamicChecklistDesignerAndManager_ShouldValidateJsonEncodeHtmlAndSoftDelete()
    {
        var (_, workshopService) = CreateHarness();

        // 1. Lista vacía de elementos debe rechazarse
        var emptyTpl = await workshopService.SaveDynamicChecklistTemplateAsync(
            new SaveDynamicChecklistTemplateLegacyRequest(0, 1, "Vacío", "Sin elementos", "[]", "admin"));
        emptyTpl.IsSuccess.Should().BeFalse();
        emptyTpl.ErrorCode.Should().Be("EMPTY_CHECKLIST_ELEMENTS");

        // 2. Guardar plantilla válida y luego versionar
        var jsonV1 = "[{\"id\":\"1\",\"type\":\"checkbox\",\"text\":\"Presión llantas\"}]";
        var savedTpl = await workshopService.SaveDynamicChecklistTemplateAsync(
            new SaveDynamicChecklistTemplateLegacyRequest(0, 1, "Inspección Pre-Viaje", "Checklist salida", jsonV1, "admin"));
        savedTpl.IsSuccess.Should().BeTrue();
        savedTpl.Value.VersionNumber.Should().Be(1);

        var updatedTpl = await workshopService.SaveDynamicChecklistTemplateAsync(
            new SaveDynamicChecklistTemplateLegacyRequest(savedTpl.Value.Id, 1, "Inspección Pre-Viaje v2", "Actualizado", jsonV1, "admin"));
        updatedTpl.IsSuccess.Should().BeTrue();
        updatedTpl.Value.VersionNumber.Should().Be(2);

        // 3. Completar checklist con texto HTML peligroso -> debe quedar sanitizado en RenderedHtml
        var completedJson = "[{\"id\":\"1\",\"type\":\"text-only\",\"text\":\"Observación <script>alert(1)</script>\",\"textValue\":\"OK\"}]";
        var comp = await workshopService.SaveDynamicChecklistCompletionAsync(
            new SaveDynamicChecklistCompletionLegacyRequest(0, 1, savedTpl.Value.Id, "Viaje TR-10 <xss>", completedJson, "operador"));
        comp.IsSuccess.Should().BeTrue();
        comp.Value.RenderedHtml.Should().NotContain("<script>");
        comp.Value.RenderedHtml.Should().Contain("&lt;script&gt;");

        var comps = await workshopService.GetDynamicChecklistCompletionsAsync(1, savedTpl.Value.Id);
        comps.IsSuccess.Should().BeTrue();
        comps.Value.Should().HaveCount(1);

        // 4. Baja lógica de completado y plantilla
        (await workshopService.DeleteDynamicChecklistCompletionAsync(new DeleteDynamicChecklistCompletionLegacyRequest(1, comp.Value.Id, "admin"))).IsSuccess.Should().BeTrue();
        (await workshopService.DeleteDynamicChecklistTemplateAsync(new DeleteDynamicChecklistTemplateLegacyRequest(1, savedTpl.Value.Id, "admin"))).IsSuccess.Should().BeTrue();
    }
}
