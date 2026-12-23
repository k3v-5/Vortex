using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0135ParityTests
{
    private static VortexDbContext CreateDbContext(string name, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("TEST_USER");
        return new VortexDbContext(options, tenantMock.Object);
    }

    [Fact]
    public async Task AbcCorreoAutorizaIncidencias_Should_PersistToggleAndReturnExactLegacyMessages()
    {
        using var db = CreateDbContext("D0135_EmailRules", 1);
        var service = new PayrollIncidentsService(db, Array.Empty<IPayrollIncidentsPolicy>());

        var missing = await service.GetAuthorizationEmailRuleByIdLegacyAsync(1, 999);
        missing.IsSuccess.Should().BeFalse();
        missing.Error.Should().Be("Ocurrió un error al obtener la informacion de las cuentas contables, por favor contacte a soporte.");

        var saved = await service.SaveAuthorizationEmailRuleLegacyAsync(1, new SaveIncidentAuthorizationEmailRuleLegacyRequest(
            0, "DIRECTOR OPERATIVO", "dir@vortex.mx;rh@vortex.mx", true, "ADMIN", 1), "ADMIN");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("Se guardó el registro");
        saved.Value.ConCopiaEnAutomatico.Should().BeTrue();

        var loaded = await service.GetAuthorizationEmailRuleByIdLegacyAsync(1, saved.Value.Id);
        loaded.IsSuccess.Should().BeTrue();
        loaded.Value!.Puesto.Should().Be("DIRECTOR OPERATIVO");
        loaded.Value.Correos.Should().Be("dir@vortex.mx;rh@vortex.mx");

        var updated = await service.SaveAuthorizationEmailRuleLegacyAsync(1, new SaveIncidentAuthorizationEmailRuleLegacyRequest(
            saved.Value.Id, "GERENTE RH", "rh@vortex.mx", false, "ADMIN", 1), "ADMIN");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.ConCopiaEnAutomatico.Should().BeFalse();

        var deleted = await service.DeleteAuthorizationEmailRuleLegacyAsync(1, saved.Value.Id, "ADMIN");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se eliminó el registro");

        var afterDelete = await service.GetAuthorizationEmailRuleByIdLegacyAsync(1, saved.Value.Id);
        afterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcControlEquipoHerramienta_Should_FilterDetailsAndTiresAndValidateAttachments()
    {
        using var db = CreateDbContext("D0135_Handover", 1);
        var service = new EquipmentChecklistService(db, Mock.Of<ITenantPolicyProvider>());

        var missing = await service.GetToolHandoverByIdLegacyAsync(1, 777);
        missing.IsSuccess.Should().BeFalse();
        missing.Error.Should().Be("Se detecto un error al recuperar datos de la cabecera.");

        var noHeaderAttach = await service.AttachHandoverPhotoLegacyAsync(1, new UploadEquipmentHandoverAttachmentLegacyRequest(
            0, 1, "foto.png", "image/png", Convert.ToBase64String(new byte[] { 1, 2, 3, 4 }), "ADMIN", 1));
        noHeaderAttach.IsSuccess.Should().BeFalse();
        noHeaderAttach.Error.Should().Be("Primero debe guardar la entrega para poder adjuntar archivos");

        var saveResult = await service.SaveToolHandoverLegacyAsync(1, new SaveEquipmentToolHandoverLegacyRequest(
            0,
            101,
            "TR-101",
            "PLA-123",
            201,
            "REM-201",
            202,
            "REM-202",
            55,
            "JUAN PEREZ",
            1,
            3,
            "MONTERREY",
            8,
            "ADMIN BASE",
            DateTime.UtcNow,
            125430m,
            75m,
            "Exterior ok",
            "Interior ok",
            "Motor ok",
            new List<SaveEquipmentToolHandoverDetailInput>
            {
                new(1, "Gato Hidraulico", 3, true, false, null),
                new(2, "Extintor", 1, false, true, "Recargar"),
                new(3, "Ignorado sin check ni obs", 2, false, false, null)
            },
            new List<SaveEquipmentToolHandoverTireInput>
            {
                new(101, 1, 1, "MICHELIN", "LL-01", "12mm", "", "1"),
                new(101, 1, 2, "", "", "", "", "")
            },
            new List<SaveEquipmentToolHandoverTireInput>
            {
                new(201, 2, 1, "BRIDGESTONE", "RL-01", "10mm", "", "1")
            },
            null,
            "SUPERVISOR",
            1));

        saveResult.IsSuccess.Should().BeTrue();
        saveResult.Value!.Details.Should().HaveCount(2);
        saveResult.Value.Tires.Should().HaveCount(2);
        saveResult.Value.TipoOperador.Should().Be(1);

        var badExt = await service.AttachHandoverPhotoLegacyAsync(1, new UploadEquipmentHandoverAttachmentLegacyRequest(
            saveResult.Value.IdEntrega, 1, "manual.pdf", "application/pdf", Convert.ToBase64String(new byte[] { 1, 2, 3, 4 }), "ADMIN", 1));
        badExt.IsSuccess.Should().BeFalse();
        badExt.Error.Should().Be("Solo se permite adjuntar imagenes");

        var tinyFile = await service.AttachHandoverPhotoLegacyAsync(1, new UploadEquipmentHandoverAttachmentLegacyRequest(
            saveResult.Value.IdEntrega, 1, "empty.jpg", "image/jpeg", Convert.ToBase64String(new byte[] { 1, 2 }), "ADMIN", 1));
        tinyFile.IsSuccess.Should().BeFalse();
        tinyFile.Error.Should().Be("No se agrego ningún adjunto ");

        var validPhoto = await service.AttachHandoverPhotoLegacyAsync(1, new UploadEquipmentHandoverAttachmentLegacyRequest(
            saveResult.Value.IdEntrega, 2, "evidencia.png", "image/png", Convert.ToBase64String(new byte[] { 137, 80, 78, 71, 13, 10 }), "ADMIN", 1));
        validPhoto.IsSuccess.Should().BeTrue();
        validPhoto.Value!.ContentHashSha256.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task AbcControlInspeccionesUnidad_Should_PersistChecklistTiresCatalogsAndReturnExactMessage()
    {
        using var db = CreateDbContext("D0135_UnitInspection", 1);
        db.TireDamageTypes.Add(new TireDamageType { CompanyId = 1, DamageCode = "COR", Name = "CORTE LATERAL", IsActive = true });
        db.CommercialPricingLookupItems.Add(new CommercialPricingLookupItem { CompanyId = 1, LookupType = "RIM_TYPE", Code = "ALU", Name = "ALUMINIO", IsActive = true });
        await db.SaveChangesAsync();

        var service = new PhysicalInspectionService(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreatePhysicalInspectionFormatCommand>>(),
            Mock.Of<IValidator<CreatePhysicalMechanicalInspectionCommand>>(),
            Mock.Of<IValidator<CreatePreTripInspectionRecordCommand>>(),
            Mock.Of<IValidator<CreateInspectionDamageEvidenceCommand>>(),
            Mock.Of<IValidator<VerifyTirePressureCommand>>(),
            NullLogger<PhysicalInspectionService>.Instance);

        var catalogs = await service.GetUnitControlTireCatalogsLegacyAsync(1);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.TireDamages.Should().ContainSingle(d => d.Name == "CORTE LATERAL");
        catalogs.Value.RimTypes.Should().ContainSingle(r => r.Name == "ALUMINIO");

        var missing = await service.GetUnitControlInspectionByIdLegacyAsync(1, 555);
        missing.IsSuccess.Should().BeFalse();
        missing.Error.Should().Be("Se detecto un error al recuperar datos de la cabecera.");

        var saved = await service.SaveUnitControlInspectionLegacyAsync(1, new SaveUnitControlInspectionLegacyRequest(
            0,
            2,
            305,
            "TR-305",
            "88-AB-1C",
            44,
            "PEDRO LOPEZ",
            19,
            "INSPECTOR NOM068",
            401,
            "CJ-401",
            DateTime.UtcNow,
            250100.5,
            new List<UnitControlInspectionItemInput>
            {
                new(10, "Luces", true, false, null),
                new(11, "Frenos", false, true, "Balata desgastada"),
                new(12, "Vacio", false, false, null)
            },
            new List<UnitControlTireCheckInput>
            {
                new(305, 1, 1, 11, 1, "CORTE LATERAL", 1, "ALUMINIO"),
                new(305, 1, 2, 0, null, null, null, null)
            },
            new List<UnitControlTireCheckInput>
            {
                new(401, 2, 1, 9, null, null, 1, "ALUMINIO")
            },
            "SUPERVISOR",
            1));

        saved.IsSuccess.Should().BeTrue();
        saved.Value!.Message.Should().Be("¡Se agrego correctamente la Inspeccion!");
        saved.Value.IdFormatoInspeccion.Should().Be(2);
        saved.Value.IdOperador.Should().Be(44);
        saved.Value.NombreOperador.Should().Be("PEDRO LOPEZ");
        saved.Value.OverallResult.Should().Be(InspectionOverallResult.PassedWithObservations.ToString());
        saved.Value.Details.Should().HaveCount(2);
        saved.Value.TractorTires.Should().ContainSingle();
        saved.Value.TrailerTires.Should().ContainSingle();
    }
}
