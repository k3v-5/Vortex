using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FleetAccessoryAndEquipmentTests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FleetAccessoryTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IFleetAccessoryAndEquipmentPolicy>(1))
            .Returns(new DefaultFleetAccessoryPolicy());
        mock.Setup(p => p.GetPolicy<IFleetAccessoryAndEquipmentPolicy>(2))
            .Returns(new StrictProfileFleetAccessoryPolicy());
        return mock;
    }

    private FleetAccessoryAndEquipmentService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();

        return new FleetAccessoryAndEquipmentService(
            context,
            policyMock.Object,
            new CreateFleetAccessoryValidator(),
            new UpdateFleetAccessoryValidator(),
            new AssignAccessoryValidator(),
            new TransferAccessoryValidator(),
            new ReturnAccessoryValidator(),
            new RecordInspectionComplianceValidator()
        );
    }

    [Fact]
    public async Task Service_CreateAccessory_SuccessfullyCreatesAndAudits()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var request = new CreateFleetAccessoryRequest(
            Code: "CAND-SAT-T1",
            Name: "Candado Satelital de Alta Seguridad",
            Category: FleetAccessoryCategory.TrailerBox,
            FamilyClassification: "Seguridad y Monitoreo",
            SubClassification: "Candados GPS",
            IsLightOrElectrical: true,
            DefaultLocation: "Puertas Traseras",
            RequiredQuantityInspection: 1,
            InspectionOrder: 1,
            IsMandatoryNom068: false,
            IsMandatoryCtpat: true,
            EstimatedValueMxn: 12500.00m,
            Observations: "Candado solar con sensor de corte"
        );

        var result = await service.CreateAccessoryAsync(1, request, "ADMIN");

        result.IsSuccess.Should().BeTrue();
        result.Value.Code.Should().Be("CAND-SAT-T1");
        result.Value.EstimatedValueMxn.Should().Be(12500.00m);

        var auditLog = await context.AccessoryAuditLogs.FirstOrDefaultAsync(a => a.EntityId == result.Value.Id);
        auditLog.Should().NotBeNull();
        auditLog!.Action.Should().Be("CREATE_ACCESSORY");
    }

    [Fact]
    public async Task Service_CreateAccessory_RejectsDuplicateCode()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var req1 = new CreateFleetAccessoryRequest("EXT-01", "Extintor", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, true, false, 800m, "");
        var req2 = new CreateFleetAccessoryRequest("EXT-01", "Extintor Duplicado", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, true, false, 800m, "");

        var res1 = await service.CreateAccessoryAsync(1, req1, "ADMIN");
        var res2 = await service.CreateAccessoryAsync(1, req2, "ADMIN");

        res1.IsSuccess.Should().BeTrue();
        res2.IsSuccess.Should().BeFalse();
        res2.Error.Should().Contain("Ya existe un accesorio con la clave");
    }

    [Fact]
    public async Task Service_AssignAccessory_GeneratesFolioAndCryptographicAuditHash()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("SCAN-OBD", "Scanner Telemático OBD-II", FleetAccessoryCategory.CabinComputing, "Cómputo", "Telemetría", true, "Cabina", 1, 2, false, false, 6500m, ""), "ADMIN");

        var assignReq = new AssignAccessoryRequest(
            AccessoryId: acc.Value.Id,
            TargetType: AccessoryAssignmentTargetType.Tractor,
            VehicleUnitId: 101,
            VehicleEcoNumber: "TR-101",
            OperatorId: 501,
            OperatorName: "Juan Pérez Operador",
            CustodianEmployeeId: 501,
            CustodianEmployeeName: "Juan Pérez Operador",
            SerialNumber: "OBD-2026-X99",
            BrandModel: "Geotab GO9",
            InstalledKilometers: 145000m,
            PhysicalCondition: AccessoryPhysicalCondition.Good,
            AssignedQuantity: 1,
            AcquisitionCostMxn: 6500m,
            WarrantyExpirationUtc: DateTime.UtcNow.AddYears(1),
            Notes: "Instalado en puerto J1939"
        );

        var result = await service.AssignAccessoryAsync(1, assignReq, "OPERACIONES");

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("ASG-");
        result.Value.VehicleEcoNumber.Should().Be("TR-101");

        var audit = await context.AccessoryAuditLogs.FirstOrDefaultAsync(a => a.EntityId == result.Value.Id && a.Action == "ASSIGN_ACCESSORY");
        audit.Should().NotBeNull();
        audit!.AuditHash.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Service_TransferAccessory_UpdatesTargetAndRecordsHistoricalLog()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("TERM-01", "Tablet Telemática de Cabina", FleetAccessoryCategory.CabinComputing, "Cómputo", "Terminal", true, "Cabina", 1, 1, false, false, 9000m, ""), "ADMIN");
        var assign = await service.AssignAccessoryAsync(1, new AssignAccessoryRequest(acc.Value.Id, AccessoryAssignmentTargetType.Tractor, 101, "TR-101", 501, "Juan", 501, "Juan", "TAB-001", "Samsung Tab Active", 0m, AccessoryPhysicalCondition.Good, 1, 9000m, null, ""), "ADMIN");

        var transferReq = new TransferAccessoryRequest(
            AssignmentId: assign.Value.Id,
            NewTargetType: AccessoryAssignmentTargetType.Tractor,
            NewVehicleUnitId: 102,
            NewVehicleEcoNumber: "TR-102",
            NewCustodianEmployeeId: 502,
            NewCustodianEmployeeName: "Pedro Gómez Operador",
            Reason: "Reasignación por cambio de ruta internacional",
            AuthorizedBy: "JEFE_TRAFICO"
        );

        var transferResult = await service.TransferAccessoryAsync(1, transferReq, "TRAFICO");

        transferResult.IsSuccess.Should().BeTrue();
        transferResult.Value.Folio.Should().StartWith("TRF-");
        transferResult.Value.OriginIdentifier.Should().Be("TR-101");
        transferResult.Value.DestinationIdentifier.Should().Be("TR-102");

        var updatedAssignment = await context.VehicleAccessoryAssignments.FindAsync(assign.Value.Id);
        updatedAssignment!.VehicleEcoNumber.Should().Be("TR-102");
    }

    [Fact]
    public async Task Service_ReturnAccessoryToWarehouse_MarksReturnedAndCreatesLog()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("EXT-10", "Extintor de Emergencia", FleetAccessoryCategory.Tractor, "Seguridad", "Extintor", false, "Chasis", 1, 1, true, false, 1200m, ""), "ADMIN");
        var assign = await service.AssignAccessoryAsync(1, new AssignAccessoryRequest(acc.Value.Id, AccessoryAssignmentTargetType.Tractor, 105, "TR-105", 505, "Mario", 505, "Mario", "SN-EXT10", "Kidde", 0m, AccessoryPhysicalCondition.Good, 1, 1200m, null, ""), "ADMIN");

        var returnReq = new ReturnAccessoryRequest(
            AssignmentId: assign.Value.Id,
            Reason: "Desmontaje por mantenimiento mayor de tracto",
            ReceivedByWarehouseEmployee: "ALMACENISTA_LUIS"
        );

        var returnResult = await service.ReturnAccessoryToWarehouseAsync(1, returnReq, "ALMACEN");

        returnResult.IsSuccess.Should().BeTrue();
        returnResult.Value.Folio.Should().StartWith("RET-");
        returnResult.Value.TransferType.Should().Be(AccessoryTransferType.ReturnToWarehouse);

        var updatedAssignment = await context.VehicleAccessoryAssignments.FindAsync(assign.Value.Id);
        updatedAssignment!.Status.Should().Be(AccessoryAssignmentStatus.ReturnedToWarehouse);
    }

    [Fact]
    public async Task Service_RecordInspectionCompliance_ClassifiesCompliantAndNonCompliant()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("KIT-NOM068", "Kit Reglamentario Físico-Mecánica", FleetAccessoryCategory.SafetyInspection, "Normativo", "Kit", false, "Cabina", 1, 1, true, false, 2500m, ""), "ADMIN");

        var reqCompliant = new RecordInspectionComplianceRequest("INS-001", 101, "TR-101", "Físico-Mecánica-Semestral", acc.Value.Id, true, true, true, true, "", 99, "Inspector SCT");
        var reqDefect = new RecordInspectionComplianceRequest("INS-002", 102, "TR-102", "Pre-Viaje", acc.Value.Id, true, true, false, false, "Manómetro descalibrado", 99, "Inspector Patio");

        var res1 = await service.CreateInspectionComplianceAsync(1, reqCompliant, "INSPECTOR");
        var res2 = await service.CreateInspectionComplianceAsync(1, reqDefect, "INSPECTOR");

        res1.IsSuccess.Should().BeTrue();
        res1.Value.Status.Should().Be("Compliant");

        res2.IsSuccess.Should().BeTrue();
        res2.Value.Status.Should().Be("NonCompliantDefect");
    }

    [Fact]
    public async Task Service_ValidateUnitDispatchCompliance_UsesTenantPolicyStrategy()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var acc = await service.CreateAccessoryAsync(2, new CreateFleetAccessoryRequest("EXT-UNICO", "Extintor", FleetAccessoryCategory.Tractor, "", "", false, "", 1, 1, true, false, 1000m, ""), "ADMIN");
        await service.AssignAccessoryAsync(2, new AssignAccessoryRequest(acc.Value.Id, AccessoryAssignmentTargetType.Tractor, 201, "TR-201", 601, "Carlos", 601, "Carlos", "SN-1", "", 0m, AccessoryPhysicalCondition.Good, 1, 1000m, null, ""), "ADMIN");

        var checkResult = await service.ValidateUnitDispatchComplianceAsync(2, 201, isRefrigerated: false, isHazardous: false, isCrossBorderCtpat: true);

        checkResult.IsAllowed.Should().BeFalse();
        checkResult.Reason.Should().Contain("doble extinguidor");
    }

    [Fact]
    public async Task Service_DeleteAccessory_RejectsWhenActiveAssignmentsExist()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var acc = await service.CreateAccessoryAsync(1, new CreateFleetAccessoryRequest("CAND-LOCK", "Candado Satelital", FleetAccessoryCategory.TrailerBox, "", "", true, "", 1, 1, false, true, 8000m, ""), "ADMIN");
        await service.AssignAccessoryAsync(1, new AssignAccessoryRequest(acc.Value.Id, AccessoryAssignmentTargetType.TrailerBox, 301, "BOX-301", null, "", null, "", "LOCK-99", "", 0m, AccessoryPhysicalCondition.Good, 1, 8000m, null, ""), "ADMIN");

        var deleteResult = await service.DeleteAccessoryAsync(1, acc.Value.Id, "ADMIN");

        deleteResult.IsSuccess.Should().BeFalse();
        deleteResult.Error.Should().Contain("asignaciones activas");
    }
}
