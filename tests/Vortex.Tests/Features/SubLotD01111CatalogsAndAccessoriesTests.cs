using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01111CatalogsAndAccessoriesTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string prefix, int companyId = CompanyOne)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options, tenantMock.Object);
    }

    [Fact]
    public async Task L548_AbcUnidadAccesorios_ShouldEnforceEqualFlatbedsCapsAndWorkflowTransitions()
    {
        await using var db = CreateDb("D01111_Accesorios");
        var svc = new FleetUnitOperationsLegacyService(db);

        var unit = new Unit
        {
            CompanyId = CompanyOne,
            EconomicNumber = "TR-548",
            Vin = "VIN548TRUCK001",
            Plate = "54-AA-8A",
            Brand = "KENWORTH",
            ModelYear = 2024,
            UnitType = "TRACTOCAMION",
            Status = "DISPONIBLE"
        };
        db.Units.Add(unit);
        await db.SaveChangesAsync();

        var equalFlatbeds = await svc.SaveUnitAccessoryAssignmentAsync(
            new SaveUnitAccessoryAssignmentRequest(
                0, CompanyOne, null, unit.Id, null, 10, 20, null,
                DateTime.UtcNow, "PRESTAMO", Flatbed1Id: 300, Flatbed2Id: 300),
            "ACC_USER");
        equalFlatbeds.IsSuccess.Should().BeFalse();
        equalFlatbeds.Error.Should().Be("Plana 1 y 2 no pueden ser iguales");

        var saved = await svc.SaveUnitAccessoryAssignmentAsync(
            new SaveUnitAccessoryAssignmentRequest(
                0, CompanyOne, BitacoraId: 9001, UnitId: unit.Id, DollyId: 400, ResponsibleId: 10,
                OperatorId: 20, DistributorDestinationId: 50, SurveyDateUtc: DateTime.UtcNow,
                LoanExitType: "asignacion", Flatbed1Id: 301, Flatbed2Id: 302,
                Items:
                [
                    new SaveUnitAccessoryItemInput(0, 701, "LIN-01", "Linga Acero", 1, 2, 1, 0, 0)
                ]),
            "ACC_USER");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.IsBitacoraMode.Should().BeTrue();
        saved.Value.OperatorId.Should().BeNull();
        saved.Value.Status.Should().Be("ACTIVO");
        saved.Value.CanEditOrDelete.Should().BeTrue();
        saved.Value.CanPrintReceipt.Should().BeFalse();

        int itemId = saved.Value.Items.Single().Id;

        var prematureReview = await svc.ProcessUnitAccessoryStageAsync(
            new ProcessUnitAccessoryStageRequest(
                saved.Value.Id, CompanyOne, "GuardaRevision",
                [new SaveUnitAccessoryItemInput(itemId, 701, "LIN-01", "Linga Acero", 1, 2, 1, 0, 0)]),
            "ACC_USER");
        prematureReview.IsSuccess.Should().BeFalse();
        prematureReview.ErrorCode.Should().Be("CONFLICT");
        prematureReview.Error.Should().Be("estatus no valido");

        var firstAssign = await svc.ProcessUnitAccessoryStageAsync(
            new ProcessUnitAccessoryStageRequest(
                saved.Value.Id, CompanyOne, "GuardaPrimerAsignacion",
                [new SaveUnitAccessoryItemInput(itemId, 701, "LIN-01", "Linga Acero", 1, 2, 1, 0, 0)]),
            "ACC_USER");
        firstAssign.IsSuccess.Should().BeTrue();
        firstAssign.Value!.Status.Should().Be("En Revision");
        firstAssign.Value.CanEditOrDelete.Should().BeFalse();
        firstAssign.Value.CanRegisterReview.Should().BeTrue();
        firstAssign.Value.Items.Single().OriginalRequestedTotal.Should().Be(3);

        var blockedDelete = await svc.DeleteUnitAccessoryAssignmentAsync(CompanyOne, saved.Value.Id, "ACC_USER");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.ErrorCode.Should().Be("CONFLICT");

        var overLoan = await svc.ProcessUnitAccessoryStageAsync(
            new ProcessUnitAccessoryStageRequest(
                saved.Value.Id, CompanyOne, "GuardaRevision",
                [new SaveUnitAccessoryItemInput(itemId, 701, "LIN-01", "Linga Acero", 1, 5, 1, 0, 0)]),
            "ACC_USER");
        overLoan.IsSuccess.Should().BeFalse();
        overLoan.Error.Should().Be("no se puede colocar mas producto del prestamo de la primera asigancion.");

        var toReturn = await svc.ProcessUnitAccessoryStageAsync(
            new ProcessUnitAccessoryStageRequest(
                saved.Value.Id, CompanyOne, "GuardaRevision",
                [new SaveUnitAccessoryItemInput(itemId, 701, "LIN-01", "Linga Acero", 1, 2, 1, 0, 0)],
                AdvanceToReturnStage: true),
            "ACC_USER");
        toReturn.IsSuccess.Should().BeTrue();
        toReturn.Value!.Status.Should().Be("Devolucion Prestamo");
        toReturn.Value.CanRegisterReturn.Should().BeTrue();

        var partialReturn = await svc.ProcessUnitAccessoryStageAsync(
            new ProcessUnitAccessoryStageRequest(
                saved.Value.Id, CompanyOne, "DevolucionMercancia",
                [new SaveUnitAccessoryItemInput(itemId, 701, "LIN-01", "Linga Acero", 1, 1, 1, 0, 0)]),
            "ACC_USER");
        partialReturn.Value!.Status.Should().Be("Devolucion Prestamo");

        var fullReturn = await svc.ProcessUnitAccessoryStageAsync(
            new ProcessUnitAccessoryStageRequest(
                saved.Value.Id, CompanyOne, "DevolucionMercancia",
                [new SaveUnitAccessoryItemInput(itemId, 701, "LIN-01", "Linga Acero", 1, 2, 1, 0, 0)]),
            "ACC_USER");
        fullReturn.Value!.Status.Should().Be("Prestamo Cerrado");
        fullReturn.Value.CanPrintReceipt.Should().BeTrue();

        var history = await svc.GetUnitAccessoryHistoryAsync(CompanyOne, saved.Value.Id);
        history.Value!.Should().HaveCount(4);
    }

    [Fact]
    public async Task L551_AbcUnidadesDeMedida_ShouldProtectGlobalCatalogAndEnforceTenantDuplicates()
    {
        await using var db = CreateDb("D01111_Medida");
        var svc = new FleetUnitOperationsLegacyService(db);

        var globalSaved = await svc.SaveLegacyMeasurementUnitAsync(
            new SaveLegacyMeasurementUnitRequest(0, CompanyOne, "kgm", "kilogramo", CreateAsGlobalCatalog: true),
            "ADMIN");
        globalSaved.IsSuccess.Should().BeTrue();
        globalSaved.Value!.CompanyId.Should().BeNull();
        globalSaved.Value.IsGlobalCatalog.Should().BeTrue();
        globalSaved.Value.IsReadOnly.Should().BeTrue();
        globalSaved.Value.Code.Should().Be("KGM");
        globalSaved.Value.Description.Should().Be("KILOGRAMO");

        var editGlobal = await svc.SaveLegacyMeasurementUnitAsync(
            new SaveLegacyMeasurementUnitRequest(globalSaved.Value.Id, CompanyOne, "KGM", "EDIT"),
            "ADMIN");
        editGlobal.IsSuccess.Should().BeFalse();
        editGlobal.ErrorCode.Should().Be("CONFLICT");
        editGlobal.Error.Should().Be("No puede editar ni eliminar ni duplcar este registro.");

        var delGlobal = await svc.DeleteLegacyMeasurementUnitAsync(CompanyOne, globalSaved.Value.Id, "ADMIN");
        delGlobal.IsSuccess.Should().BeFalse();
        delGlobal.ErrorCode.Should().Be("CONFLICT");

        var dupGlobalCode = await svc.SaveLegacyMeasurementUnitAsync(
            new SaveLegacyMeasurementUnitRequest(0, CompanyOne, "KGM", "OTRO"),
            "USER1");
        dupGlobalCode.IsSuccess.Should().BeFalse();
        dupGlobalCode.Error.Should().Be("Este codigo ya está registrado en el catálogo general.");

        var privateCreated = await svc.SaveLegacyMeasurementUnitAsync(
            new SaveLegacyMeasurementUnitRequest(0, CompanyOne, "tar", "tarima"),
            "USER1");
        privateCreated.IsSuccess.Should().BeTrue();
        privateCreated.Value!.IsReadOnly.Should().BeFalse();

        var dupPrivate = await svc.SaveLegacyMeasurementUnitAsync(
            new SaveLegacyMeasurementUnitRequest(0, CompanyOne, "TAR", "DUPLICADO"),
            "USER1");
        dupPrivate.IsSuccess.Should().BeFalse();
        dupPrivate.Error.Should().Be("Este codigo ya está registrado en el catálogo.");

        var otherCompanyList = await svc.ListLegacyMeasurementUnitsAsync(CompanyTwo);
        otherCompanyList.Value!.Select(x => x.Code).Should().Contain("KGM");
        otherCompanyList.Value.Select(x => x.Code).Should().NotContain("TAR");

        var crossTenantDelete = await svc.DeleteLegacyMeasurementUnitAsync(CompanyTwo, privateCreated.Value.Id, "USER2");
        crossTenantDelete.ErrorCode.Should().Be("NOT_FOUND");

        var ownDelete = await svc.DeleteLegacyMeasurementUnitAsync(CompanyOne, privateCreated.Value.Id, "USER1");
        ownDelete.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L552_AbcUnidadesExtranjeras_ShouldValidateRequiredFieldsDuplicatesAndOriginFilter()
    {
        await using var db = CreateDb("D01111_Extranjeras");
        var svc = new FleetUnitOperationsLegacyService(db);

        var invalid = await svc.SaveForeignUnitLegacyAsync(
            new SaveForeignUnitLegacyRequest(0, CompanyOne, null, "EXT-01", 1, "WABASH", "DURaplate", "2023",
                "VINEXT01", "TX-99", "0", "SECA", "53", 0m, "TX", 1, "USA CARRIERS", "C2R2"),
            "USER");
        invalid.IsSuccess.Should().BeFalse();
        invalid.Error.Should().Be("Favor de llenar todos los campos requeridos");

        var saved = await svc.SaveForeignUnitLegacyAsync(
            new SaveForeignUnitLegacyRequest(0, CompanyOne, null, "EXT-552", 1, "WABASH", "DURAPLATE", "2024",
                "VINEXT552", "TX-552", "CAJA SECA", "53 PIES", "53", 120.5m, "TEXAS", 11, "NORTH LINE INC",
                "C2R2", "DOT-8899", "MC-1122"),
            "USER");
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.AssetType.Should().Be("REMOLQUE");

        var duplicateVin = await svc.SaveForeignUnitLegacyAsync(
            new SaveForeignUnitLegacyRequest(0, CompanyOne, null, "EXT-553", 1, "WABASH", "DURAPLATE", "2024",
                "vinext552", "TX-553", "CAJA SECA", "53 PIES", "53", 10m, "TEXAS", 11, "NORTH LINE INC", "C2R2"),
            "USER");
        duplicateVin.IsSuccess.Should().BeFalse();
        duplicateVin.ErrorCode.Should().Be("CONFLICT");

        var filtered = await svc.ListForeignUnitsLegacyAsync(CompanyOne, origin: "TEXAS", filter: "NORTH LINE");
        filtered.Value!.Should().ContainSingle(x => x.Id == saved.Value.Id);

        var deleted = await svc.DeleteForeignUnitLegacyAsync(CompanyOne, saved.Value.Id, "USER");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("El registro fue Eliminado correctamente");

        var deleteMissing = await svc.DeleteForeignUnitLegacyAsync(CompanyOne, saved.Value.Id, "USER");
        deleteMissing.ErrorCode.Should().Be("NOT_FOUND");
        deleteMissing.Error.Should().Be("Para eliminar seleccione un registro");
    }

    [Fact]
    public async Task L553_AbcUnidadesGpsExterno_ShouldValidateEmptyDuplicateIdAndSatellitePicker()
    {
        await using var db = CreateDb("D01111_GpsExt");
        var svc = new FleetUnitOperationsLegacyService(db);

        var u1 = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-553A", Vin = "VIN553A", Plate = "P553A", Brand = "KW", ModelYear = 2024, UnitType = "TRACTOCAMION", Status = "DISPONIBLE" };
        var u2 = new Unit { CompanyId = CompanyOne, EconomicNumber = "TR-553B", Vin = "VIN553B", Plate = "P553B", Brand = "KW", ModelYear = 2024, UnitType = "TRACTOCAMION", Status = "DISPONIBLE" };
        db.Units.AddRange(u1, u2);
        db.GpsExternalDeviceHardwares.Add(new GpsExternalDeviceHardware
        {
            CompanyId = CompanyOne,
            UnitId = u1.Id,
            UnitEconomicNumber = "TR-553A",
            ProviderName = "OMNITRACS",
            SerialNumber = "OMNI-0099",
            Imei = "864200011223344"
        });
        await db.SaveChangesAsync();

        var emptyGps = await svc.SaveUnitExternalGpsLinkAsync(
            new SaveUnitExternalGpsLinkRequest(CompanyOne, u1.Id, "   "),
            "USER");
        emptyGps.IsSuccess.Should().BeFalse();
        emptyGps.Error.Should().Be("El campo ID GPS Externo no puede estar vacío.");

        var assigned = await svc.SaveUnitExternalGpsLinkAsync(
            new SaveUnitExternalGpsLinkRequest(CompanyOne, u1.Id, "COPILOT-8801"),
            "GPS_ADMIN");
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value!.ExternalCopilotGpsId.Should().Be("COPILOT-8801");

        var duplicateOnU2 = await svc.SaveUnitExternalGpsLinkAsync(
            new SaveUnitExternalGpsLinkRequest(CompanyOne, u2.Id, "COPILOT-8801"),
            "GPS_ADMIN");
        duplicateOnU2.IsSuccess.Should().BeFalse();
        duplicateOnU2.ErrorCode.Should().Be("CONFLICT");

        var picked = await svc.PickExternalGpsSatellitesAsync(CompanyOne, alias: "OMNI-0099");
        picked.IsSuccess.Should().BeTrue();
        picked.Value!.Should().ContainSingle(x => x.Provider == "OMNITRACS");
    }
}
