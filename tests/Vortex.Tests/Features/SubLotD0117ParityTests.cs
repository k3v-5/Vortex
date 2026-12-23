using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0117ParityTests
{
    private const int TestCompanyId = 15;

    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private FleetAccessoryAndEquipmentService CreateAccessoryService(VortexDbContext db)
    {
        var policyMock = new Mock<ITenantPolicyProvider>();
        return new FleetAccessoryAndEquipmentService(
            db,
            policyMock.Object,
            new Mock<FluentValidation.IValidator<CreateFleetAccessoryRequest>>().Object,
            new Mock<FluentValidation.IValidator<UpdateFleetAccessoryRequest>>().Object,
            new Mock<FluentValidation.IValidator<AssignAccessoryRequest>>().Object,
            new Mock<FluentValidation.IValidator<TransferAccessoryRequest>>().Object,
            new Mock<FluentValidation.IValidator<ReturnAccessoryRequest>>().Object,
            new Mock<FluentValidation.IValidator<RecordInspectionComplianceRequest>>().Object);
    }

    [Fact]
    public async Task EquipmentAssignmentConfiguration_Validations_RequireWorker_ValidDate_And_ValidScheduleType()
    {
        using var db = CreateInMemoryDbContext("EquipConfig_Validations");
        var service = CreateAccessoryService(db);

        var reqNoWorker = new SaveEquipmentConfigurationRequest(null, 100, 0, "", DateTime.UtcNow, "DIARIO", "08:00");
        var resNoWorker = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqNoWorker, "admin");
        resNoWorker.IsSuccess.Should().BeFalse();
        resNoWorker.Error.Should().Be("Debe seleccionar un trabajador.");

        var reqNoDate = new SaveEquipmentConfigurationRequest(null, 100, 5, "Juan", default, "DIARIO", "08:00");
        var resNoDate = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqNoDate, "admin");
        resNoDate.IsSuccess.Should().BeFalse();
        resNoDate.Error.Should().Be("Debe ingresar una fecha de inicio válida.");

        var reqInvalidType = new SaveEquipmentConfigurationRequest(null, 100, 5, "Juan", DateTime.UtcNow, "ANUAL", "08:00");
        var resInvalidType = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqInvalidType, "admin");
        resInvalidType.IsSuccess.Should().BeFalse();
        resInvalidType.Error.Should().Be("La configuración debe ser Diaria, Semanal o Mensual.");
    }

    [Fact]
    public async Task EquipmentAssignmentConfiguration_Validations_ScheduleValues_Per_Type()
    {
        using var db = CreateInMemoryDbContext("EquipConfig_Values");
        var service = CreateAccessoryService(db);

        var reqBadDiario = new SaveEquipmentConfigurationRequest(null, 100, 5, "Juan", DateTime.UtcNow, "DIARIO", "25:99");
        var resBadDiario = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqBadDiario, "admin");
        resBadDiario.IsSuccess.Should().BeFalse();
        resBadDiario.Error.Should().Be("Debe ingresar una hora válida en formato HH:mm.");

        var reqBadSemanal = new SaveEquipmentConfigurationRequest(null, 100, 5, "Juan", DateTime.UtcNow, "SEMANAL", "8");
        var resBadSemanal = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqBadSemanal, "admin");
        resBadSemanal.IsSuccess.Should().BeFalse();
        resBadSemanal.Error.Should().Be("Debe seleccionar un día de la semana válido.");

        var reqBadMensual = new SaveEquipmentConfigurationRequest(null, 100, 5, "Juan", DateTime.UtcNow, "MENSUAL", "13");
        var resBadMensual = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqBadMensual, "admin");
        resBadMensual.IsSuccess.Should().BeFalse();
        resBadMensual.Error.Should().Be("Debe seleccionar un mes válido.");
    }

    [Fact]
    public async Task EquipmentAssignmentConfiguration_Save_DetectsDuplicates_And_SoftDeletes()
    {
        using var db = CreateInMemoryDbContext("EquipConfig_Duplicates");
        var service = CreateAccessoryService(db);

        var reqValid = new SaveEquipmentConfigurationRequest(null, 100, 5, "Juan Pérez", DateTime.UtcNow, "DIARIO", "08:30");
        var resValid = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqValid, "admin");
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value.Should().NotBeNull();
        resValid.Value!.ScheduleValue.Should().Be("08:30");

        var resDuplicate = await service.SaveEquipmentConfigurationAsync(TestCompanyId, reqValid, "admin");
        resDuplicate.IsSuccess.Should().BeFalse();
        resDuplicate.Error.Should().Be("La configuración ya existe, favor de utilizar una diferente.");

        var resDelete = await service.DeleteEquipmentConfigurationAsync(TestCompanyId, resValid.Value.Id, "admin_user");
        resDelete.IsSuccess.Should().BeTrue();

        var deletedEntity = await db.EquipmentAssignmentConfigurations.IgnoreQueryFilters().FirstAsync(c => c.Id == resValid.Value.Id);
        deletedEntity.IsDeleted.Should().BeTrue();
        deletedEntity.DeletedBy.Should().Be("admin_user");
        deletedEntity.DeletedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task FleetTires_RotateUnitTires_ValidatesAndSwapsTirePositions()
    {
        using var db = CreateInMemoryDbContext("Tires_Rotate");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TestCompanyId);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FleetTireService(db, tenantMock.Object, policyMock.Object, null!, null!, null!, null!, null!, null!, NullLogger<FleetTireService>.Instance);

        var tireA = new FleetTireMaster { Id = 101, CompanyId = TestCompanyId, TireCode = "LL-001", Status = FleetTireStatus.EN_UNIDAD, CurrentWheelPosition = "POS-1" };
        var tireB = new FleetTireMaster { Id = 102, CompanyId = TestCompanyId, TireCode = "LL-002", Status = FleetTireStatus.EN_UNIDAD, CurrentWheelPosition = "POS-2" };
        await db.FleetTireMasters.AddRangeAsync(tireA, tireB);

        var assignA = new FleetTireAssignment { Id = 201, CompanyId = TestCompanyId, UnitId = 50, TireId = 101, TireCode = "LL-001", WheelPosition = "POS-1", IsActive = true };
        var assignB = new FleetTireAssignment { Id = 202, CompanyId = TestCompanyId, UnitId = 50, TireId = 102, TireCode = "LL-002", WheelPosition = "POS-2", IsActive = true };
        await db.FleetTireAssignments.AddRangeAsync(assignA, assignB);
        await db.SaveChangesAsync();

        var reqSamePos = new RotateUnitTiresPayload(50, "POS-1", "POS-1", 10, "Rotación periódica");
        var resSame = await service.RotateUnitTiresAsync(reqSamePos, "admin");
        resSame.IsSuccess.Should().BeFalse();
        resSame.Error.Should().Be("Las posiciones origen y destino no pueden ser iguales.");

        var reqRotate = new RotateUnitTiresPayload(50, "POS-1", "POS-2", 10, "Rotación periódica");
        var resRotate = await service.RotateUnitTiresAsync(reqRotate, "admin");
        resRotate.IsSuccess.Should().BeTrue();
        resRotate.Value!.Tire1Code.Should().Be("LL-001");
        resRotate.Value.Tire2Code.Should().Be("LL-002");

        var updatedA = await db.FleetTireAssignments.FindAsync(201);
        var updatedB = await db.FleetTireAssignments.FindAsync(202);
        updatedA!.WheelPosition.Should().Be("POS-2");
        updatedB!.WheelPosition.Should().Be("POS-1");
    }

    [Fact]
    public async Task FleetTires_UpdateUnitTireDepth_RequiresWorker_And_UpdatesDepth()
    {
        using var db = CreateInMemoryDbContext("Tires_Depth");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TestCompanyId);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FleetTireService(db, tenantMock.Object, policyMock.Object, null!, null!, null!, null!, null!, null!, NullLogger<FleetTireService>.Instance);

        var tire = new FleetTireMaster { Id = 105, CompanyId = TestCompanyId, TireCode = "LL-005", CurrentTreadDepthMm = 12m };
        var assign = new FleetTireAssignment { Id = 205, CompanyId = TestCompanyId, UnitId = 60, TireId = 105, TireCode = "LL-005", WheelPosition = "1D", MountTreadDepthMm = 12m, IsActive = true };
        await db.FleetTireMasters.AddAsync(tire);
        await db.FleetTireAssignments.AddAsync(assign);
        await db.SaveChangesAsync();

        var reqNoWorker = new UpdateUnitTireDepthPayload(60, "1D", 10.5m, 0, 105m, "Sin observaciones");
        var resNoWorker = await service.UpdateUnitTireDepthAsync(reqNoWorker, "admin");
        resNoWorker.IsSuccess.Should().BeFalse();
        resNoWorker.Error.Should().Be("Para actualizar, es necesario capturar un trabajador.");

        var reqValid = new UpdateUnitTireDepthPayload(60, "1D", 10.5m, 12, 105m, "Medición semanal");
        var resValid = await service.UpdateUnitTireDepthAsync(reqValid, "admin");
        resValid.IsSuccess.Should().BeTrue();
        resValid.Value!.MountTreadDepthMm.Should().Be(10.5m);

        var updatedTire = await db.FleetTireMasters.FindAsync(105);
        updatedTire!.CurrentTreadDepthMm.Should().Be(10.5m);

        var log = await db.FleetTireInspectionLogs.FirstOrDefaultAsync(l => l.TireId == 105);
        log.Should().NotBeNull();
        log!.AverageTreadDepthMm.Should().Be(10.5m);
        log.ActionTaken.Should().Be("ACTUALIZACION_PROFUNDIDAD");
    }

    [Fact]
    public async Task FleetTires_AssignSpareTire_MountsSpareWheelPosition()
    {
        using var db = CreateInMemoryDbContext("Tires_Spare");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TestCompanyId);
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new FleetTireService(db, tenantMock.Object, policyMock.Object, null!, null!, null!, null!, null!, null!, NullLogger<FleetTireService>.Instance);

        var tire = new FleetTireMaster { Id = 110, CompanyId = TestCompanyId, TireCode = "LL-REFACCION", CurrentTreadDepthMm = 16m, Status = FleetTireStatus.EN_ALMACEN };
        await db.FleetTireMasters.AddAsync(tire);
        await db.SaveChangesAsync();

        var reqSpare = new AssignSpareTirePayload(70, 110, 8, null, DateTime.UtcNow, 150000, "Refacción de viaje");
        var resSpare = await service.AssignSpareTireAsync(reqSpare, "admin");
        resSpare.IsSuccess.Should().BeTrue();
        resSpare.Value!.WheelPosition.Should().Be("REFACCION");
        resSpare.Value.UnitId.Should().Be(70);

        var updatedTire = await db.FleetTireMasters.FindAsync(110);
        updatedTire!.Status.Should().Be(FleetTireStatus.EN_UNIDAD);
        updatedTire.CurrentWheelPosition.Should().Be("REFACCION");
    }

    [Fact]
    public async Task WorkshopTechnicianHelper_Assign_ValidatesTechnicians_And_RejectsSelfAssignment()
    {
        using var db = CreateInMemoryDbContext("Workshop_Helpers_Validations");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TestCompanyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("admin");
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new WorkshopService(db, policyMock.Object, tenantMock.Object, null!, null!, null!, null!, null!, null!);

        var reqNoLead = new AssignWorkshopHelperRequest(0, "", 2, "Ayudante", null);
        var resNoLead = await service.AssignTechnicianHelperAsync(reqNoLead, TestCompanyId, "admin");
        resNoLead.IsSuccess.Should().BeFalse();
        resNoLead.Error.Should().Be("Debe especificar el técnico principal.");

        var reqNoHelper = new AssignWorkshopHelperRequest(1, "Maestro", 0, "", null);
        var resNoHelper = await service.AssignTechnicianHelperAsync(reqNoHelper, TestCompanyId, "admin");
        resNoHelper.IsSuccess.Should().BeFalse();
        resNoHelper.Error.Should().Be("Debe especificar el ayudante de taller.");

        var reqSelf = new AssignWorkshopHelperRequest(5, "Técnico Mismo", 5, "Técnico Mismo", null);
        var resSelf = await service.AssignTechnicianHelperAsync(reqSelf, TestCompanyId, "admin");
        resSelf.IsSuccess.Should().BeFalse();
        resSelf.Error.Should().Be("Un técnico no puede ser asignado como su propio ayudante.");
    }

    [Fact]
    public async Task WorkshopTechnicianHelper_Assign_RejectsDuplicatePairing()
    {
        using var db = CreateInMemoryDbContext("Workshop_Helpers_Duplicates");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TestCompanyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("admin");
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new WorkshopService(db, policyMock.Object, tenantMock.Object, null!, null!, null!, null!, null!, null!);

        var req = new AssignWorkshopHelperRequest(10, "Técnico Principal", 20, "Ayudante 1", 1);
        var resFirst = await service.AssignTechnicianHelperAsync(req, TestCompanyId, "admin");
        resFirst.IsSuccess.Should().BeTrue();
        resFirst.Value!.LeadTechnicianName.Should().Be("Técnico Principal");
        resFirst.Value.HelperTechnicianName.Should().Be("Ayudante 1");

        var resDuplicate = await service.AssignTechnicianHelperAsync(req, TestCompanyId, "admin");
        resDuplicate.IsSuccess.Should().BeFalse();
        resDuplicate.Error.Should().Be("El ayudante ya se encuentra asignado a este técnico principal.");
    }

    [Fact]
    public async Task WorkshopTechnicianHelper_Remove_SoftDeletesAssignment()
    {
        using var db = CreateInMemoryDbContext("Workshop_Helpers_Remove");
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(TestCompanyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("admin");
        var policyMock = new Mock<ITenantPolicyProvider>();
        var service = new WorkshopService(db, policyMock.Object, tenantMock.Object, null!, null!, null!, null!, null!, null!);

        var req = new AssignWorkshopHelperRequest(10, "Técnico Principal", 25, "Ayudante 2", 1);
        var resCreated = await service.AssignTechnicianHelperAsync(req, TestCompanyId, "admin");
        resCreated.IsSuccess.Should().BeTrue();

        var resRemove = await service.RemoveTechnicianHelperAssignmentAsync(resCreated.Value!.Id, TestCompanyId, "supervisor");
        resRemove.IsSuccess.Should().BeTrue();

        var deletedEntity = await db.WorkshopTechnicianHelperAssignments.IgnoreQueryFilters().FirstAsync(a => a.Id == resCreated.Value.Id);
        deletedEntity.IsActive.Should().BeFalse();
        deletedEntity.IsDeleted.Should().BeTrue();
        deletedEntity.DeletedBy.Should().Be("supervisor");
        deletedEntity.DeletedAtUtc.Should().NotBeNull();
    }
}
