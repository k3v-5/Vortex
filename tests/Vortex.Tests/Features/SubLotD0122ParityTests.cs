using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Application.Features.AdvancedInventory.Validators;
using Vortex.Application.Features.SystemAdministration.Dtos;
using Vortex.Application.Features.SystemAdministration.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0122ParityTests
{
    private VortexDbContext CreateDbContext(string name)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(options);
    }

    private SystemAdministrationService CreateSysAdminService(VortexDbContext db)
    {
        var provider = new Mock<ITenantPolicyProvider>();
        provider.Setup(p => p.GetPolicy<ISystemAdministrationPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSystemAdministrationPolicy());
        return new SystemAdministrationService(db, provider.Object);
    }

    private EmployeeTrainingService CreateTrainingService(VortexDbContext db)
    {
        var provider = new Mock<ITenantPolicyProvider>();
        provider.Setup(p => p.GetPolicy<ITrainingPolicy>(It.IsAny<int>()))
            .Returns(new DefaultTrainingPolicy());
        return new EmployeeTrainingService(db, provider.Object, NullLogger<EmployeeTrainingService>.Instance);
    }

    private AdvancedInventoryService CreateInventoryService(VortexDbContext db)
    {
        var provider = new Mock<ITenantPolicyProvider>();
        provider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(It.IsAny<int>()))
            .Returns(new AdvancedInventoryDefaultPolicy());
        return new AdvancedInventoryService(db, provider.Object, NullLogger<AdvancedInventoryService>.Instance);
    }

    [Fact]
    public async Task AbcCapacitacionModulos_SearchesHierarchyFilters_AndExpandsParentWithoutDuplicates()
    {
        using var db = CreateDbContext(nameof(AbcCapacitacionModulos_SearchesHierarchyFilters_AndExpandsParentWithoutDuplicates));
        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "CAP-OP-01",
            CourseName = "Capacitación ERP Operaciones",
            ScheduledStartDateUtc = DateTime.UtcNow,
            ScheduledEndDateUtc = DateTime.UtcNow.AddDays(5)
        };
        db.TrainingCourses.Add(course);

        var abuelo = new SystemModuleHierarchyItem { CompanyId = 1, ModuleCode = "ROOT_OP", DisplayName = "Operación ERP", ParentModuleId = null, ImplementationStatus = "ACTIVO", DisplayOrder = 1 };
        db.SystemModuleHierarchyItems.Add(abuelo);
        await db.SaveChangesAsync();

        var padreTrafico = new SystemModuleHierarchyItem { CompanyId = 1, ModuleCode = "MOD_TRF", DisplayName = "Tráfico", ParentModuleId = abuelo.Id, ImplementationStatus = "ACTIVO", DisplayOrder = 2 };
        var padreDiesel = new SystemModuleHierarchyItem { CompanyId = 1, ModuleCode = "MOD_DSL", DisplayName = "Combustible", ParentModuleId = abuelo.Id, ImplementationStatus = "ACTIVO", DisplayOrder = 3 };
        db.SystemModuleHierarchyItems.AddRange(padreTrafico, padreDiesel);
        await db.SaveChangesAsync();

        var optDespacho = new SystemModuleHierarchyItem { CompanyId = 1, ModuleCode = "OPT_DSP", DisplayName = "Despacho Viajes", NavigationPath = "abcOrdenAsignacion.aspx", ParentModuleId = padreTrafico.Id, GrandparentModuleId = abuelo.Id, ImplementationStatus = "ACTIVO", DisplayOrder = 4 };
        var optInactiva = new SystemModuleHierarchyItem { CompanyId = 1, ModuleCode = "OPT_INA", DisplayName = "Pantalla Antigua", NavigationPath = "old.aspx", ParentModuleId = padreTrafico.Id, ImplementationStatus = "INACTIVO", DisplayOrder = 5 };
        var optCargaDiesel = new SystemModuleHierarchyItem { CompanyId = 1, ModuleCode = "OPT_DSL", DisplayName = "Carga Diesel", NavigationPath = "abcCargaDiesel.aspx", ParentModuleId = padreDiesel.Id, GrandparentModuleId = abuelo.Id, ImplementationStatus = "ACTIVO", DisplayOrder = 6 };
        db.SystemModuleHierarchyItems.AddRange(optDespacho, optInactiva, optCargaDiesel);
        await db.SaveChangesAsync();

        var sysAdmin = CreateSysAdminService(db);

        var search = await sysAdmin.SearchTrainingModuleUniverseAsync(new ModuleHierarchySearchFilterRequest(
            CompanyId: 1, GrandparentFilter: "Operación", ParentFilter: "Tráfico", OptionNameFilter: "abcOrdenAsignacion",
            PageIndex: 1, PageSize: 10, TrainingCourseId: course.Id));

        search.TotalCount.Should().Be(1);
        search.Items.Should().ContainSingle(i => i.SystemModuleId == optDespacho.Id && i.ParentName == "Tráfico" && i.GrandparentName == "Operación ERP");

        var attachParentRes = await sysAdmin.AttachModulesToTrainingAsync(new AttachTrainingModulesRequest(
            CompanyId: 1,
            TrainingCourseId: course.Id,
            SelectedModuleIds: new List<int> { abuelo.Id, abuelo.Id, optCargaDiesel.Id },
            RequestedBy: "coord.cap"));

        attachParentRes.IsSuccess.Should().BeTrue();
        attachParentRes.Value.AttachedCount.Should().Be(3); // padreTrafico, padreDiesel, optCargaDiesel (children of root + leaf)
        attachParentRes.Value.AttachedItems.Select(x => x.SystemModuleId).Should().Contain(new[] { padreTrafico.Id, padreDiesel.Id, optCargaDiesel.Id });

        var reattachDupRes = await sysAdmin.AttachModulesToTrainingAsync(new AttachTrainingModulesRequest(
            CompanyId: 1,
            TrainingCourseId: course.Id,
            SelectedModuleIds: new List<int> { optCargaDiesel.Id },
            RequestedBy: "coord.cap"));

        reattachDupRes.IsSuccess.Should().BeTrue();
        reattachDupRes.Value.AttachedCount.Should().Be(0);
        reattachDupRes.Value.SkippedDuplicatesCount.Should().Be(1);

        var assigned = await sysAdmin.GetTrainingCourseModulesAsync(1, course.Id);
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value.Should().HaveCount(3);

        var validator = new AttachTrainingModulesRequestValidator();
        (await validator.ValidateAsync(new AttachTrainingModulesRequest(1, 0, new List<int>(), "u"))).IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task AbcCapacitacionTrabajador_EnforcesMandatoryAndOneYearDateWindow_AndPersistsRemoval()
    {
        using var db = CreateDbContext(nameof(AbcCapacitacionTrabajador_EnforcesMandatoryAndOneYearDateWindow_AndPersistsRemoval));
        var course = new TrainingCourse
        {
            CompanyId = 1,
            CourseCode = "OP-SEG-02",
            CourseName = "Manejo Defensivo Tractocamión",
            ScheduledStartDateUtc = DateTime.UtcNow,
            ScheduledEndDateUtc = DateTime.UtcNow.AddDays(3)
        };
        var worker = new Employee(
            0, 1, "OP-778", "Carlos", null, "Mendoza", null,
            "MEMC900101XXX", "MEMC900101HDFR01", "OPERADOR", "c.mendoza@vortex.local", "5550001122");
        db.TrainingCourses.Add(course);
        db.Employees.Add(worker);
        await db.SaveChangesAsync();

        var service = CreateTrainingService(db);
        var validator = new RegisterOperatorTrainingRequestValidator();

        var noWorkerRes = await service.RegisterOperatorTrainingAsync(new RegisterOperatorTrainingRequest(course.Id, 0, DateTime.UtcNow.Date, "Obs", 1, "admin"));
        noWorkerRes.IsSuccess.Should().BeFalse();
        noWorkerRes.Error.Should().Be("Debe seleccionar un Trabajador");

        var noDateRes = await service.RegisterOperatorTrainingAsync(new RegisterOperatorTrainingRequest(course.Id, worker.Id, null, "Obs", 1, "admin"));
        noDateRes.IsSuccess.Should().BeFalse();
        noDateRes.Error.Should().Be("Debe seleccionar la Fecha de Inicio");

        var tooOldDate = DateTime.UtcNow.Date.AddYears(-1).AddDays(-1);
        var badOldRes = await service.RegisterOperatorTrainingAsync(new RegisterOperatorTrainingRequest(course.Id, worker.Id, tooOldDate, "Obs", 1, "admin"));
        badOldRes.IsSuccess.Should().BeFalse();
        badOldRes.Error.Should().Be("La Fecha es incorrecta");

        var tooFutureDate = DateTime.UtcNow.Date.AddYears(1).AddDays(1);
        var badFutureVal = await validator.ValidateAsync(new RegisterOperatorTrainingRequest(course.Id, worker.Id, tooFutureDate, "Obs", 1, "admin"));
        badFutureVal.IsValid.Should().BeFalse();
        badFutureVal.Errors.Should().Contain(e => e.ErrorMessage == "La Fecha es incorrecta");

        var validRes = await service.RegisterOperatorTrainingAsync(new RegisterOperatorTrainingRequest(course.Id, worker.Id, DateTime.UtcNow.Date.AddDays(2), "Inducción patio", 1, "coord.rh"));
        validRes.IsSuccess.Should().BeTrue();
        validRes.Value.Message.Should().Be("Trabajador Agregado!");
        validRes.Value.EmployeeName.Should().Be("Carlos Mendoza");
        validRes.Value.EmployeeNumber.Should().Be("OP-778");

        var dupRes = await service.RegisterOperatorTrainingAsync(new RegisterOperatorTrainingRequest(course.Id, worker.Id, DateTime.UtcNow.Date.AddDays(2), "Dup", 1, "coord.rh"));
        dupRes.IsSuccess.Should().BeFalse();

        var listRes = await service.GetOperatorTrainingAssignmentsAsync(1, course.Id, worker.Id);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().ContainSingle(x => x.EnrollmentId == validRes.Value.EnrollmentId);

        var delRes = await service.RemoveOperatorTrainingAssignmentAsync(validRes.Value.EnrollmentId, 1, "coord.rh");
        delRes.IsSuccess.Should().BeTrue();
        delRes.Value.Should().Be("Se elimino el Trabajador Correctamente.");

        var afterDelList = await service.GetOperatorTrainingAssignmentsAsync(1, course.Id, worker.Id);
        afterDelList.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task AbcCapturaMarbete_ValidatesTagAndClosedLock_AndRecalculatesAuditVariance()
    {
        using var db = CreateDbContext(nameof(AbcCapturaMarbete_ValidatesTagAndClosedLock_AndRecalculatesAuditVariance));
        var openAudit = new AdvancedInventoryPhysicalAudit
        {
            CompanyId = 1,
            AuditFolio = "AUD-MARB-01",
            WarehouseId = 10,
            WarehouseName = "Almacén Central Refacciones",
            AuditType = "TOTAL_WALL_TO_WALL",
            Status = "IN_PROGRESS",
            TotalItemsCounted = 1,
            TotalTheoreticalCost = 1000m,
            TotalPhysicalCost = 0m,
            TotalCostVariance = -1000m
        };
        var closedAudit = new AdvancedInventoryPhysicalAudit
        {
            CompanyId = 1,
            AuditFolio = "AUD-MARB-02",
            WarehouseId = 10,
            WarehouseName = "Almacén Central Refacciones",
            AuditType = "CYCLIC_ABC",
            Status = "APPROVED"
        };
        db.AdvancedInventoryPhysicalAudits.AddRange(openAudit, closedAudit);
        await db.SaveChangesAsync();

        var openDetail = new AdvancedInventoryPhysicalDetail
        {
            CompanyId = 1,
            PhysicalInventoryAuditId = openAudit.Id,
            TagNumber = 5001,
            CountNumber = 1,
            ProductId = 301,
            ProductCode = "FIL-CAT-01",
            ProductName = "Filtro Primario Diésel",
            LocationAisleShelf = "A1-R2",
            TheoreticalQuantity = 10m,
            PhysicalCountQuantity = 0m,
            UnitCost = 100m,
            UnitOfMeasure = "PZA",
            ItemStatus = "PENDING"
        };
        var closedDetail = new AdvancedInventoryPhysicalDetail
        {
            CompanyId = 1,
            PhysicalInventoryAuditId = closedAudit.Id,
            TagNumber = 6001,
            CountNumber = 1,
            ProductId = 302,
            ProductCode = "BAL-TRK-02",
            ProductName = "Balata Trasera",
            LocationAisleShelf = "B3-R1",
            TheoreticalQuantity = 5m,
            PhysicalCountQuantity = 5m,
            UnitCost = 200m,
            UnitOfMeasure = "JGO",
            ItemStatus = "MATCHED"
        };
        db.AdvancedInventoryPhysicalDetails.AddRange(openDetail, closedDetail);
        await db.SaveChangesAsync();

        var service = CreateInventoryService(db);
        var validator = new CaptureInventoryMarbeteRequestValidator();

        var emptyTagLookup = await service.LookupMarbeteByTagAsync(1, 0);
        emptyTagLookup.IsSuccess.Should().BeFalse();
        emptyTagLookup.Error.Should().Be("Favor de colocar número de marbete");

        var missingFieldsCapture = await service.CaptureMarbeteCountAsync(1, new CaptureInventoryMarbeteRequest(openAudit.Id, 5001, "", 8m, null, null, null, null, "aud1"));
        missingFieldsCapture.IsSuccess.Should().BeFalse();
        missingFieldsCapture.Error.Should().Be("Favor de colocar número de marbete, ubicación y cantidad");

        var valMissingQty = await validator.ValidateAsync(new CaptureInventoryMarbeteRequest(openAudit.Id, 5001, "A1-R2", null, null, null, null, null, "aud1"));
        valMissingQty.IsValid.Should().BeFalse();
        valMissingQty.Errors.Should().Contain(e => e.ErrorMessage == "Favor de colocar número de marbete, ubicación y cantidad");

        var closedLockCapture = await service.CaptureMarbeteCountAsync(1, new CaptureInventoryMarbeteRequest(closedAudit.Id, 6001, "B3-R2", 4m, 2, 11, "Auditor", "Cerrado", "aud1"));
        closedLockCapture.IsSuccess.Should().BeFalse();
        closedLockCapture.Error.Should().Be("No se puede capturar el marbete porque el inventario se encuentra cerrado o validado.");

        var lookupOpen = await service.LookupMarbeteByTagAsync(1, 5001, openAudit.Id);
        lookupOpen.IsSuccess.Should().BeTrue();
        lookupOpen.Value.IsAuditLocked.Should().BeFalse();

        var captureOk = await service.CaptureMarbeteCountAsync(1, new CaptureInventoryMarbeteRequest(
            openAudit.Id, 5001, "PASILLO-A1-NIVEL-2", 8m, 2, 22, "L. Torres", "Merma física en conteo 2", "almacen.sup"));
        captureOk.IsSuccess.Should().BeTrue();
        captureOk.Value.Message.Should().Be("Información actualizada!");
        captureOk.Value.Item.PhysicalCountQuantity.Should().Be(8m);
        captureOk.Value.Item.VarianceQuantity.Should().Be(-2m);
        captureOk.Value.Item.VarianceAmount.Should().Be(-200m);
        captureOk.Value.Item.ItemStatus.Should().Be("DISCREPANCY");
        captureOk.Value.Item.CountNumber.Should().Be(2);

        var updatedAudit = await db.AdvancedInventoryPhysicalAudits.FindAsync(openAudit.Id);
        updatedAudit!.TotalPhysicalCost.Should().Be(800m);
        updatedAudit.TotalCostVariance.Should().Be(-200m);
    }
}
