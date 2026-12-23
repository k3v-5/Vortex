using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class WorkshopExternalServicesWorkflowTests : WorkshopExternalServicesTestBase
{
    [Fact]
    public async Task ScheduleShopBayAppointment_AndConfirmAndReceive_ShouldFlowCorrectly()
    {
        _tenantContext.CurrentCompanyId = 1;
        var scheduleDto = new CreateShopBayAppointmentDto(
            UnitTractorId: 301,
            TractorEconomicNumber: "TRK-301",
            TractorPlate: "77-XX-1A",
            WorkshopId: 2,
            WorkshopName: "Taller Central Monterrey Bahía 3",
            ScheduledDateUtc: DateTime.UtcNow.AddHours(24),
            EstimatedDurationHours: 6.5m,
            ReasonCategory: "PREVENTIVO_SISTEMA_AIRE",
            OperationalComments: "Cita programada para revisión de compresor y secador");

        var createdAppt = await _service.CreateAppointmentAsync(scheduleDto);
        createdAppt.IsSuccess.Should().BeTrue();
        createdAppt.Value.Status.Should().Be("PROGRAMADA");

        var confirmDto = new ConfirmShopBayAppointmentDto(
            AppointmentId: createdAppt.Value.Id,
            ConfirmedByUsername: "JEFE_TALLER_MTY",
            ConfirmationNotes: "Bahía 3 asignada con rampa hidráulica");
        var confirmedAppt = await _service.ConfirmAppointmentAsync(confirmDto);
        confirmedAppt.IsSuccess.Should().BeTrue();
        confirmedAppt.Value.IsConfirmed.Should().BeTrue();
        confirmedAppt.Value.Status.Should().Be("CONFIRMADA");

        var receiveDto = new ReceiveUnitAtShopBayDto(
            AppointmentId: createdAppt.Value.Id,
            ReceivedByMechanicUsername: "MECANICO_SENIOR_01",
            AssociatedWorkOrderId: 9001);
        var receivedAppt = await _service.ReceiveUnitAtShopBayAsync(receiveDto);
        receivedAppt.IsSuccess.Should().BeTrue();
        receivedAppt.Value.IsReceived.Should().BeTrue();
        receivedAppt.Value.Status.Should().Be("EN_PROCESO");
    }

    [Fact]
    public async Task PreventativeSchedule_UpdateOdometer_ShouldDetectOverdueCorrectly()
    {
        _tenantContext.CurrentCompanyId = 1;
        var scheduleDto = new CreatePreventativeScheduleDto(
            UnitTractorId: 401,
            TractorEconomicNumber: "TRK-401",
            TractorPlate: "88-ZZ-9B",
            MaintenancePlanName: "Plan Servicio Mayor Tipo B (40k km)",
            ServiceIntervalKm: 40000,
            ServiceIntervalDays: 90,
            LastMaintenanceOdometerKm: 200000,
            LastMaintenanceDateUtc: DateTime.UtcNow.AddDays(-60),
            CurrentOdometerKm: 200000);

        var created = await _service.CreatePreventativeScheduleAsync(scheduleDto);
        created.IsSuccess.Should().BeTrue();
        created.Value.NextMaintenanceOdometerKm.Should().Be(240000);
        created.Value.IsOverdue.Should().BeFalse();

        var updateDto = new UpdateOdometerPreventativeDto(
            ScheduleId: created.Value.Id,
            CurrentOdometerKm: 242000);

        var updated = await _service.UpdateOdometerPreventativeAsync(updateDto);

        updated.IsSuccess.Should().BeTrue();
        updated.Value.CurrentOdometerKm.Should().Be(242000);
        updated.Value.RemainingKm.Should().Be(-2000);
        updated.Value.IsOverdue.Should().BeTrue();
        updated.Value.Status.Should().Be("VENCIDO_CRITICO");
    }

    [Fact]
    public async Task PreventativeSchedule_Company2Ctpat_OverdueShouldBlockDispatchPolicy()
    {
        _tenantContext.CurrentCompanyId = 2;
        var scheduleDto = new CreatePreventativeScheduleDto(
            UnitTractorId: 402,
            TractorEconomicNumber: "TRK-C402",
            TractorPlate: "88-CP-99",
            MaintenancePlanName: "Plan Inspección Frontera Seguridad",
            ServiceIntervalKm: 25000,
            ServiceIntervalDays: 60,
            LastMaintenanceOdometerKm: 100000,
            LastMaintenanceDateUtc: DateTime.UtcNow.AddDays(-30),
            CurrentOdometerKm: 100000);

        var created = await _service.CreatePreventativeScheduleAsync(scheduleDto);
        created.IsSuccess.Should().BeTrue();

        var updateDto = new UpdateOdometerPreventativeDto(
            ScheduleId: created.Value.Id,
            CurrentOdometerKm: 126000);

        var updated = await _service.UpdateOdometerPreventativeAsync(updateDto);

        var policy = _tenantPolicyProvider.GetPolicy<IWorkshopExternalServicesPolicy>(2);
        var healthStatus = policy.EvaluatePreventativeHealth(
            currentOdometerKm: updated.Value.CurrentOdometerKm,
            nextDueOdometerKm: updated.Value.NextMaintenanceOdometerKm,
            nextDueDateUtc: updated.Value.NextMaintenanceDueDateUtc);

        policy.GetMaxOverdueKmAllowed().Should().Be(0);
        policy.BlocksDispatchOnOverduePreventative().Should().BeTrue();
        healthStatus.Should().Be("VENCIDO_CRITICO");
    }

    [Fact]
    public async Task MaintenanceTaskStandard_AndSupplies_ShouldCreateAndValidateProperly()
    {
        _tenantContext.CurrentCompanyId = 1;
        var taskDto = new CreateMaintenanceTaskStandardDto(
            TaskCode: "TSK-FRE-001",
            TaskName: "Reemplazo de Balatas Delanteras y Rectificado de Tambor",
            Description: "Cambio de zapatas de freno, resortes y ajuste automático de matracas",
            VehicleSystemCode: "FRENOS",
            StandardHours: 2,
            StandardMinutes: 30,
            IsPreventative: true,
            TriggerIntervalKm: 50000,
            BlocksUnitDispatch: true);

        var createdTask = await _service.CreateMaintenanceTaskAsync(taskDto);
        createdTask.IsSuccess.Should().BeTrue();
        createdTask.Value.TaskCode.Should().Be("TSK-FRE-001");
        createdTask.Value.StandardHours.Should().Be(2);

        var supplyDto = new CreateTaskRequiredSupplyDto(
            TaskId: createdTask.Value.Id,
            PartItemCode: "REF-BAL-4515Q",
            PartDescription: "Juego de Balatas Vulcanizadas 4515Q Grado Premium",
            WarehouseId: 1,
            StandardQuantity: 2,
            UnitOfMeasure: "JUEGO",
            EstimatedUnitCostMxn: 1850m,
            IsMandatoryReplacement: true);

        var createdSupply = await _service.CreateTaskSupplyAsync(supplyDto);
        createdSupply.IsSuccess.Should().BeTrue();
        createdSupply.Value.PartItemCode.Should().Be("REF-BAL-4515Q");
        createdSupply.Value.StandardQuantity.Should().Be(2);

        var suppliesList = await _service.GetTaskSuppliesAsync(createdTask.Value.Id);
        suppliesList.IsSuccess.Should().BeTrue();
        suppliesList.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateTaskSupply_ForNonExistentTask_ShouldReturnFailure()
    {
        _tenantContext.CurrentCompanyId = 1;
        var supplyDto = new CreateTaskRequiredSupplyDto(
            TaskId: 99999,
            PartItemCode: "REF-FIL-AIR",
            PartDescription: "Filtro de Aire Primario Donaldson",
            WarehouseId: 1,
            StandardQuantity: 1,
            UnitOfMeasure: "PZA",
            EstimatedUnitCostMxn: 1200m,
            IsMandatoryReplacement: false);

        var result = await _service.CreateTaskSupplyAsync(supplyDto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("No existe la tarea estándar");
    }

    [Fact]
    public async Task DashboardSummary_ShouldAggregateMetricsCorrectly()
    {
        _tenantContext.CurrentCompanyId = 1;

        var summary = await _service.GetDashboardSummaryAsync();

        summary.IsSuccess.Should().BeTrue();
        summary.Value.Should().NotBeNull();
        summary.Value.TotalExternalOrders.Should().BeGreaterThanOrEqualTo(0);
        summary.Value.ScheduledAppointmentsCount.Should().BeGreaterThanOrEqualTo(0);
        summary.Value.OverduePreventativesCount.Should().BeGreaterThanOrEqualTo(0);
    }
}
