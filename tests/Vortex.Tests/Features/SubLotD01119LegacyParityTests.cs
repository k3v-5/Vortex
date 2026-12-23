using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01119LegacyParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new VortexDbContext(opts);
    }

    private static CommercialAgreementsPricingService CreateService(VortexDbContext db) =>
        new(db, new StubTenantPolicyProvider(), NullLogger<CommercialAgreementsPricingService>.Instance);

    private sealed class StubTenantPolicyProvider : ITenantPolicyProvider
    {
        public TPolicy GetPolicy<TPolicy>(int companyId) where TPolicy : class =>
            Activator.CreateInstance<TPolicy>();
    }

    private static async Task SeedCompaniesAndUserAsync(VortexDbContext db)
    {
        db.Companies.AddRange(
            new Company(1, "Vortex Transport SA", "Vortex 1", "VTX010101AAA", "V1"),
            new Company(2, "Vortex Cargo SA", "Vortex 2", "VTX020202BBB", "V2"));

        db.SystemUsers.Add(new SystemUser(101, "pricing.auth", "pricing@vortex.local", "Autorizador Pricing", "HASH", 1, false, true));
        db.LegacyMeasurementUnits.Add(new LegacyMeasurementUnitRecord { Id = 10, CompanyId = null, IsGlobalCatalog = true, Code = "KM", Description = "Kilometro", Status = "ACTIVO" });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task PricingMailConfig_ShouldForceTlsOffForOutboundMaskSecretsAndPreserveOnBlankUpdate()
    {
        await using var db = CreateDb(nameof(PricingMailConfig_ShouldForceTlsOffForOutboundMaskSecretsAndPreserveOnBlankUpdate));
        await SeedCompaniesAndUserAsync(db);
        var svc = CreateService(db);

        var saveInbound = await svc.SavePricingMailConfigLegacyAsync(
            1,
            new SavePricingMailConfigLegacyRequest(
                0, 1, "inbox@vortex.local", "inbox.user", "ClaveEntrada1", "imap.vortex.local", "993",
                "ENTRADA", true, "Cuerpo ignorado en entrada", "<b>Firma</b>", true, "admin"),
            "admin");

        saveInbound.IsSuccess.Should().BeTrue();
        saveInbound.Value!.UseTls.Should().BeTrue();
        saveInbound.Value.DeleteMails.Should().BeTrue();
        saveInbound.Value.BodyText.Should().BeEmpty();
        saveInbound.Value.HasCredential.Should().BeTrue();
        saveInbound.Value.MaskedCredential.Should().Match(s => s.All(c => c == '*'));

        var saveOutbound = await svc.SavePricingMailConfigLegacyAsync(
            1,
            new SavePricingMailConfigLegacyRequest(
                0, 1, "quotes@vortex.local", "quotes.user", "ClaveSalida1", "smtp.vortex.local", "587",
                "SALIDA", true, "Estimado cliente", "<p>Atentamente Vortex</p>", true, "admin"),
            "admin");

        saveOutbound.IsSuccess.Should().BeTrue();
        saveOutbound.Value!.UseTls.Should().BeFalse();
        saveOutbound.Value.DeleteMails.Should().BeFalse();
        saveOutbound.Value.BodyText.Should().Be("Estimado cliente");
        saveOutbound.Value.HtmlSignature.Should().Be("<p>Atentamente Vortex</p>");

        var updateOutbound = await svc.SavePricingMailConfigLegacyAsync(
            1,
            new SavePricingMailConfigLegacyRequest(
                saveOutbound.Value.Id, 1, "quotes2@vortex.local", "quotes.user", "************", "smtp2.vortex.local", "465",
                "SALIDA", true, "Actualizado", "<p>Firma 2</p>", false, "admin"),
            "admin");
        updateOutbound.IsSuccess.Should().BeTrue();

        var storedOutbound = await db.PricingMailConfigurationRecords.FirstAsync(x => x.Id == saveOutbound.Value.Id);
        storedOutbound.MailCredentialValue.Should().Be("ClaveSalida1");

        var dual = await svc.GetPricingMailConfigsLegacyAsync(1);
        dual.IsSuccess.Should().BeTrue();
        dual.Value!.Inbound.Should().NotBeNull();
        dual.Value.Outbound!.EmailAddress.Should().Be("quotes2@vortex.local");

        var deleted = await svc.DeletePricingMailConfigLegacyAsync(1, saveInbound.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado correctamente");
    }

    [Fact]
    public async Task PricingNotesCatalog_ShouldCreateUpdateFilterByCompanyAndSoftDelete()
    {
        await using var db = CreateDb(nameof(PricingNotesCatalog_ShouldCreateUpdateFilterByCompanyAndSoftDelete));
        await SeedCompaniesAndUserAsync(db);
        var svc = CreateService(db);

        var n1 = await svc.SavePricingNoteLegacyAsync(1, new SavePricingNoteLegacyRequest(0, 1, "Precios sujetos a vigencia", "admin"), "admin");
        var n2 = await svc.SavePricingNoteLegacyAsync(2, new SavePricingNoteLegacyRequest(0, 2, "Nota empresa dos", "admin"), "admin");

        n1.IsSuccess.Should().BeTrue();
        n2.IsSuccess.Should().BeTrue();

        var edited = await svc.SavePricingNoteLegacyAsync(1, new SavePricingNoteLegacyRequest(n1.Value!.Id, 1, "Precios en MXN mas IVA", "editor"), "editor");
        edited.IsSuccess.Should().BeTrue();
        edited.Value!.NoteText.Should().Be("Precios en MXN mas IVA");

        var listC1 = await svc.ListPricingNotesLegacyAsync(1);
        listC1.Value.Should().ContainSingle(x => x.Id == n1.Value.Id);

        var delCrossTenant = await svc.DeletePricingNoteLegacyAsync(1, n2.Value!.Id, "admin");
        delCrossTenant.IsSuccess.Should().BeFalse();

        var delOk = await svc.DeletePricingNoteLegacyAsync(1, n1.Value.Id, "admin");
        delOk.IsSuccess.Should().BeTrue();
        (await svc.ListPricingNotesLegacyAsync(1)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task PricingSystemParametersExtended_ShouldAutoSeedDefaultsBlockSystemEditsAndPreserveDecimals()
    {
        await using var db = CreateDb(nameof(PricingSystemParametersExtended_ShouldAutoSeedDefaultsBlockSystemEditsAndPreserveDecimals));
        await SeedCompaniesAndUserAsync(db);
        var svc = CreateService(db);

        var seeded = await svc.ListPricingSystemParametersExtendedLegacyAsync(1);
        seeded.IsSuccess.Should().BeTrue();
        seeded.Value!.Should().Contain(x => x.Code == "KMS_RUTA" && !x.IsEditable);

        var defaultParam = seeded.Value!.First(x => !x.IsEditable);
        var editDefault = await svc.SavePricingSystemParameterExtendedLegacyAsync(
            1,
            new SavePricingSystemParameterExtendedRequest(
                defaultParam.Id, 1, "KMS_RUTA", "Intento", "Desc", 10, 10, 2, 1,
                true, 1.5m, 1.5m, 1m, 1m, false, null, string.Empty, "admin"),
            "admin");
        editDefault.IsSuccess.Should().BeFalse();
        editDefault.Error.Should().Contain("no son editables");

        var custom = await svc.SavePricingSystemParameterExtendedLegacyAsync(
            1,
            new SavePricingSystemParameterExtendedRequest(
                0, 1, "estadia_patio", "Estadia en Patio", "Factor de estadia", 10, 10, 4, 3,
                true, 2.3456m, 1.1234m, 3.5m, 0.25m, false, 1, "HORAS * FACTOR", "admin"),
            "admin");
        custom.IsSuccess.Should().BeTrue();
        custom.Value!.Code.Should().Be("ESTADIA_PATIO");
        custom.Value.SumLoadFactor.Should().Be(2.3456m);
        custom.Value.SumUnloadFactor.Should().Be(1.1234m);

        var dup = await svc.SavePricingSystemParameterExtendedLegacyAsync(
            1,
            new SavePricingSystemParameterExtendedRequest(
                0, 1, "ESTADIA_PATIO", "Duplicado", "Desc", 10, 10, 4, 3,
                false, 0m, 0m, 0m, 0m, false, null, string.Empty, "admin"),
            "admin");
        dup.IsSuccess.Should().BeFalse();

        var delDefault = await svc.DeletePricingSystemParameterExtendedLegacyAsync(1, defaultParam.Id, "admin");
        delDefault.IsSuccess.Should().BeFalse();

        var delCustom = await svc.DeletePricingSystemParameterExtendedLegacyAsync(1, custom.Value.Id, "admin");
        delCustom.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task PricingAuthorizationHierarchy_ShouldListUsersRejectDuplicatesAndPersistDecimalLimit()
    {
        await using var db = CreateDb(nameof(PricingAuthorizationHierarchy_ShouldListUsersRejectDuplicatesAndPersistDecimalLimit));
        await SeedCompaniesAndUserAsync(db);
        var svc = CreateService(db);

        var users = await svc.GetPricingAuthUsersLegacyAsync(1);
        users.IsSuccess.Should().BeTrue();
        users.Value!.Should().ContainSingle(u => u.UserId == 101 && u.Username == "pricing.auth");

        var created = await svc.SavePricingAuthPermissionLegacyAsync(
            1,
            new SavePricingAuthPermissionLegacyRequest(0, 1, 101, 18.7550m, "Nivel Gerencial", "admin"),
            "admin");
        created.IsSuccess.Should().BeTrue();
        created.Value!.AllowedValue.Should().Be(18.7550m);

        var dup = await svc.SavePricingAuthPermissionLegacyAsync(
            1,
            new SavePricingAuthPermissionLegacyRequest(0, 1, 101, 25m, "Otro", "admin"),
            "admin");
        dup.IsSuccess.Should().BeFalse();

        var list = await svc.ListPricingAuthPermissionsLegacyAsync(1);
        list.Value.Should().ContainSingle(x => x.Id == created.Value.Id && x.FullName == "Autorizador Pricing");

        var del = await svc.DeletePricingAuthPermissionLegacyAsync(1, created.Value.Id, "admin");
        del.IsSuccess.Should().BeTrue();
        del.Value.Should().Be("Eliminado correctamente");
    }

    [Fact]
    public async Task PricingSeriesCatalog_ShouldEnforceLegacyMessagesUppercaseAndUniqueNames()
    {
        await using var db = CreateDb(nameof(PricingSeriesCatalog_ShouldEnforceLegacyMessagesUppercaseAndUniqueNames));
        await SeedCompaniesAndUserAsync(db);
        var svc = CreateService(db);

        var emptyType = await svc.SavePricingSeriesCatalogLegacyAsync(
            1,
            new SavePricingSeriesCatalogLegacyRequest(0, 1, "", "PRICING", "COT", 1, string.Empty, false, false, false, false, 0, 0, string.Empty, "admin"),
            "admin");
        emptyType.IsSuccess.Should().BeFalse();
        emptyType.Error.Should().Be("Es necesario agregar el Tipo de la serie");

        var negInit = await svc.SavePricingSeriesCatalogLegacyAsync(
            1,
            new SavePricingSeriesCatalogLegacyRequest(0, 1, "COTIZACION", "PRICING", "COT", -5, string.Empty, false, false, false, false, 0, 0, string.Empty, "admin"),
            "admin");
        negInit.IsSuccess.Should().BeFalse();
        negInit.Error.Should().Be("El campo \"Inicial\" no puede tener un numero negativo");

        var created = await svc.SavePricingSeriesCatalogLegacyAsync(
            1,
            new SavePricingSeriesCatalogLegacyRequest(0, 1, "COTIZACION", "PRICING", " cotp ", 10, "COT", false, false, false, false, 0, 0, string.Empty, "admin"),
            "admin");
        created.IsSuccess.Should().BeTrue();
        created.Value!.SeriesName.Should().Be("COTP");
        created.Value.Message.Should().Be("Registrado con éxito");

        var dup = await svc.SavePricingSeriesCatalogLegacyAsync(
            1,
            new SavePricingSeriesCatalogLegacyRequest(0, 1, "COTIZACION", "PRICING", "COTP", 20, "COT", false, false, false, false, 0, 0, string.Empty, "admin"),
            "admin");
        dup.IsSuccess.Should().BeFalse();
        dup.Error.Should().Be("No se puede agregar la serie porque ya existe una serie con ese nombre");

        var deleted = await svc.DeletePricingSeriesCatalogLegacyAsync(1, created.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();
        (await svc.ListPricingSeriesCatalogLegacyAsync(1)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task PricingCatalogTypes_ShouldSyncAnswersSoftDeleteRemovedAndBlockNonEditableDelete()
    {
        await using var db = CreateDb(nameof(PricingCatalogTypes_ShouldSyncAnswersSoftDeleteRemovedAndBlockNonEditableDelete));
        await SeedCompaniesAndUserAsync(db);
        var svc = CreateService(db);

        var created = await svc.SavePricingCatalogTypeLegacyAsync(
            1,
            new SavePricingCatalogTypeLegacyRequest(
                0, 1, "Tipo Unidad", true, false,
                [new(0, "Tractocamion 53"), new(0, "Full Doble Remolque")],
                "admin"),
            "admin");

        created.IsSuccess.Should().BeTrue();
        created.Value!.Answers.Should().HaveCount(2);
        int keepId = created.Value.Answers[0].Id;

        var updated = await svc.SavePricingCatalogTypeLegacyAsync(
            1,
            new SavePricingCatalogTypeLegacyRequest(
                created.Value.Id, 1, "Tipo Equipo", true, true,
                [new(keepId, "Tractocamion 53"), new(0, "Rabon Refrigerado")],
                "admin"),
            "admin");

        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Answers.Select(a => a.AnswerText).Should().BeEquivalentTo(["Tractocamion 53", "Rabon Refrigerado"]);

        var allAnswers = await db.PricingCatalogTypeAnswerRecords.IgnoreQueryFilters()
            .Where(a => a.PricingCatalogTypeId == created.Value.Id)
            .ToListAsync();
        allAnswers.Count(a => a.IsDeleted && a.StatusReg == 4).Should().Be(1);

        var lockedType = new PricingCatalogTypeRecord { CompanyId = 1, Name = "SISTEMA", IsDropDown = true, IsEditable = false, StatusReg = 1 };
        db.PricingCatalogTypeRecords.Add(lockedType);
        await db.SaveChangesAsync();

        var delLocked = await svc.DeletePricingCatalogTypeLegacyAsync(1, lockedType.Id, "admin");
        delLocked.IsSuccess.Should().BeFalse();

        var delOk = await svc.DeletePricingCatalogTypeLegacyAsync(1, created.Value.Id, "admin");
        delOk.IsSuccess.Should().BeTrue();
    }
}
