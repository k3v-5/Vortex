using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Features.TireLifecycle.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0160ParityTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static TireLifecycleService CreateTireService(VortexDbContext db, int companyId)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ITireLifecyclePolicy>(It.IsAny<int>()))
            .Returns(new DefaultTireLifecyclePolicy());
        var tenant = new Mock<ITenantContext>();
        tenant.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenant.Setup(t => t.CurrentUser).Returns("TALLER_LLANTAS");
        return new TireLifecycleService(
            db,
            pp.Object,
            tenant.Object,
            NullLogger<TireLifecycleService>.Instance,
            new CreateTireMasterValidator(),
            new MountTireValidator(),
            new UnmountTireValidator(),
            new RecordTireLifecycleInspectionValidator(),
            new CreateRetreadOrderValidator(),
            new Vortex.Application.Features.TireLifecycle.Validators.ReceiveRetreadOrderValidator(),
            new ScrapTireValidator());
    }

    private static PhysicalInspectionService CreatePhysicalService(VortexDbContext db) =>
        new(
            db,
            Mock.Of<ITenantPolicyProvider>(),
            Mock.Of<IValidator<CreatePhysicalInspectionFormatCommand>>(),
            Mock.Of<IValidator<CreatePhysicalMechanicalInspectionCommand>>(),
            Mock.Of<IValidator<CreatePreTripInspectionRecordCommand>>(),
            Mock.Of<IValidator<CreateInspectionDamageEvidenceCommand>>(),
            Mock.Of<IValidator<VerifyTirePressureCommand>>(),
            NullLogger<PhysicalInspectionService>.Instance);

    private static WorkshopExternalServicesService CreateWorkshopService(VortexDbContext db, int companyId)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return new WorkshopExternalServicesService(
            db,
            policyMock.Object,
            tenantMock.Object,
            NullLogger<WorkshopExternalServicesService>.Instance,
            new CreateExternalRepairWorkOrderValidator(),
            new AuthorizeExternalWorkOrderValidator(),
            new CompleteExternalWorkOrderValidator(),
            new CreateShopBayAppointmentValidator(),
            new ConfirmShopBayAppointmentValidator(),
            new ReceiveUnitAtShopBayValidator(),
            new CreatePreventativeScheduleValidator(),
            new CreateMaintenanceTaskStandardValidator(),
            new CreateTaskRequiredSupplyValidator());
    }

    [Fact]
    public async Task InspeccionLlantas_LegacyParity_EnforcesOdometerMovementsConflictsDismountAndDelete()
    {
        using var db = CreateDb("D0160_Llantas");
        db.CompanyParameterSettings.Add(new CompanyParameterSetting
        {
            CompanyId = 1,
            ParameterKey = "NO_PERMITIR_MODIFICAR_ODOMETRO_EN_INSPECCION_DE_LLANTAS",
            ParameterValue = "false",
            ParameterName = "Bloqueo Odometro Llantas"
        });
        db.Units.Add(new Unit(10, "ECO-10", "VIN10", "PLT10", "KENWORTH", 2024, "TRACTOCAMION", 1));
        db.TireMasters.AddRange(
            new TireMaster { Id = 100, CompanyId = 1, EconomicNumber = "LL-100", SerialNumber = "SER-100", Status = "ALMACEN", CurrentTreadDepthMm = 18m },
            new TireMaster { Id = 101, CompanyId = 1, EconomicNumber = "LL-101", SerialNumber = "SER-101", Status = "MONTADA", CurrentUnitId = 10, CurrentUnitEconomicNumber = "ECO-10", CurrentPosition = "2" });
        await db.SaveChangesAsync();

        var svc = CreateTireService(db, 1);

        var catalogs = await svc.GetTireInspectionLegacyCatalogsAsync(1);
        catalogs.IsSuccess.Should().BeTrue();
        catalogs.Value!.OdometerReadOnlyByPolicy.Should().BeTrue();
        catalogs.Value.MovementTypes.Should().BeEquivalentTo(["INSPECCION", "ASIGNACION", "REPARACION", "DISPONIBLE", "DESECHO"]);

        var zeroOdom = await svc.SaveTireInspectionLegacyAsync(1, new SaveTireInspectionLegacyRequest(
            null, 1, 100, 10, "ECO-10", "ASIGNACION", 1, 16m, 110m, 0m, 0m, 0m, null, null, null, 5, "TECNICO 1", null, null, null, "Sin odometro", null, "USR1"), "USR1");
        zeroOdom.IsSuccess.Should().BeFalse();
        zeroOdom.Error.Should().Contain("Odometro esta en 0");

        var occupiedPos = await svc.SaveTireInspectionLegacyAsync(1, new SaveTireInspectionLegacyRequest(
            null, 1, 100, 10, "ECO-10", "ASIGNACION", 2, 16m, 110m, 125000m, 0m, 0m, null, null, null, 5, "TECNICO 1", null, null, null, null, null, "USR1"), "USR1");
        occupiedPos.IsSuccess.Should().BeFalse();
        occupiedPos.Error.Should().Be("Posición asignada a otra llanta. Favor de revisar.");

        var assigned = await svc.SaveTireInspectionLegacyAsync(1, new SaveTireInspectionLegacyRequest(
            null, 1, 100, 10, "ECO-10", "ASIGNACION", 1, 16m, 112m, 125000m, 1000m, 0m, null, null, null, 5, "TECNICO 1", null, null, null, "Montaje pos 1", null, "USR1"), "USR1");
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value!.TireStatus.Should().Be("MONTADA");
        assigned.Value.Message.Should().Be("La inspeccion se realizó correctamente.");

        var repairNoProv = await svc.SaveTireInspectionLegacyAsync(1, new SaveTireInspectionLegacyRequest(
            null, 1, 100, 10, "ECO-10", "REPARACION", 1, 15m, 110m, 126000m, 2000m, 1000m, null, null, null, 5, "TECNICO 1", null, null, null, null, null, "USR1"), "USR1");
        repairNoProv.IsSuccess.Should().BeFalse();
        repairNoProv.Error.Should().Be("Favor de seleccionar un Proveedor.");

        var dismountNoWh = await svc.SaveTireInspectionLegacyAsync(1, new SaveTireInspectionLegacyRequest(
            null, 1, 100, 10, "ECO-10", "DISPONIBLE", 1, 14m, 108m, 128500m, 4500m, 3500m, null, null, null, 5, "TECNICO 1", null, null, null, null, null, "USR1"), "USR1");
        dismountNoWh.IsSuccess.Should().BeFalse();
        dismountNoWh.Error.Should().Be("Favor de seleccionar un Almacén. Favor de Revisar.");

        var dismounted = await svc.SaveTireInspectionLegacyAsync(1, new SaveTireInspectionLegacyRequest(
            null, 1, 100, 10, "ECO-10", "DISPONIBLE", 1, 14m, 108m, 128500m, 4500m, 3500m, null, 3, null, 5, "TECNICO 1", null, null, null, "Retiro", null, "USR1"), "USR1");
        dismounted.IsSuccess.Should().BeTrue();
        dismounted.Value!.TireStatus.Should().Be("ALMACEN");
        dismounted.Value.Message.Should().Be("Se desasigno la llanta correctamente.");

        var snap = await svc.GetTireLastSnapshotLegacyAsync(1, 100);
        snap.IsSuccess.Should().BeTrue();
        snap.Value!.LastUnitOdometerKm.Should().Be(128500m);

        var deleted = await svc.DeleteTireInspectionLegacyAsync(1, assigned.Value.Id, "USR1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("Se ha eliminado la inspeccion con exito");
    }

    [Fact]
    public async Task InspeccionPreviaViaje_LegacyParity_ComputesStatusRegZeroOneTwoAndSoftDeletes()
    {
        using var db = CreateDb("D0160_PreViaje");
        db.PhysicalInspectionFormatActivities.AddRange(
            new PhysicalInspectionFormatActivity { CompanyId = 1, FormatNumber = 3, SequenceOrder = 1, ActivityName = "Nivel de aceite de motor" },
            new PhysicalInspectionFormatActivity { CompanyId = 1, FormatNumber = 3, SequenceOrder = 2, ActivityName = "Presion de llantas" });
        await db.SaveChangesAsync();

        var svc = CreatePhysicalService(db);

        var activities = await svc.GetPreTripFormatActivitiesLegacyAsync(1, 3);
        activities.IsSuccess.Should().BeTrue();
        activities.Value.Should().HaveCount(2);

        var allUnchecked = await svc.SavePreTripInspectionLegacyAsync(1, new SavePreTripInspectionLegacyRequest(
            null, 1, 20, "ECO-20", 30, "OPERADOR UNO", null, 45000, 3, "AMARILLO", "Sin marcar", "USR1",
            [
                new(activities.Value![0].ActivityId, 1, activities.Value[0].ActivityName, false, false, null),
                new(activities.Value[1].ActivityId, 2, activities.Value[1].ActivityName, false, false, null)
            ]), "USR1");
        allUnchecked.IsSuccess.Should().BeTrue();
        allUnchecked.Value!.LegacyStatusReg.Should().Be(0);
        allUnchecked.Value.Message.Should().Be("¡Se agrego correctamente la Inspección!");

        var withNg = await svc.SavePreTripInspectionLegacyAsync(1, new SavePreTripInspectionLegacyRequest(
            allUnchecked.Value.Id, 1, 20, "ECO-20", 30, "OPERADOR UNO", null, 45100, 3, null, "Con fuga", "USR1",
            [
                new(activities.Value[0].ActivityId, 1, activities.Value[0].ActivityName, true, false, "Bien"),
                new(activities.Value[1].ActivityId, 2, activities.Value[1].ActivityName, false, true, "Baja presion")
            ]), "USR1");
        withNg.IsSuccess.Should().BeTrue();
        withNg.Value!.Id.Should().Be(allUnchecked.Value.Id);
        withNg.Value.LegacyStatusReg.Should().Be(2);
        withNg.Value.Detail.RequiresImmediateShopWorkOrder.Should().BeTrue();

        var allOk = await svc.SavePreTripInspectionLegacyAsync(1, new SavePreTripInspectionLegacyRequest(
            allUnchecked.Value.Id, 1, 20, "ECO-20", 30, "OPERADOR UNO", null, 45100, 3, null, "Todo bien", "USR1",
            [
                new(activities.Value[0].ActivityId, 1, activities.Value[0].ActivityName, true, false, "OK"),
                new(activities.Value[1].ActivityId, 2, activities.Value[1].ActivityName, true, false, "OK")
            ]), "USR1");
        allOk.IsSuccess.Should().BeTrue();
        allOk.Value!.LegacyStatusReg.Should().Be(1);
        allOk.Value.Detail.IsApprovedForDispatch.Should().BeTrue();

        var deleted = await svc.DeletePreTripInspectionLegacyAsync(1, allOk.Value.Id, "USR1");
        deleted.IsSuccess.Should().BeTrue();
        deleted.Value.Should().Be("¡Inspección eliminada correctamente!");
    }

    [Fact]
    public async Task InsumosTarea_LegacyParity_SavesUpdatesListsAndCancelsTaskSupplies()
    {
        using var db = CreateDb("D0160_Insumos");
        var task = new MaintenanceTaskStandard
        {
            CompanyId = 1,
            TaskCode = "MTTO-AFIN-01",
            TaskName = "Afinacion Motor Diesel",
            Description = "Cambio de filtros y aceite",
            VehicleSystemCode = "MOTOR_Y_LUBRICACION"
        };
        db.MaintenanceTaskStandards.Add(task);
        await db.SaveChangesAsync();

        var svc = CreateWorkshopService(db, 1);

        var created = await svc.SaveMaintenanceTaskSupplyLegacyAsync(1, new SaveMaintenanceTaskSupplyLegacyRequest(
            null, 1, task.Id, 501, "FIL-501", "Filtro Combustible Primario", 1, 4, "PIEZA", 2m, true, "TALLER"), "TALLER");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Message.Should().Be("Articulo Filtro Combustible Primario Guardado");

        var updated = await svc.SaveMaintenanceTaskSupplyLegacyAsync(1, new SaveMaintenanceTaskSupplyLegacyRequest(
            created.Value.Id, 1, task.Id, 501, "FIL-501", "Filtro Combustible Primario", 1, 4, "PIEZA", 4m, true, "TALLER"), "TALLER");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.Id.Should().Be(created.Value.Id);
        updated.Value.Detail.Quantity.Should().Be(4m);

        var header = await svc.GetMaintenanceTaskSupplyHeaderLegacyAsync(1, task.Id);
        header.IsSuccess.Should().BeTrue();
        header.Value!.Supplies.Should().ContainSingle(s => s.Quantity == 4m);

        var canceled = await svc.CancelMaintenanceTaskSupplyLegacyAsync(1, created.Value.Id, "TALLER");
        canceled.IsSuccess.Should().BeTrue();
        canceled.Value.Should().Be($"El registro <b>{created.Value.Id}</b> fue Cancelado!.");

        var afterCancel = await svc.ListMaintenanceTaskSuppliesLegacyAsync(1, task.Id);
        afterCancel.IsSuccess.Should().BeTrue();
        afterCancel.Value.Should().BeEmpty();
    }
}
