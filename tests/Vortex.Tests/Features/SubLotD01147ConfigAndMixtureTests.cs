using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01147ConfigAndMixtureTests
{
    private static VortexDbContext CreateDb(string prefix) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid():N}")
            .Options);

    private static ExecutiveBiService CreateExecutiveBiService(VortexDbContext db) =>
        new(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            new Mock<IValidator<CreateKpiTargetRequest>>().Object,
            new Mock<IValidator<ResolveControlTowerAlertRequest>>().Object,
            NullLogger<ExecutiveBiService>.Instance);

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new CorporateGovernanceService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            NullLogger<CorporateGovernanceService>.Instance);
    }

    [Fact]
    public async Task L764_UserDynamicWebControlRules_ShouldRequireUserValidateBoolAndScopePerUser()
    {
        await using var db = CreateDb("D01147_UserCtrl");
        var service = CreateExecutiveBiService(db);

        var missingUserList = await service.ListUserDynamicWebControlRulesLegacyAsync(1, 0);
        missingUserList.IsSuccess.Should().BeFalse();
        missingUserList.Error.Should().Be("Selecciona un usuario para continuar.");

        var badBool = await service.SaveUserDynamicWebControlRuleLegacyAsync(
            new SaveUserDynamicWebControlRuleLegacyRequest(1, 42, "jdoe", "Despacho", "Viajes", "Button", "btnCerrar", "Enabled", "boolean", "NO_BOOL", true, "admin"));
        badBool.IsSuccess.Should().BeFalse();

        var saved = await service.SaveUserDynamicWebControlRuleLegacyAsync(
            new SaveUserDynamicWebControlRuleLegacyRequest(1, 42, "jdoe", "Despacho", "Viajes", "Button", "btnCerrar", "Enabled", "boolean", "false", true, "admin"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.ComponentValue.Should().Be("False");

        // Same rule for another user is isolated
        var otherUser = await service.SaveUserDynamicWebControlRuleLegacyAsync(
            new SaveUserDynamicWebControlRuleLegacyRequest(1, 99, "mgarcia", "Despacho", "Viajes", "Button", "btnCerrar", "Enabled", "boolean", "true", true, "admin"));
        otherUser.IsSuccess.Should().BeTrue();
        otherUser.Value!.Id.Should().NotBe(saved.Value.Id);

        var listUser42 = await service.ListUserDynamicWebControlRulesLegacyAsync(1, 42, "Despacho");
        listUser42.Value.Should().ContainSingle(x => x.TargetUserId == 42 && x.ComponentValue == "False");
    }

    [Fact]
    public async Task L765_DownloadFileNamePolicy_ShouldEnforceLegacyRegexAnd200CharLimit()
    {
        await using var db = CreateDb("D01147_FileNames");
        var service = CreateGovernanceService(db);

        // Disallowed character '/' or '@' rejected by legacy regex
        var invalidChar = await service.SaveCompanyDownloadFileNamePolicyLegacyAsync(
            new SaveCompanyDownloadFileNamePolicyLegacyRequest(1, "FAC/|FOLIO|", null, null, null, null, null, "admin"));
        invalidChar.IsSuccess.Should().BeFalse();
        invalidChar.Error.Should().Contain("caracteres no permitidos");

        // > 200 characters rejected
        var tooLong = await service.SaveCompanyDownloadFileNamePolicyLegacyAsync(
            new SaveCompanyDownloadFileNamePolicyLegacyRequest(1, new string('A', 201), null, null, null, null, null, "admin"));
        tooLong.IsSuccess.Should().BeFalse();
        tooLong.Error.Should().Contain("200 caracteres");

        // Valid fixed + dynamic dispatch document file names saved and reloaded
        var saved = await service.SaveCompanyDownloadFileNamePolicyLegacyAsync(
            new SaveCompanyDownloadFileNamePolicyLegacyRequest(
                1,
                "|SERIE|_|FOLIO|-|RFC|",
                "NC_|FOLIO|",
                "ND_|FOLIO|",
                "PAG_|FECHA|",
                "REPORTE_ACTIVO_|MES|",
                new List<DynamicDocumentFileNameItemInput>
                {
                    new(10, "Carta Porte PDF", "DESPACHO", "CP_|BITACORA|_|UNIDAD|.pdf")
                },
                "admin"));

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.InvoiceFileName.Should().Be("|SERIE|_|FOLIO|-|RFC|");
        saved.Value.DynamicDocuments.Should().ContainSingle(d => d.DocumentId == 10 && d.FileNamePattern == "CP_|BITACORA|_|UNIDAD|.pdf");
    }

    [Fact]
    public async Task L768_MixturePreparation_ShouldLoadUpsertAndFinalizeConfirmedQuantity()
    {
        await using var db = CreateDb("D01147_Mixture");
        var service = CreateGovernanceService(db);

        var created = await service.UpsertMixturePreparationLegacyAsync(
            new UpsertMixturePreparationLegacyRequest(1, "REV-2026-01", "Ing. Carlos Ruiz", 500m, "ops"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.Status.Should().Be("PENDIENTE");

        var finalized = await service.FinalizeMixturePreparationLegacyAsync(
            new FinalizeMixturePreparationLegacyRequest(1, created.Value.Id, 492.5m, "supervisor"));
        finalized.IsSuccess.Should().BeTrue();
        finalized.Value!.Status.Should().Be("FINALIZADA");
        finalized.Value.ConfirmedQuantity.Should().Be(492.5m);
        finalized.Value.FinalizedBy.Should().Be("supervisor");

        var loaded = await service.GetMixturePreparationByIdLegacyAsync(1, created.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.FormulaPreparer.Should().Be("Ing. Carlos Ruiz");
        loaded.Value.Status.Should().Be("FINALIZADA");
    }
}
