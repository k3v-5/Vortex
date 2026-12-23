using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0162ParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static ITenantContext CreateTenant(int companyId, string user = "AUDITOR_D0162")
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        mock.Setup(t => t.CurrentUser).Returns(user);
        return mock.Object;
    }

    private static CommercialAgreementsPricingService CreatePricingService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<CommercialAgreementsPricingService>.Instance);

    private static TrailerInterchangeService CreateTrailerService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateTrailerInterchangeDto>>(),
            Mock.Of<IValidator<AddTrailerDamageDto>>(),
            Mock.Of<IValidator<CreateTrailerLineOwnerDto>>(),
            Mock.Of<IValidator<RegisterYardMovementDto>>(),
            Mock.Of<IValidator<RegisterAuthorizedTractorDto>>());

    private static TelecomMobileDeviceService CreateTelecomService(VortexDbContext db, int companyId) =>
        new(
            db,
            CreateTenant(companyId),
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomAccountPayload>>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomDataPlanPayload>>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomMobileDevicePayload>>(),
            Mock.Of<IValidator<CreateOrUpdateTelecomSimCardPayload>>(),
            Mock.Of<IValidator<AssignTelecomTerminalPayload>>(),
            Mock.Of<IValidator<ReturnTelecomTerminalPayload>>(),
            Mock.Of<IValidator<ConfigureTelecomMobileAppAccessPayload>>());

    private static TripSettlementService CreateSettlementService(VortexDbContext db, int companyId) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), CreateTenant(companyId));

    [Fact]
    public async Task QuoteLegends_SingleDefaultPerCompanySaveSelectAndDelete_RespectsTenantIsolation()
    {
        await using var db = CreateDb(nameof(QuoteLegends_SingleDefaultPerCompanySaveSelectAndDelete_RespectsTenantIsolation));
        var svc = CreatePricingService(db);

        var invalid = await svc.SaveQuoteLegendLegacyAsync(14, new SaveQuoteLegendLegacyRequest(null, 14, "   ", true, "VENTAS_01"), "VENTAS_01");
        invalid.IsSuccess.Should().BeFalse();

        var first = await svc.SaveQuoteLegendLegacyAsync(14, new SaveQuoteLegendLegacyRequest(null, 14, "Tarifa válida por 15 días hábiles.", true, "VENTAS_01"), "VENTAS_01");
        first.IsSuccess.Should().BeTrue();
        first.Value!.Message.Should().Be("Registro guardado correctamente.");
        first.Value.IsDefault.Should().BeTrue();

        var second = await svc.SaveQuoteLegendLegacyAsync(14, new SaveQuoteLegendLegacyRequest(null, 14, "Incluye maniobras en patio origen.", true, "VENTAS_01"), "VENTAS_01");
        second.IsSuccess.Should().BeTrue();
        second.Value!.IsDefault.Should().BeTrue();

        var reloadedFirst = await svc.GetQuoteLegendByIdLegacyAsync(14, first.Value.Id);
        reloadedFirst.IsSuccess.Should().BeTrue();
        reloadedFirst.Value!.IsDefault.Should().BeFalse();

        var crossTenant = await svc.GetQuoteLegendByIdLegacyAsync(99, second.Value.Id);
        crossTenant.IsSuccess.Should().BeFalse();

        var delete = await svc.DeleteQuoteLegendLegacyAsync(14, second.Value.Id, "VENTAS_01");
        delete.IsSuccess.Should().BeTrue();
        delete.Value.Should().Be("Registro eliminado correctamente.");

        var list = await svc.ListQuoteLegendsLegacyAsync(14);
        list.Value.Should().ContainSingle(l => l.Id == first.Value.Id);
    }

    [Fact]
    public async Task TrailerLines_SaveValidateDuplicateReactivateAndCancel_MatchesLegacyMessages()
    {
        await using var db = CreateDb(nameof(TrailerLines_SaveValidateDuplicateReactivateAndCancel_MatchesLegacyMessages));
        var svc = CreateTrailerService(db);

        var missing = await svc.SaveTrailerLineLegacyAsync(21, new SaveTrailerLineLegacyRequest(null, 21, "", "Sin Clave", null, null, "TRAFICO"), "TRAFICO");
        missing.IsSuccess.Should().BeFalse();
        missing.Error.Should().Be("Favor de llenar todos los campos requeridos");

        var saved = await svc.SaveTrailerLineLegacyAsync(21, new SaveTrailerLineLegacyRequest(null, 21, "jbht", "J.B. Hunt Transport", "JBHT", "US", "TRAFICO"), "TRAFICO");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Registro guardado con exito");
        saved.Value.LineCode.Should().Be("JBHT");

        var dup = await svc.SaveTrailerLineLegacyAsync(21, new SaveTrailerLineLegacyRequest(null, 21, "JBHT", "Duplicado", null, null, "TRAFICO"), "TRAFICO");
        dup.IsSuccess.Should().BeFalse();

        var cancelEmpty = await svc.DeleteTrailerLineLegacyAsync(21, 0, "TRAFICO");
        cancelEmpty.IsSuccess.Should().BeFalse();
        cancelEmpty.Error.Should().Be("No a seleccionado un registro para eliminar");

        var cancelOk = await svc.DeleteTrailerLineLegacyAsync(21, saved.Value.Id, "TRAFICO");
        cancelOk.IsSuccess.Should().BeTrue();
        cancelOk.Value.Should().Be($"El registro <b>{saved.Value.Id}</b> fue Cancelado!.");

        var reactivated = await svc.SaveTrailerLineLegacyAsync(21, new SaveTrailerLineLegacyRequest(null, 21, "JBHT", "J.B. Hunt Reactivada", "JBHT", "US", "TRAFICO"), "TRAFICO");
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value!.Id.Should().Be(saved.Value.Id);

        var filtered = await svc.ListTrailerLinesLegacyAsync(21, "Reactivada");
        filtered.Value.Should().ContainSingle();
        (await svc.ListTrailerLinesLegacyAsync(88)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task BusinessLines_OwnersValidationUpsertAndDelete_MaintainsExtensionAndTenantIsolation()
    {
        await using var db = CreateDb(nameof(BusinessLines_OwnersValidationUpsertAndDelete_MaintainsExtensionAndTenantIsolation));
        var ownerA = new CorporateShareholder { CompanyId = 31, FullName = "Vortex Operaciones SA", Rfc = "VOP900101AAA", Status = "ACTIVO" };
        var ownerB = new CorporateShareholder { CompanyId = 31, FullName = "Vortex Pacífico SA", Rfc = "OPA950505BBB", Status = "ACTIVO" };
        var ownerOther = new CorporateShareholder { CompanyId = 99, FullName = "Empresa Ajena SA", Rfc = "EAJ010101CCC", Status = "ACTIVO" };
        db.CorporateShareholders.AddRange(ownerA, ownerB, ownerOther);
        await db.SaveChangesAsync();

        var svc = CreateTelecomService(db, 31);

        var owners = await svc.GetBusinessLineOwnersLegacyAsync(31);
        owners.IsSuccess.Should().BeTrue();
        owners.Value.Should().HaveCount(2);

        var missingOwner = await svc.SaveBusinessLineLegacyAsync(31, new SaveBusinessLineLegacyRequest(null, 31, 0, "Dedicated Cross-Border", null, "CC-01", "ADMIN"), "ADMIN");
        missingOwner.IsSuccess.Should().BeFalse();
        missingOwner.Error.Should().Be("Selecciona un Propietario y coloca el nombre de la línea!");

        var wrongOwner = await svc.SaveBusinessLineLegacyAsync(31, new SaveBusinessLineLegacyRequest(null, 31, ownerOther.Id, "Cross-Tenant", null, null, "ADMIN"), "ADMIN");
        wrongOwner.IsSuccess.Should().BeFalse();

        var created = await svc.SaveBusinessLineLegacyAsync(31, new SaveBusinessLineLegacyRequest(null, 31, ownerA.Id, "Refrigerado Laredo", null, "CC-LAR", "ADMIN"), "ADMIN");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Linea Guardada exitosamente!");
        created.Value.OwnerName.Should().Be("Vortex Operaciones SA");

        var updated = await svc.SaveBusinessLineLegacyAsync(31, new SaveBusinessLineLegacyRequest(created.Value.Id, 31, ownerB.Id, "Refrigerado Pacífico", created.Value.LineCode, "CC-PAC", "ADMIN"), "ADMIN");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Message.Should().Be("Linea Actualizada exitosamente!");
        updated.Value.OwnerId.Should().Be(ownerB.Id);

        var deleted = await svc.DeleteBusinessLineLegacyAsync(31, created.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó el registro.");
        (await svc.ListBusinessLinesLegacyAsync(31)).Value.Should().BeEmpty();
    }

    [Fact]
    public async Task LasherConcepts_SaveUpdateValidateAccountCodeAndDelete_PreservesLegacySemantics()
    {
        await using var db = CreateDb(nameof(LasherConcepts_SaveUpdateValidateAccountCodeAndDelete_PreservesLegacySemantics));
        var svc = CreateSettlementService(db, 42);

        var bothFlags = await svc.SaveLasherConceptLegacyAsync(42, new SaveLasherSettlementConceptLegacyRequest(null, 42, "Maniobra Inválida", true, true, "001", "6100-01-002", "Gastos Maniobra", null, null, "LIQ_01"), "LIQ_01");
        bothFlags.IsSuccess.Should().BeFalse();

        var longCfdi = await svc.SaveLasherConceptLegacyAsync(42, new SaveLasherSettlementConceptLegacyRequest(null, 42, "Amarre Acero", true, false, "ABCD", "6100-01-002", "Gastos Maniobra", null, null, "LIQ_01"), "LIQ_01");
        longCfdi.IsSuccess.Should().BeFalse();

        var saved = await svc.SaveLasherConceptLegacyAsync(42, new SaveLasherSettlementConceptLegacyRequest(null, 42, "Amarre y Trincado de Bobina", true, false, "p01", "6100-01-002", "Maniobras Puerto", null, null, "LIQ_01"), "LIQ_01");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be($"El registro {saved.Value.Id} fue actualizado!.");
        saved.Value.CfdiReportCode.Should().Be("P01");
        saved.Value.RelatedAccountCode.Should().Be("6100-01-002");
        saved.Value.IsExternalExpense.Should().BeTrue();

        var byId = await svc.GetLasherConceptByIdLegacyAsync(42, saved.Value.Id);
        byId.IsSuccess.Should().BeTrue();
        byId.Value!.RelatedAccountName.Should().Be("Maniobras Puerto");

        var wrongTenant = await svc.GetLasherConceptByIdLegacyAsync(99, saved.Value.Id);
        wrongTenant.IsSuccess.Should().BeFalse();

        var deleted = await svc.DeleteLasherConceptLegacyAsync(42, saved.Value.Id, "LIQ_01");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El registro fue Eliminado");
        (await svc.ListLasherConceptsLegacyAsync(42)).Value.Should().BeEmpty();
    }
}
