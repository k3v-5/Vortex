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
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0172ParityTests
{
    private static VortexDbContext CreateDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static BorderCrossingService CreateBorderCrossingService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new BorderCrossingService(db, pp.Object);
    }

    private static FleetPreventiveMaintenanceService CreatePreventiveService(VortexDbContext db)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        return new FleetPreventiveMaintenanceService(db, pp.Object);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = 1)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("ADMIN");

        return new WorkshopService(
            db,
            pp.Object,
            tenantMock.Object,
            new Mock<IValidator<CreateMaintenanceRoutinePlanRequest>>().Object,
            new Mock<IValidator<CreateWorkshopStandardTaskRequest>>().Object,
            new Mock<IValidator<CreateWorkshopAppointmentRequest>>().Object,
            new Mock<IValidator<CreateExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<AuthorizeExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<StartWorkshopTaskTimeLogRequest>>().Object);
    }

    [Fact]
    public async Task AbcMovimientoTransfer_ValidatesRequiredAndOwnTractorVsTransfer_ComputesPrintAndDeletes()
    {
        using var db = CreateDb("D0172_TransferMovement_Tests");
        var service = CreateBorderCrossingService(db);

        // 1. Missing required fields
        var reqMissing = new SaveDrayageTransferMovementLegacyDto(
            0, 1, "USR1", "Solicitante", "0", default, 10, 30, null, null, null, "CARGADA", "MXN",
            0, null, 0, null, null, null, null, null, null, 0m, false, null, null, null, false, null, null);
        var resMissing = await service.SaveDrayageTransferMovementLegacyAsync(reqMissing);
        resMissing.IsSuccess.Should().BeFalse();
        resMissing.Error.Should().StartWith("Debe capturar los siguientes campos obligatorios: <br>");
        resMissing.Error.Should().Contain("- Tipo de Movimiento <br>");
        resMissing.Error.Should().Contain("- Origen<br>");
        resMissing.Error.Should().Contain("- Destino<br>");

        // 2. EsPropio = true without tractor
        var reqNoTractor = new SaveDrayageTransferMovementLegacyDto(
            0, 1, "USR1", "Solicitante", "CRUCE", DateTime.UtcNow, 10, 30, 5, "REM-05", "PROPIA", "VACIA", "MXN",
            10, "Patio MX", 20, "Patio USA", null, null, null, null, null, 1500m, true, 0, null, "Op", false, "Obs", null);
        var resNoTractor = await service.SaveDrayageTransferMovementLegacyAsync(reqNoTractor);
        resNoTractor.IsSuccess.Should().BeFalse();
        resNoTractor.Error.Should().Be("Favor de seleccionar un tracto.");

        // 3. EsPropio = false without transfer provider
        var reqNoTransfer = reqNoTractor with { EsPropio = false, IdProveedorTransfer = 0 };
        var resNoTransfer = await service.SaveDrayageTransferMovementLegacyAsync(reqNoTransfer);
        resNoTransfer.IsSuccess.Should().BeFalse();
        resNoTransfer.Error.Should().Be("Favor de seleccionar un transfer.");

        // 4. Valid save (VACIA without order => PuedeImprimir == true)
        var reqValidVacia = reqNoTransfer with { IdProveedorTransfer = 99, ProveedorTransfer = "Transfer SA" };
        var resValid = await service.SaveDrayageTransferMovementLegacyAsync(reqValidVacia);
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.Message.Should().Be("Registro guardado");
        resValid.Value.PuedeImprimir.Should().BeTrue();

        // 5. Valid save (CARGADA without order => PuedeImprimir == false)
        var reqCargadaNoOrder = reqValidVacia with { TipoCarga = "CARGADA", IdPedido = null };
        var resCargada = await service.SaveDrayageTransferMovementLegacyAsync(reqCargadaNoOrder);
        resCargada.IsSuccess.Should().BeTrue();
        resCargada.Value!.PuedeImprimir.Should().BeFalse();

        // 6. Soft delete & tenant isolation
        var resOtherTenant = await service.GetDrayageTransferMovementByIdLegacyAsync(2, resValid.Value.Id);
        resOtherTenant.IsSuccess.Should().BeFalse();

        var resDelete = await service.DeleteDrayageTransferMovementLegacyAsync(1, resValid.Value.Id, "USR1");
        resDelete.IsSuccess.Should().BeTrue();

        var resAfterDelete = await service.GetDrayageTransferMovementByIdLegacyAsync(1, resValid.Value.Id);
        resAfterDelete.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task AbcMovimientoTransferTramo_TracksCheckpointsUpdatesParentStatusAndTrailer()
    {
        using var db = CreateDb("D0172_TransferTramo_Tests");
        var service = CreateBorderCrossingService(db);

        var createMove = await service.SaveDrayageTransferMovementLegacyAsync(new SaveDrayageTransferMovementLegacyDto(
            0, 1, "OP1", "Coord", "IMPORTACION", DateTime.UtcNow, 8, 15, 10, "R-10", "PROPIA", "CARGADA", "USD",
            1, "Laredo", 2, "Nuevo Laredo", 500, 12, "Cliente X", 33, "Transfer Border", 220m, false, null, null, "Carlos", false, "Nota", null));
        var moveId = createMove.Value!.Id;

        var seg1 = await service.SaveDrayageTransferSegmentLegacyAsync(new SaveDrayageTransferSegmentLegacyDto(
            0, 1, "OP1", moveId, "confirmado", DateTime.UtcNow, 1, 10, 10, "Confirmado por aduana"));
        seg1.IsSuccess.Should().BeTrue();

        var seg2 = await service.SaveDrayageTransferSegmentLegacyAsync(new SaveDrayageTransferSegmentLegacyDto(
            0, 1, "OP1", moveId, "inicio", DateTime.UtcNow.AddMinutes(5), 1, 10, 10, "Salida patio"));
        seg2.IsSuccess.Should().BeTrue();

        var seg3 = await service.SaveDrayageTransferSegmentLegacyAsync(new SaveDrayageTransferSegmentLegacyDto(
            0, 1, "OP1", moveId, "fin", DateTime.UtcNow.AddMinutes(30), 1, 10, 10, "Arribo bodega"));
        seg3.IsSuccess.Should().BeTrue();

        var parentAfterFin = await service.GetDrayageTransferMovementByIdLegacyAsync(1, moveId);
        parentAfterFin.Value!.Estatus.Should().Be("COMPLETADO");

        var trailerUpdate = await service.UpdateDrayageTransferTrailerLegacyAsync(
            new UpdateDrayageTransferTrailerLegacyDto(1, "OP1", moveId, 777));
        trailerUpdate.IsSuccess.Should().BeTrue();
        trailerUpdate.Value.Should().Be("Se actualizó el remolque correctamente.");

        var parentUpdatedTrailer = await service.GetDrayageTransferMovementByIdLegacyAsync(1, moveId);
        parentUpdatedTrailer.Value!.IdRemolque.Should().Be(777);

        var delSeg = await service.DeleteDrayageTransferSegmentLegacyAsync(1, seg2.Value!.Id, "OP1");
        delSeg.IsSuccess.Should().BeTrue();

        var remaining = await service.GetDrayageTransferSegmentsLegacyAsync(1, moveId);
        remaining.Value.Should().HaveCount(2);
    }

    [Fact]
    public async Task AbcMttoPreventivo_SavesHeaderAndDetailsAndCascadesSoftDelete()
    {
        using var db = CreateDb("D0172_MttoPreventivo_Tests");
        var service = CreatePreventiveService(db);

        var saveHeader = await service.SavePreventiveMaintenanceHeaderLegacyAsync(
            new SavePreventiveMaintenanceHeaderLegacyDto(0, 1, "MECH1", "Servicio Mayor 30K", 30000, 28000, 29500, "Cada 30 mil km"));
        saveHeader.IsSuccess.Should().BeTrue();
        saveHeader.Value!.Message.Should().Be("Guardado Correctamente");
        var headerId = saveHeader.Value.Id;

        var d1 = await service.AddPreventiveMaintenanceDetailLegacyAsync(
            new SavePreventiveMaintenanceDetailLegacyDto(headerId, 101, "Cambio de aceite", 1, "MECH1"));
        var d2 = await service.AddPreventiveMaintenanceDetailLegacyAsync(
            new SavePreventiveMaintenanceDetailLegacyDto(headerId, 102, "Revisión frenos", 1, "MECH1"));
        d1.IsSuccess.Should().BeTrue();
        d2.IsSuccess.Should().BeTrue();

        var delDetail1 = await service.DeletePreventiveMaintenanceDetailLegacyAsync(1, d1.Value!.Id, "MECH1");
        delDetail1.IsSuccess.Should().BeTrue();
        delDetail1.Value.Should().Be("El Detalle fue Eliminado!.");

        var fetched = await service.GetPreventiveMaintenanceHeaderByIdLegacyAsync(1, headerId);
        fetched.IsSuccess.Should().BeTrue();
        fetched.Value!.Detalles.Should().HaveCount(1);

        var delHeader = await service.DeletePreventiveMaintenanceHeaderLegacyAsync(1, headerId, "MECH1");
        delHeader.IsSuccess.Should().BeTrue();
        delHeader.Value.Should().Be("Eliminado Correctamente");

        var activeDetailsLeft = await db.PreventiveMaintenanceDetailLegacyRecords
            .CountAsync(x => x.IdPreventivo == headerId && !x.IsDeleted);
        activeDetailsLeft.Should().Be(0);
    }

    [Fact]
    public async Task AbcMttoSistema_EnforcesValidaRegistroForGlobalOrCrossTenantRecords()
    {
        using var db = CreateDb("D0172_MttoSistema_Tests");
        var service = CreateWorkshopService(db, companyId: 1);

        var saveOwn = await service.SaveWorkshopMechanicalSystemLegacyAsync(
            new SaveWorkshopMechanicalSystemLegacyDto(0, 1, "ADMIN", "Sistema Neumático", "Frenos de aire"));
        saveOwn.IsSuccess.Should().BeTrue();
        saveOwn.Value!.Message.Should().Be($"El registro <b>{saveOwn.Value.Id}</b> fue Agregado!.");

        // Global system record (idEmpresa IS NULL in legacy) cannot be edited or deleted
        db.WorkshopMechanicalSystemLegacyRecords.Add(new WorkshopMechanicalSystemLegacyRecord
        {
            Id = 500,
            Nombre = "Motor Global",
            Descripcion = "Catálogo corporativo",
            IsGlobalSystemRecord = true,
            CompanyId = 1,
            CreatedBy = "SYSTEM"
        });
        // Cross-tenant record cannot be edited or deleted
        db.WorkshopMechanicalSystemLegacyRecords.Add(new WorkshopMechanicalSystemLegacyRecord
        {
            Id = 501,
            Nombre = "Sistema Empresa 2",
            IsGlobalSystemRecord = false,
            CompanyId = 2,
            CreatedBy = "OTHER"
        });
        await db.SaveChangesAsync();

        var editGlobal = await service.SaveWorkshopMechanicalSystemLegacyAsync(
            new SaveWorkshopMechanicalSystemLegacyDto(500, 1, "ADMIN", "Alterado", "Desc"));
        editGlobal.IsSuccess.Should().BeFalse();
        editGlobal.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        var delOtherTenant = await service.DeleteWorkshopMechanicalSystemLegacyAsync(1, 501, "ADMIN");
        delOtherTenant.IsSuccess.Should().BeFalse();
        delOtherTenant.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro");

        var delOwn = await service.DeleteWorkshopMechanicalSystemLegacyAsync(1, saveOwn.Value.Id, "ADMIN");
        delOwn.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AbcMttoTarea_SavesQueriesAndDeletesTask()
    {
        using var db = CreateDb("D0172_MttoTarea_Tests");
        var service = CreateWorkshopService(db, companyId: 1);

        var saveTask = await service.SaveWorkshopMaintenanceTaskLegacyAsync(
            new SaveWorkshopMaintenanceTaskLegacyDto(0, 1, "SUP", "Ajuste Balatas", "Calibración general", "ACTIVO", 2, true, 10, 1, 45));
        saveTask.IsSuccess.Should().BeTrue();
        saveTask.Value!.Message.Should().Be($"El registro {saveTask.Value.Id} fue Agregado!.");

        var getTask = await service.GetWorkshopMaintenanceTaskByIdLegacyAsync(1, saveTask.Value.Id);
        getTask.IsSuccess.Should().BeTrue();
        getTask.Value!.AnexarAOrdenMtto.Should().BeTrue();
        getTask.Value.HorasEstandar.Should().Be(1);
        getTask.Value.MinutosEstandar.Should().Be(45);

        var delTask = await service.DeleteWorkshopMaintenanceTaskLegacyAsync(1, saveTask.Value.Id, "SUP");
        delTask.IsSuccess.Should().BeTrue();
        delTask.Value.Should().Be("Tarea Eliminada Correctamente.");

        var getAfterDel = await service.GetWorkshopMaintenanceTaskByIdLegacyAsync(1, saveTask.Value.Id);
        getAfterDel.IsSuccess.Should().BeFalse();
    }
}
