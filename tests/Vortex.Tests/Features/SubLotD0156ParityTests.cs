using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTeams.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0156ParityTests
{
    private const int TenantAlpha = 1;
    private const int TenantBeta = 2;

    private static VortexDbContext CreateDb() =>
        new(new DbContextOptionsBuilder<VortexDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static ITenantContext CreateTenant(int companyId)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(t => t.CurrentCompanyId).Returns(companyId);
        return tenantMock.Object;
    }

    private static RouteOperationService CreateRouteService(VortexDbContext db, int companyId = TenantAlpha)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new RouteOperationService(
            db,
            policyMock.Object,
            CreateTenant(companyId),
            NullLogger<RouteOperationService>.Instance,
            new CreateOperationalRouteValidator(),
            new CreateRouteSubSegmentValidator(),
            new CreateRouteCheckpointValidator(),
            new CreateRouteGeofenceValidator(),
            new CreateRouteTransitTimeMatrixValidator(),
            new CreateRouteSafetyRestrictionValidator(),
            new VerifyRouteComplianceValidator());
    }

    private static CorporateGovernanceService CreateGovernanceService(VortexDbContext db, int companyId = TenantAlpha)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new CorporateGovernanceService(
            db,
            policyMock.Object,
            CreateTenant(companyId),
            NullLogger<CorporateGovernanceService>.Instance);
    }

    private static FleetTeamAndCrewService CreateFleetService(VortexDbContext db, int companyId = TenantAlpha)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new FleetTeamAndCrewService(
            db,
            policyMock.Object,
            CreateTenant(companyId),
            NullLogger<FleetTeamAndCrewService>.Instance,
            new CreateOrUpdateFleetTeamCrewRequestValidator(),
            new CreateOrUpdateUnitStatusRequestValidator(),
            new RecordUnitStatusTransitionRequestValidator(),
            new CreateOrUpdateUnitGroupRequestValidator(),
            new CreateOrUpdateUnitCategoryRequestValidator(),
            new CreateOrUpdateForeignUnitRequestValidator(),
            new RegisterShiftLogRequestValidator(),
            new ModifyAssignedUnitOrOperatorRequestValidator());
    }

    private static OccupationalHealthService CreateOccupationalService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new OccupationalHealthService(
            db,
            policyMock.Object,
            new CreateDriverMedicalExamDtoValidator(),
            new AddMedicalExamCriterionDtoValidator(),
            new CreateDrugAlcoholTestDtoValidator(),
            new CreateOccupationalDisabilityDtoValidator(),
            new AuthorizeDisabilityDtoValidator(),
            new CreateFatigueAssessmentDtoValidator(),
            new CreateConsultationPrescriptionDtoValidator());
    }

    [Fact]
    public async Task AbcGeocerca_SaveGeoPointPolygonAndVertices_ShouldComputeCentroidAndFilterByClientAndCompany()
    {
        await using var db = CreateDb();
        var serviceAlpha = CreateRouteService(db, TenantAlpha);
        var serviceBeta = CreateRouteService(db, TenantBeta);

        var invalidCircle = await serviceAlpha.SaveGeoPointLegacyAsync(
            new SaveGeoPointLegacyRequest(null, TenantAlpha, 55, null, "GEO-BAD", "Punto Inválido", 19.4326, -99.1332, 0, "ACTIVO", "auditor"));
        invalidCircle.IsSuccess.Should().BeFalse();
        invalidCircle.Error.Should().Contain("radio");

        var savedPoint = await serviceAlpha.SaveGeoPointLegacyAsync(
            new SaveGeoPointLegacyRequest(null, TenantAlpha, 55, null, "GEO-01", "Cedis México Norte", 19.615, -99.210, 350, "ACTIVO", "auditor"));
        savedPoint.IsSuccess.Should().BeTrue();
        savedPoint.Value!.GeoType.Should().Be("CIRCLE");
        savedPoint.Value.RadiusMeters.Should().Be(350);

        var invalidPoly = await serviceAlpha.SaveGeofencePolygonLegacyAsync(
            new SaveGeofencePolygonLegacyRequest(
                null,
                TenantAlpha,
                55,
                null,
                "POLY-BAD",
                "Incompleto",
                new List<GeoPointGeofenceVertexDto> { new(1, 19.4, -99.1), new(2, 19.5, -99.2) },
                "ACTIVO",
                "auditor"));
        invalidPoly.IsSuccess.Should().BeFalse();

        var savedPoly = await serviceAlpha.SaveGeofencePolygonLegacyAsync(
            new SaveGeofencePolygonLegacyRequest(
                null,
                TenantAlpha,
                55,
                null,
                "POLY-01",
                "Patio Monterrey",
                new List<GeoPointGeofenceVertexDto>
                {
                    new(1, 25.60, -100.30),
                    new(2, 25.62, -100.28),
                    new(3, 25.61, -100.26)
                },
                "ACTIVO",
                "auditor"));
        savedPoly.IsSuccess.Should().BeTrue();
        savedPoly.Value!.Vertices.Should().HaveCount(3);
        savedPoly.Value.CenterLatitude.Should().BeApproximately(25.61, 0.001);

        var betaLookup = await serviceBeta.GetGeofencesByCompanyLegacyAsync(TenantBeta, 55, null, null);
        betaLookup.IsSuccess.Should().BeTrue();
        betaLookup.Value.Should().BeEmpty();

        var delVertices = await serviceAlpha.DeleteGeofenceVerticesLegacyAsync(savedPoly.Value.Id, TenantAlpha, "auditor");
        delVertices.IsSuccess.Should().BeTrue();
        delVertices.Value!.DeletedVerticesCount.Should().Be(3);
    }

    [Fact]
    public async Task AbcGrupoEmpresa_ShouldNormalizeUppercaseRejectActiveDuplicateAndReactivateSoftDeleted()
    {
        await using var db = CreateDb();
        var service = CreateGovernanceService(db, TenantAlpha);

        var missingType = await service.SaveCompanyGroupLegacyAsync(
            new SaveCorporateCompanyGroupLegacyRequest(null, TenantAlpha, null, "Grupo Centro", string.Empty, "Desc", true, true, "admin"));
        missingType.IsSuccess.Should().BeFalse();
        missingType.Error.Should().Be("El campo Tipo es requerido.");

        var created = await service.SaveCompanyGroupLegacyAsync(
            new SaveCorporateCompanyGroupLegacyRequest(null, TenantAlpha, null, "Grupo Bajío", "Operativo", "Zona Bajio", true, true, "admin"));
        created.IsSuccess.Should().BeTrue();
        created.Value!.GroupName.Should().Be("GRUPO BAJÍO");
        created.Value.Message.Should().Be("Guardado correctamente");

        var duplicate = await service.SaveCompanyGroupLegacyAsync(
            new SaveCorporateCompanyGroupLegacyRequest(null, TenantAlpha, null, "grupo bajío", "Fiscal", "Otra desc", false, false, "admin"));
        duplicate.IsSuccess.Should().BeFalse();
        duplicate.Error.Should().Be("Grupo ya registrado, cambie el nombre.");

        var deleted = await service.DeleteCompanyGroupLegacyAsync(created.Value.Id, TenantAlpha, "admin");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Eliminado correctamente");

        var reactivated = await service.SaveCompanyGroupLegacyAsync(
            new SaveCorporateCompanyGroupLegacyRequest(null, TenantAlpha, null, "GRUPO BAJÍO", "Corporativo", "Reactivado", true, true, "admin"));
        reactivated.IsSuccess.Should().BeTrue();
        reactivated.Value!.Id.Should().Be(created.Value.Id);
        reactivated.Value.Status.Should().Be("ACTIVO");
        reactivated.Value.GroupType.Should().Be("CORPORATIVO");
    }

    [Fact]
    public async Task AbcGruposUnidades_And_AbcGrupoTipoAdjunto_ShouldValidateRequiredFieldsAndLifecycle()
    {
        await using var db = CreateDb();
        var fleetService = CreateFleetService(db, TenantAlpha);
        var govService = CreateGovernanceService(db, TenantAlpha);

        var badStatusUnitGroup = await fleetService.SaveUnitGroupLegacyAsync(
            new SaveFleetUnitGroupLegacyRequest(null, TenantAlpha, null, "Refrigerados", "Caja fría", "MTY", "FEMSA", 12, "PENDIENTE", "coord"));
        badStatusUnitGroup.IsSuccess.Should().BeFalse();

        var savedUnitGroup = await fleetService.SaveUnitGroupLegacyAsync(
            new SaveFleetUnitGroupLegacyRequest(null, TenantAlpha, "GU-REF", "Refrigerados", "Caja fría", "MTY", "FEMSA", 12, "ACTIVO", "coord"));
        savedUnitGroup.IsSuccess.Should().BeTrue();
        savedUnitGroup.Value!.Status.Should().Be("ACTIVO");

        var dupUnitGroup = await fleetService.SaveUnitGroupLegacyAsync(
            new SaveFleetUnitGroupLegacyRequest(null, TenantAlpha, "GU-REF2", "refrigerados", "Dup", "MTY", null, 5, "ACTIVO", "coord"));
        dupUnitGroup.IsSuccess.Should().BeFalse();

        var delUnitGroup = await fleetService.DeleteUnitGroupLegacyAsync(savedUnitGroup.Value.Id, TenantAlpha, "coord");
        delUnitGroup.IsSuccess.Should().BeTrue();

        var missingOrder = await govService.SaveAttachmentTypeGroupLegacyAsync(
            new SaveAttachmentTypeGroupRequest(null, TenantAlpha, "Operadores", "ACTIVO", 0, "admin"));
        missingOrder.IsSuccess.Should().BeFalse();
        missingOrder.Error.Should().Be("Orden es requerido.");

        var savedAttach = await govService.SaveAttachmentTypeGroupLegacyAsync(
            new SaveAttachmentTypeGroupRequest(null, TenantAlpha, "Operadores", "ACTIVO", 1, "admin"));
        savedAttach.IsSuccess.Should().BeTrue();

        var delAttach = await govService.DeleteAttachmentTypeGroupLegacyAsync(savedAttach.Value!.Id, TenantAlpha, "admin");
        delAttach.IsSuccess.Should().BeTrue();
        delAttach.Value.Should().Be($"El Registro {savedAttach.Value.Id} fue Eliminado !.");
    }

    [Fact]
    public async Task AbcHistorialMedico_ShouldEnforceLegacyValidationsChecklistDetailsAndExactMessages()
    {
        await using var db = CreateDb();
        var service = CreateOccupationalService(db);

        var badTime = await service.SaveMedicalHistoryLegacyAsync(
            new SaveEmployeeMedicalHistoryLegacyRequest(
                null,
                TenantAlpha,
                105,
                "Juan Pérez",
                new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                "25:99",
                "Masculino",
                "Católica",
                "Revisión anual",
                null,
                "medico1"));
        badTime.IsSuccess.Should().BeFalse();
        badTime.Error.Should().Be("Hora Invalida.");

        var badSex = await service.SaveMedicalHistoryLegacyAsync(
            new SaveEmployeeMedicalHistoryLegacyRequest(
                null,
                TenantAlpha,
                105,
                "Juan Pérez",
                new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                "14:30",
                "Otro",
                "Católica",
                null,
                null,
                "medico1"));
        badSex.IsSuccess.Should().BeFalse();
        badSex.Error.Should().Be("Sexo es requerido");

        var saved = await service.SaveMedicalHistoryLegacyAsync(
            new SaveEmployeeMedicalHistoryLegacyRequest(
                null,
                TenantAlpha,
                105,
                "Juan Pérez",
                new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                "14:30",
                "masculino",
                "  católica ",
                "Apto sin observaciones",
                new List<SaveMedicalHistoryDetailItemRequest>
                {
                    new(1, 10, "HEREDOFAMILIARES", "Diabetes", true, "Negado"),
                    new(2, 20, "EXPLORACIÓN", "Agudeza visual", true, "20/20")
                },
                "medico1"));

        saved.IsSuccess.Should().BeTrue();
        var recordId = saved.Value!.MedicalHistory.Id;
        saved.Value.Message.Should().Be($"El registro <b>{recordId}</b> fue actualizado!.");
        saved.Value.MedicalHistory.Religion.Should().Be("CATÓLICA");
        saved.Value.MedicalHistory.Sex.Should().Be("Masculino");
        saved.Value.MedicalHistory.SummaryReportName.Should().Be("QrHistorialMedico.rpt");
        saved.Value.MedicalHistory.PrescriptionReportName.Should().Be("QrHistorialMedicoReceta.rpt");
        saved.Value.MedicalHistory.Details.Should().HaveCount(2);

        var deleted = await service.DeleteMedicalHistoryLegacyAsync(recordId, TenantAlpha, "medico1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be($"El registro {recordId} fue Eliminado!.");
    }
}
