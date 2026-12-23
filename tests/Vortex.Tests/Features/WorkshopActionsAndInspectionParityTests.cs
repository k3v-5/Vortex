using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public sealed class WorkshopActionsAndInspectionParityTests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private static (WorkshopService service, VortexDbContext dbContext, Mock<ITenantContext> tenantMock) CreateService(string dbName, int initialCompanyId = 1, string initialUser = "mechanic_lead")
    {
        var db = CreateInMemoryDbContext(dbName);
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(initialCompanyId);
        tenantMock.Setup(t => t.CurrentUser).Returns(initialUser);

        var policyMock = new Mock<IWorkshopManagementPolicy>();
        policyMock.Setup(p => p.StandardLaborHourRate).Returns(350.0m);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IWorkshopManagementPolicy>(It.IsAny<int>()))
            .Returns(policyMock.Object);

        var routineValidator = new CreateMaintenanceRoutinePlanRequestValidator();
        var taskValidator = new CreateWorkshopStandardTaskRequestValidator();
        var appointmentValidator = new CreateWorkshopAppointmentRequestValidator();
        var externalValidator = new CreateExternalWorkshopOrderRequestValidator();
        var authExternalValidator = new AuthorizeExternalWorkshopOrderRequestValidator();
        var timeLogValidator = new StartWorkshopTaskTimeLogRequestValidator();
        var updateTaskValidator = new UpdateWorkshopStandardTaskRequestValidator();

        var service = new WorkshopService(
            db,
            policyProviderMock.Object,
            tenantMock.Object,
            routineValidator,
            taskValidator,
            appointmentValidator,
            externalValidator,
            authExternalValidator,
            timeLogValidator,
            updateTaskValidator
        );

        return (service, db, tenantMock);
    }

    [Fact]
    public async Task CreateStandardTask_ShouldSucceed_AndAssignTenantAndUser_ParityTest()
    {
        int tenantId = 1;
        string currentUser = "supervisor_taller";
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), tenantId, currentUser);

        var request = new CreateWorkshopStandardTaskRequest(
            MaintenanceRoutinePlanId: null,
            TaskCode: "TSK-FRE-001",
            TaskName: "Revisión General de Frenos",
            SpecialtyCategory: "FrenosYNeumaticos",
            Description: "Inspección de zapatas, tambores y mangueras de aire",
            StandardMinutes: 90,
            StandardLaborRatePerHour: 400.0m,
            RequiresSpareParts: false,
            IsMandatorySecurityPoint: true,
            RequiredParts: null
        );

        var result = await service.CreateStandardTaskAsync(request, tenantId);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TaskCode.Should().Be("TSK-FRE-001");
        result.Value.TaskName.Should().Be("Revisión General de Frenos");

        var persisted = await db.WorkshopStandardTasks.FirstOrDefaultAsync(t => t.Id == result.Value.Id);
        persisted.Should().NotBeNull();
        int expectedTenant = tenantId;
        persisted!.CompanyId.Should().Be(expectedTenant);
        persisted.CreatedBy.Should().Be(currentUser);
        persisted.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreateStandardTask_ShouldReject_WhenDuplicateCodeInSameCompany_ParityTest()
    {
        int tenantId = 1;
        var (service, _, _) = CreateService(Guid.NewGuid().ToString(), tenantId);

        var request = new CreateWorkshopStandardTaskRequest(
            MaintenanceRoutinePlanId: null,
            TaskCode: "TSK-LUB-001",
            TaskName: "Cambio de Aceite y Filtros",
            SpecialtyCategory: "Lubricacion",
            Description: "Servicio estándar de lubricación",
            StandardMinutes: 60,
            StandardLaborRatePerHour: 350.0m,
            RequiresSpareParts: true,
            IsMandatorySecurityPoint: false,
            RequiredParts: null
        );

        var firstResult = await service.CreateStandardTaskAsync(request, tenantId);
        firstResult.IsSuccess.Should().BeTrue();

        var duplicateResult = await service.CreateStandardTaskAsync(request, tenantId);
        duplicateResult.IsSuccess.Should().BeFalse();
        duplicateResult.Error.Should().Contain("Ya existe una tarea con el código 'TSK-LUB-001'");
    }

    [Fact]
    public async Task CreateStandardTask_ShouldAllowSameCode_InDifferentCompanies_ParityTest()
    {
        int companyA = 1;
        int companyB = 2;
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), companyA);

        var request = new CreateWorkshopStandardTaskRequest(
            MaintenanceRoutinePlanId: null,
            TaskCode: "TSK-SUS-001",
            TaskName: "Inspección de Suspensión de Aire",
            SpecialtyCategory: "Suspension",
            Description: "Verificación de bolsas de aire",
            StandardMinutes: 45,
            StandardLaborRatePerHour: 350.0m,
            RequiresSpareParts: false,
            IsMandatorySecurityPoint: true,
            RequiredParts: null
        );

        var resultA = await service.CreateStandardTaskAsync(request, companyA);
        resultA.IsSuccess.Should().BeTrue();

        var resultB = await service.CreateStandardTaskAsync(request, companyB);
        resultB.IsSuccess.Should().BeTrue();

        int expectedCompA = companyA;
        int expectedCompB = companyB;
        var tasks = await db.WorkshopStandardTasks.Where(t => t.TaskCode == "TSK-SUS-001").ToListAsync();
        tasks.Should().HaveCount(2);
        tasks.Select(t => t.CompanyId).Should().Contain(expectedCompA).And.Contain(expectedCompB);
    }

    [Fact]
    public async Task GetStandardTaskById_ShouldReject_WhenAccessingOtherCompany_ParityTest()
    {
        int ownerCompany = 1;
        int callerCompany = 2;
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), ownerCompany);

        var task = new WorkshopStandardTask
        {
            CompanyId = ownerCompany,
            TaskCode = "TSK-ALN-001",
            TaskName = "Alineación Láser y Balanceo",
            SpecialtyCategory = "DireccionYAlineacion",
            Description = "Alineación computarizada delantera",
            StandardMinutes = 120,
            StandardLaborRatePerHour = 500.0m,
            IsActive = true
        };
        db.WorkshopStandardTasks.Add(task);
        await db.SaveChangesAsync();

        var result = await service.GetStandardTaskByIdAsync(task.Id, callerCompany);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("No tiene permisos para consultar este registro de otra empresa.");
    }

    [Fact]
    public async Task UpdateStandardTask_ShouldReject_WhenSystemGlobalTemplate_ValidaRegistroParityTest()
    {
        int tenantId = 1;
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), tenantId);

        var systemTask = new WorkshopStandardTask
        {
            CompanyId = 0,
            TaskCode = "TSK-SYS-001",
            TaskName = "Inspección Físico-Mecánica Obligatoria",
            SpecialtyCategory = "Normatividad",
            Description = "Plantilla global protegida del sistema",
            StandardMinutes = 60,
            StandardLaborRatePerHour = 400.0m,
            IsActive = true
        };
        db.WorkshopStandardTasks.Add(systemTask);
        await db.SaveChangesAsync();

        var updateReq = new UpdateWorkshopStandardTaskRequest(
            TaskCode: "TSK-SYS-001",
            TaskName: "Inspección Modificada",
            SpecialtyCategory: "Normatividad",
            Description: "Intento de modificación de plantilla global",
            StandardMinutes: 60,
            StandardLaborRatePerHour: 400.0m,
            RequiresSpareParts: false,
            IsMandatorySecurityPoint: true,
            IsActive: true,
            RequiredParts: null
        );

        var result = await service.UpdateStandardTaskAsync(systemTask.Id, updateReq, tenantId);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro.");
    }

    [Fact]
    public async Task UpdateStandardTask_ShouldReject_WhenCrossTenantAttempt_ParityTest()
    {
        int ownerCompany = 1;
        int intruderCompany = 2;
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), ownerCompany);

        var task = new WorkshopStandardTask
        {
            CompanyId = ownerCompany,
            TaskCode = "TSK-MOT-001",
            TaskName = "Calibración de Inyectores",
            SpecialtyCategory = "Motor",
            Description = "Ajuste de inyección diésel",
            StandardMinutes = 180,
            StandardLaborRatePerHour = 600.0m,
            IsActive = true
        };
        db.WorkshopStandardTasks.Add(task);
        await db.SaveChangesAsync();

        var updateReq = new UpdateWorkshopStandardTaskRequest(
            TaskCode: "TSK-MOT-001",
            TaskName: "Inyectores Modificados",
            SpecialtyCategory: "Motor",
            Description: "Intento cross-tenant",
            StandardMinutes: 180,
            StandardLaborRatePerHour: 600.0m,
            RequiresSpareParts: false,
            IsMandatorySecurityPoint: false,
            IsActive: true,
            RequiredParts: null
        );

        var result = await service.UpdateStandardTaskAsync(task.Id, updateReq, intruderCompany);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro.");
    }

    [Fact]
    public async Task DeleteStandardTask_ShouldReject_WhenSystemGlobalTemplate_ValidaRegistroParityTest()
    {
        int tenantId = 1;
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), tenantId);

        var systemTask = new WorkshopStandardTask
        {
            CompanyId = 0,
            TaskCode = "TSK-SYS-002",
            TaskName = "Verificación Emisiones Oficial",
            SpecialtyCategory = "Normatividad",
            Description = "Plantilla global protegida del sistema",
            StandardMinutes = 30,
            StandardLaborRatePerHour = 300.0m,
            IsActive = true
        };
        db.WorkshopStandardTasks.Add(systemTask);
        await db.SaveChangesAsync();

        var result = await service.DeleteStandardTaskAsync(systemTask.Id, tenantId);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("No tiene permisos para editar, guardar o eliminar este registro.");
    }

    [Fact]
    public async Task DeleteStandardTask_ShouldReject_WhenTaskInUseInScheduledAssignments_ParityTest()
    {
        int tenantId = 1;
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), tenantId);

        var task = new WorkshopStandardTask
        {
            CompanyId = tenantId,
            TaskCode = "TSK-ELC-001",
            TaskName = "Revisión Sistema de Luces y Alternador",
            SpecialtyCategory = "Electrico",
            Description = "Inspección de alternador y batería",
            StandardMinutes = 45,
            StandardLaborRatePerHour = 350.0m,
            IsActive = true
        };
        db.WorkshopStandardTasks.Add(task);
        await db.SaveChangesAsync();

        var assignment = new ScheduledTaskAssignment
        {
            CompanyId = tenantId,
            AssignmentFolio = "SCH-2026-0001",
            TaskMasterId = task.Id,
            EquipmentEconomicNumber = "TR-101",
            AssignedTechnician = "Juan Electricista",
            ScheduledDateUtc = DateTime.UtcNow.AddDays(1),
            Status = "SCHEDULED",
            IsDeleted = false
        };
        db.ScheduledTaskAssignments.Add(assignment);
        await db.SaveChangesAsync();

        var result = await service.DeleteStandardTaskAsync(task.Id, tenantId);
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("No es posible eliminar una acción o tarea si ya fue utilizada en órdenes de mantenimiento.");
    }

    [Fact]
    public async Task DeleteStandardTask_ShouldSoftDelete_WhenNotUsed_ParityTest()
    {
        int tenantId = 1;
        string currentUser = "jefe_taller_baja";
        var (service, db, _) = CreateService(Guid.NewGuid().ToString(), tenantId, currentUser);

        var task = new WorkshopStandardTask
        {
            CompanyId = tenantId,
            TaskCode = "TSK-OBS-001",
            TaskName = "Acción de Taller Descontinuada",
            SpecialtyCategory = "General",
            Description = "Tarea obsoleta",
            StandardMinutes = 30,
            StandardLaborRatePerHour = 300.0m,
            IsActive = true
        };
        db.WorkshopStandardTasks.Add(task);
        await db.SaveChangesAsync();

        var result = await service.DeleteStandardTaskAsync(task.Id, tenantId);
        result.IsSuccess.Should().BeTrue();

        var deleted = await db.WorkshopStandardTasks.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == task.Id);
        deleted.Should().NotBeNull();
        deleted!.IsDeleted.Should().BeTrue();
        deleted.IsActive.Should().BeFalse();
        deleted.DeletedBy.Should().Be(currentUser);
        deleted.DeletedAtUtc.Should().NotBeNull();
    }
}
