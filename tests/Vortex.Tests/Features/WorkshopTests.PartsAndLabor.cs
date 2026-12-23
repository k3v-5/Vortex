using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public partial class WorkshopTests
{
    [Fact]
    public async Task Service_CreateRoutinePlan_SavesAndReturnsDto()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var request = new CreateMaintenanceRoutinePlanRequest(
            RoutineCode: "RUT-PREV-A-20K",
            RoutineName: "Servicio Preventivo Tipo A - Cambio Aceite y Filtros",
            VehicleTargetType: "Tractocamion",
            EveryKilometers: 20000,
            EveryEngineHours: 500,
            EveryDays: 90,
            WarningNoticeKm1: 18000,
            WarningNoticeKm2: 19500,
            EstimatedStandardCost: 4500.00m,
            EstimatedDurationMinutes: 180,
            BlocksVehicleOnOverdue: true,
            Notes: "Incluye revisión de 10 puntos de seguridad"
        );

        var result = await service.CreateRoutinePlanAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.RoutineCode.Should().Be("RUT-PREV-A-20K");
        result.Value.EstimatedDurationMinutes.Should().Be(180);
        result.Value.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Service_CreateStandardTask_LinksToRoutinePlan()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var planRes = await service.CreateRoutinePlanAsync(new CreateMaintenanceRoutinePlanRequest(
            RoutineCode: "RUT-B-40K",
            RoutineName: "Servicio Preventivo B",
            VehicleTargetType: "Tractocamion",
            EveryKilometers: 40000,
            EveryEngineHours: 1000,
            EveryDays: 180,
            WarningNoticeKm1: 38000,
            WarningNoticeKm2: 39500,
            EstimatedStandardCost: 8500m,
            EstimatedDurationMinutes: 300,
            BlocksVehicleOnOverdue: true,
            Notes: ""
        ));
        planRes.IsSuccess.Should().BeTrue();

        var taskRes = await service.CreateStandardTaskAsync(new CreateWorkshopStandardTaskRequest(
            MaintenanceRoutinePlanId: planRes.Value.Id,
            TaskCode: "TSK-ACEITE-01",
            TaskName: "Drenado y Reemplazo de Aceite de Motor 15W40",
            SpecialtyCategory: "MecanicaGeneral",
            Description: "Cambiar filtro y 40L de aceite sintético",
            StandardMinutes: 60,
            StandardLaborRatePerHour: 350m,
            RequiresSpareParts: true,
            IsMandatorySecurityPoint: false,
            RequiredParts: null
        ));

        taskRes.IsSuccess.Should().BeTrue();
        taskRes.Value.TaskCode.Should().Be("TSK-ACEITE-01");
        taskRes.Value.MaintenanceRoutinePlanId.Should().Be(planRes.Value.Id);
    }

    [Fact]
    public async Task Service_ScheduleAppointment_CreatesWithProgramadaStatus()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var req = new CreateWorkshopAppointmentRequest(
            UnitId: 12,
            EconomicNumber: "T-501",
            VehicleType: "Tractocamion",
            WorkshopFacilityId: 1,
            WorkshopName: "Taller Central Monterrey",
            ScheduledDateTimeUtc: DateTime.UtcNow.AddDays(2),
            ServiceType: MaintenanceType.Preventivo,
            RoutinePlanId: null,
            BayAssigned: "Bahía-3",
            OperatorName: "Roberto González",
            ReasonForVisit: "Preventivo programado 80,000 km",
            Notes: "Revisar frenos también"
        );

        var res = await service.CreateAppointmentAsync(req);

        res.IsSuccess.Should().BeTrue();
        res.Value.Status.Should().Be(WorkshopAppointmentStatus.Programada);
        res.Value.EconomicNumber.Should().Be("T-501");
        res.Value.AppointmentFolio.Should().StartWith("CITA-");
    }

    [Fact]
    public async Task Service_CreateExternalOrder_CreatesDraftStatus()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var req = new CreateExternalWorkshopOrderRequest(
            UnitId: 25,
            EconomicNumber: "T-808",
            CurrentOdometerKm: 340000,
            VendorSupplierId: 10,
            VendorSupplierName: "Kenworth de Monterrey SA de CV",
            VendorRfc: "KMO850201ABC",
            VendorContactPhone: "818-123-4567",
            BreakdownLocation: "Carretera Monterrey - Saltillo km 32",
            FailureDescription: "Falla en sensor Nox y fuga de refrigerante",
            QuotedAmount: 14200.00m,
            ServiceDateUtc: DateTime.UtcNow,
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(3),
            Notes: "Unidad cargada detenida en parador"
        );

        var res = await service.CreateExternalOrderAsync(req);

        res.IsSuccess.Should().BeTrue();
        res.Value.Status.Should().Be(ExternalWorkOrderStatus.Cotizado);
        res.Value.ExternalOrderFolio.Should().StartWith("OS-EXT-");
        res.Value.QuotedAmount.Should().Be(14200.00m);
    }

    [Fact]
    public async Task Service_AuthorizeExternalOrder_GeneratesSha256DigitalSeal()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 1);

        var orderRes = await service.CreateExternalOrderAsync(new CreateExternalWorkshopOrderRequest(
            UnitId: 30,
            EconomicNumber: "T-999",
            CurrentOdometerKm: 180000,
            VendorSupplierId: 8,
            VendorSupplierName: "Freightliner del Norte",
            VendorRfc: "FNO920315XYZ",
            VendorContactPhone: "844-555-9090",
            BreakdownLocation: "Patio Ramos Arizpe",
            FailureDescription: "Cambio de embrague y balero collarín",
            QuotedAmount: 12500m,
            ServiceDateUtc: DateTime.UtcNow,
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            Notes: ""
        ));
        orderRes.IsSuccess.Should().BeTrue();

        var authRes = await service.AuthorizeExternalOrderAsync(orderRes.Value.Id, new AuthorizeExternalWorkshopOrderRequest(
            AuthorizedAmount: 12500m,
            AuthorizedByUser: "JEFE_TALLER_MTY",
            SecondAuthorizedByUser: null
        ));

        authRes.IsSuccess.Should().BeTrue();
        authRes.Value.Status.Should().Be(ExternalWorkOrderStatus.Autorizado);
        authRes.Value.AuthorizedAmount.Should().Be(12500m);
        authRes.Value.AuthorizationDigitalSealSha256.Should().NotBeNullOrWhiteSpace();
        authRes.Value.AuthorizationDigitalSealSha256.Length.Should().Be(64); 
    }

    [Fact]
    public async Task Service_AuthorizeExternalOrder_Company2_FailsWhenHighAmountWithoutSecondAuthorizer()
    {
        var (_, service, _) = CreateTestEnvironment(companyId: 2);

        var orderRes = await service.CreateExternalOrderAsync(new CreateExternalWorkshopOrderRequest(
            UnitId: 35,
            EconomicNumber: "T-HAZ-01",
            CurrentOdometerKm: 210000,
            VendorSupplierId: 12,
            VendorSupplierName: "Cummins Specialty Shop",
            VendorRfc: "CSS010101AAA",
            VendorContactPhone: "818-777-3333",
            BreakdownLocation: "Laredo TX",
            FailureDescription: "Overhaul de bomba inyección diésel",
            QuotedAmount: 9500m,
            ServiceDateUtc: DateTime.UtcNow,
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(4),
            Notes: "Unidad Seguridad"
        ));
        orderRes.IsSuccess.Should().BeTrue();

        var authRes = await service.AuthorizeExternalOrderAsync(orderRes.Value.Id, new AuthorizeExternalWorkshopOrderRequest(
            AuthorizedAmount: 9500m,
            AuthorizedByUser: "GERENTE_MTTO",
            SecondAuthorizedByUser: null
        ));

        authRes.IsSuccess.Should().BeFalse();
        authRes.Error.Should().Contain("segunda autorización");

        var authRes2 = await service.AuthorizeExternalOrderAsync(orderRes.Value.Id, new AuthorizeExternalWorkshopOrderRequest(
            AuthorizedAmount: 9500m,
            AuthorizedByUser: "GERENTE_MTTO",
            SecondAuthorizedByUser: "DIRECTOR_FINANZAS"
        ));

        authRes2.IsSuccess.Should().BeTrue();
        authRes2.Value.Status.Should().Be(ExternalWorkOrderStatus.Autorizado);
    }

    [Fact]
    public async Task Service_KioskTimeLog_CalculatesLaborEfficiencyPercentage()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var taskRes = await service.CreateStandardTaskAsync(new CreateWorkshopStandardTaskRequest(
            MaintenanceRoutinePlanId: null,
            TaskCode: "TSK-FRENOS-01",
            TaskName: "Ajuste y Calibración de Balatas Eje Trasero",
            SpecialtyCategory: "SistemaFrenos",
            Description: "Revisar tambores y ajustar matracas",
            StandardMinutes: 60,
            StandardLaborRatePerHour: 350m,
            RequiresSpareParts: false,
            IsMandatorySecurityPoint: true,
            RequiredParts: null
        ));
        taskRes.IsSuccess.Should().BeTrue();

        var startRes = await service.StartTaskTimeLogAsync(new StartWorkshopTaskTimeLogRequest(
            WorkOrderId: 101,
            WorkOrderFolio: "ORD-2026-0001",
            WorkshopStandardTaskId: taskRes.Value.Id,
            MechanicEmployeeId: 44,
            MechanicEmployeeNumber: "MEC-044",
            MechanicName: "Carlos Méndez (Mecánico A)",
            AssistantMechanicName: "Luis Soto (Ayudante)",
            DiagnosticNotes: "Inicio de servicio de frenos"
        ));
        startRes.IsSuccess.Should().BeTrue();
        startRes.Value.TaskStatus.Should().Be(WorkshopTaskStatus.EnProceso);

        var logEntity = await context.WorkshopMechanicTimeLogs.FindAsync(startRes.Value.Id);
        logEntity.Should().NotBeNull();
        logEntity!.StartDateTimeUtc = DateTime.UtcNow.AddMinutes(-50);
        await context.SaveChangesAsync();

        var finishRes = await service.FinishTaskTimeLogAsync(startRes.Value.Id, new FinishWorkshopTaskTimeLogRequest(
            TaskStatus: WorkshopTaskStatus.Terminado,
            DiagnosticNotes: "Balatas ajustadas a 1/2 pulgada, prueba de presión satisfactoria"
        ));

        finishRes.IsSuccess.Should().BeTrue();
        finishRes.Value.TaskStatus.Should().Be(WorkshopTaskStatus.Terminado);
        finishRes.Value.StandardMinutesAllocated.Should().Be(60);
        finishRes.Value.ActualMinutesElapsed.Should().Be(50);
        finishRes.Value.EfficiencyPercentage.Should().Be(120.00m);
    }
}
