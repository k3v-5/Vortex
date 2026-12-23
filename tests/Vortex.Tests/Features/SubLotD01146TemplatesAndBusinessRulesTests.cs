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

public class SubLotD01146TemplatesAndBusinessRulesTests
{
    private static (VortexDbContext Db, CorporateGovernanceService Service) CreateSut(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01146_Gov_{Guid.NewGuid():N}")
            .Options;

        var db = new VortexDbContext(options);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new CorporateGovernanceService(
            db,
            policyMock.Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);

        return (db, service);
    }

    [Fact]
    public async Task L758_CompanyEmailTemplate_ShouldConvertHtmlBreaksAndResolveDynamicKeywords()
    {
        var (db, service) = CreateSut();
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "EMAIL_DYNAMIC_KEYWORDS_FACTURA",
            ParameterValue = "|FOLIO|, |UUID|, |CLIENTE|",
            Category = "EMAIL",
            CreatedBy = "seed"
        });
        await db.SaveChangesAsync();

        var invalid = await service.SaveCompanyEmailTemplateLegacyAsync(
            new SaveCompanyEmailTemplateLegacyRequest(1, null, "FACTURA", "", "Cuerpo", null, "tester"));
        invalid.IsSuccess.Should().BeFalse();
        invalid.Error.Should().Contain("Asunto");

        var saved = await service.SaveCompanyEmailTemplateLegacyAsync(
            new SaveCompanyEmailTemplateLegacyRequest(
                1,
                null,
                "FACTURA",
                "Factura |FOLIO| para |RFC|",
                "Estimado |CLIENTE|,|*HTML|br*|Adjuntamos su CFDI |UUID|.",
                "cxp@vortex.test",
                "tester"));

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.BodyHtml.Should().Be("Estimado |CLIENTE|,<br/>Adjuntamos su CFDI |UUID|.");
        saved.Value.EditorBody.Should().Be("Estimado |CLIENTE|,|*HTML|br*|Adjuntamos su CFDI |UUID|.");
        saved.Value.DynamicKeywords.Should().Contain(new[] { "|CLIENTE|", "|FOLIO|", "|RFC|", "|UUID|" });
        saved.Value.DynamicKeywords.Should().NotContain("|*HTML|br*|");

        var updated = await service.SaveCompanyEmailTemplateLegacyAsync(
            new SaveCompanyEmailTemplateLegacyRequest(
                1,
                saved.Value.Id,
                "FACTURA",
                "Factura Actualizada |FOLIO|",
                "Linea 1|*HTML|br*|Linea 2",
                null,
                "editor"));

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Id.Should().Be(saved.Value.Id);
        updated.Value.BodyHtml.Should().Be("Linea 1<br/>Linea 2");

        var fetched = await service.GetCompanyEmailTemplateByTypeLegacyAsync(1, "FACTURA");
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.Subject.Should().Be("Factura Actualizada |FOLIO|");
    }

    [Fact]
    public async Task L759_ManualBeneficiaryEmailTemplate_ShouldGuardDuplicatesLockKeysOnEditAndSoftDelete()
    {
        var (db, service) = CreateSut();

        var created = await service.SaveManualBeneficiaryEmailTemplateLegacyAsync(
            new SaveManualBeneficiaryEmailTemplateLegacyRequest(
                1,
                null,
                501,
                "Transportes Alfa",
                "CFDI_FACTURA",
                "Envio Manual",
                "Hola|*HTML|br*|Adjunto XML",
                "uno@alfa.test;dos@alfa.test",
                "tester"));

        created.IsSuccess.Should().BeTrue();
        created.Value!.BodyHtml.Should().Be("Hola<br/>Adjunto XML");

        // Duplicate create guard (legacy result == -1)
        var duplicate = await service.SaveManualBeneficiaryEmailTemplateLegacyAsync(
            new SaveManualBeneficiaryEmailTemplateLegacyRequest(
                1,
                null,
                501,
                "Transportes Alfa",
                "CFDI_FACTURA",
                "Otro Asunto",
                "Otro Cuerpo",
                "tres@alfa.test",
                "tester"));

        duplicate.IsSuccess.Should().BeFalse();
        duplicate.ErrorCode.Should().Be("DUPLICATE_MANUAL_TEMPLATE");
        duplicate.Error.Should().Be("Este tipo de plantilla ya tiene una configuración con el beneficiario");

        // Edit locks BeneficiaryId and TemplateType per legacy code-behind (L51-52)
        var edited = await service.SaveManualBeneficiaryEmailTemplateLegacyAsync(
            new SaveManualBeneficiaryEmailTemplateLegacyRequest(
                1,
                created.Value.Id,
                999,
                "Otro Nombre",
                "OTRO_TIPO",
                "Asunto Editado",
                "Mensaje|*HTML|br*|Editado",
                "edit@alfa.test",
                "editor"));

        edited.IsSuccess.Should().BeTrue();
        edited.Value!.BeneficiaryId.Should().Be(501);
        edited.Value.TemplateType.Should().Be("CFDI_FACTURA");
        edited.Value.Subject.Should().Be("Asunto Editado");
        edited.Value.BodyHtml.Should().Be("Mensaje<br/>Editado");

        var deleted = await service.DeleteManualBeneficiaryEmailTemplateLegacyAsync(1, created.Value.Id, "auditor");
        deleted.IsSuccess.Should().BeTrue();

        var persisted = await db.ManualBeneficiaryEmailTemplateRecords.FindAsync(created.Value.Id);
        persisted!.IsDeleted.Should().BeTrue();
        persisted.DeletedBy.Should().Be("auditor");

        var listAfter = await service.ListManualBeneficiaryEmailTemplatesLegacyAsync(1, 501);
        listAfter.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task L760_PdfTemplateSelections_ShouldResolvePreviewTokensAndFilter()
    {
        var (_, service) = CreateSut();

        var liq = await service.SaveCompanyPdfTemplateSelectionLegacyAsync(
            new SaveCompanyPdfTemplateSelectionLegacyRequest(1, "LIQUIDACION_B1", 10, "PDF_LIQ_V1", "tester"));
        liq.IsSuccess.Should().BeTrue();
        liq.Value!.PreviewTokenKey.Should().Be("TokenLiquidacion");

        var trasp = await service.SaveCompanyPdfTemplateSelectionLegacyAsync(
            new SaveCompanyPdfTemplateSelectionLegacyRequest(1, "TraspasosEntreAlmacen", 11, "PDF_TRASP_V1", "tester"));
        trasp.IsSuccess.Should().BeTrue();
        trasp.Value!.PreviewTokenKey.Should().Be("TokenTraslados");

        var other = await service.SaveCompanyPdfTemplateSelectionLegacyAsync(
            new SaveCompanyPdfTemplateSelectionLegacyRequest(1, "FACTURA_CFDI", 12, "PDF_FAC_V2", "tester"));
        other.IsSuccess.Should().BeTrue();
        other.Value!.PreviewTokenKey.Should().BeNull();

        // Upsert updates templateId/code on same TemplateType
        var liqUpdated = await service.SaveCompanyPdfTemplateSelectionLegacyAsync(
            new SaveCompanyPdfTemplateSelectionLegacyRequest(1, "LIQUIDACION_B1", 25, "PDF_LIQ_V2", "editor"));
        liqUpdated.Value!.Id.Should().Be(liq.Value.Id);
        liqUpdated.Value.TemplateId.Should().Be(25);
        liqUpdated.Value.TemplateCode.Should().Be("PDF_LIQ_V2");

        var filtered = await service.ListCompanyPdfTemplateSelectionsLegacyAsync(1, "LIQ_V2");
        filtered.Value.Should().ContainSingle(x => x.TemplateType == "LIQUIDACION_B1");
    }

    [Fact]
    public async Task L762_CompanyBusinessRules_ShouldUpsertFilterByCategoryAndToggleWithReason()
    {
        var (_, service) = CreateSut();

        var rule = await service.UpsertCompanyBusinessRuleLegacyAsync(
            new UpsertCompanyBusinessRuleLegacyRequest(1, "val_carta_porte", "Validar Carta Porte", "dispatch", true, "tester"));
        rule.IsSuccess.Should().BeTrue();
        rule.Value!.RuleCode.Should().Be("VAL_CARTA_PORTE");
        rule.Value.DomainCategory.Should().Be("DISPATCH");
        rule.Value.IsActive.Should().BeTrue();

        var toggled = await service.ToggleCompanyBusinessRuleLegacyAsync(
            new ToggleCompanyBusinessRuleLegacyRequest(1, rule.Value.Id, false, "Desactivada temporalmente", "admin"));
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value!.IsActive.Should().BeFalse();
        toggled.Value.LastModifiedReason.Should().Be("Desactivada temporalmente");

        var byCat = await service.ListCompanyBusinessRulesLegacyAsync(1, "dispatch");
        byCat.Value.Should().ContainSingle(x => x.Id == rule.Value.Id && !x.IsActive);
    }
}
