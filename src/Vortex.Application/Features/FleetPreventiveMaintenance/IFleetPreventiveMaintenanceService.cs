using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetPreventiveMaintenance;

public interface IFleetPreventiveMaintenanceService
{

    Task<Result<PreventiveMaintenanceKpiDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<MechanicalSystemDto>>> GetMechanicalSystemsAsync(int companyId, CancellationToken ct = default);
    Task<Result<MechanicalSystemDto>> CreateMechanicalSystemAsync(int companyId, CreateMechanicalSystemDto dto, CancellationToken ct = default);

    Task<Result<List<PreventiveClassificationDto>>> GetClassificationsAsync(int companyId, CancellationToken ct = default);
    Task<Result<PreventiveClassificationDto>> CreateClassificationAsync(int companyId, CreatePreventiveClassificationDto dto, CancellationToken ct = default);

    Task<Result<List<PreventivePlanDto>>> GetPreventivePlansAsync(int companyId, CancellationToken ct = default);
    Task<Result<PreventivePlanDto>> GetPlanByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<PreventivePlanDto>> CreatePreventivePlanAsync(int companyId, CreatePreventivePlanDto dto, CancellationToken ct = default);
    Task<Result<PreventivePlanTaskDto>> CreateTaskToPlanAsync(int companyId, CreatePlanTaskDto dto, CancellationToken ct = default);

    Task<Result<List<VehiclePreventiveAssignmentDto>>> GetVehicleAssignmentsAsync(int companyId, CancellationToken ct = default);
    Task<Result<VehiclePreventiveAssignmentDto>> AssignPlanToVehicleAsync(int companyId, CreateVehicleAssignmentDto dto, CancellationToken ct = default);

    Task<Result<List<PreventiveServiceForecastDto>>> GetServiceForecastsAsync(int companyId, string? alertStatus = null, CancellationToken ct = default);
    Task<Result<PreventiveServiceForecastDto>> UpdateVehicleOdometerAndForecastAsync(int companyId, int vehicleId, int newOdometerKms, CancellationToken ct = default);

    Task<Result<List<WorkshopAppointmentDto>>> GetAppointmentsAsync(int companyId, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken ct = default);
    Task<Result<WorkshopAppointmentDto>> ScheduleAppointmentAsync(int companyId, CreateWorkshopAppointmentDto dto, CancellationToken ct = default);
    Task<Result<WorkshopAppointmentDto>> UpdateAppointmentStatusAsync(int id, int companyId, string newStatus, CancellationToken ct = default);
    Task<Result<LegacyWorkshopAppointmentResultDto>> GetWorkshopAppointmentByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<LegacyWorkshopAppointmentResultDto>> UpdateWorkshopAppointmentScheduleAsync(int companyId, UpdateWorkshopAppointmentScheduleRequest request, string user, CancellationToken ct = default);

    Task<Result<List<WorkshopNoticeOfFaultDto>>> GetFaultNoticesAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<WorkshopNoticeOfFaultDto>> ReportNoticeOfFaultAsync(int companyId, CreateWorkshopNoticeOfFaultDto dto, CancellationToken ct = default);
    Task<Result<WorkshopNoticeOfFaultDto>> UpdateFaultNoticeStatusAsync(int id, int companyId, string newStatus, int? workOrderId = null, CancellationToken ct = default);

    Task<Result<List<MaintenanceBillableOrderDto>>> GetBillableOrdersAsync(int companyId, string? billingStatus = null, CancellationToken ct = default);
    Task<Result<MaintenanceBillableOrderDto>> CreateBillableOrderAsync(int companyId, CreateMaintenanceBillableOrderDto dto, CancellationToken ct = default);
    Task<Result<MaintenanceAssociatedPartDto>> CreateAssociatedPartAsync(int companyId, AddAssociatedPartDto dto, CancellationToken ct = default);
    Task<Result<MaintenanceBillableOrderDto>> AuthorizeAndBillOrderAsync(int id, int companyId, string? satUuid = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<OperationsIncidentCatalogDto>>> GetOperationsIncidentsCatalogAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<OperationsIncidentCatalogDto>> GetOperationsIncidentCatalogByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<OperationsIncidentCatalogDto>> SaveOperationsIncidentCatalogAsync(int companyId, SaveOperationsIncidentCatalogRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteOperationsIncidentCatalogAsync(int id, int companyId, string? user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<OperationsIncidentTypeLegacyDto>>> ListOperationsIncidentTypesLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<OperationsIncidentTypeLegacyDto>> GetOperationsIncidentTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<OperationsIncidentTypeLegacyDto>> SaveOperationsIncidentTypeLegacyAsync(int companyId, SaveOperationsIncidentTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteOperationsIncidentTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<NoticeOfFaultLegacyDto>>> GetNoticesOfFaultLegacyAsync(int companyId, int? vehicleId = null, string? filter = null, CancellationToken ct = default);
    Task<Result<NoticeOfFaultLegacyDto>> GetNoticeOfFaultLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<NoticeOfFaultLegacyDto>> SaveNoticeOfFaultLegacyAsync(int companyId, SaveNoticeOfFaultLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteNoticeOfFaultLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);
    Task<Result<NoticeOfFaultLegacyDto>> SendNoticeOfFaultEmailLegacyAsync(int id, int companyId, string? user, CancellationToken ct = default);

    Task<Result<PreventiveMaintenanceOperationResultDto>> SavePreventiveMaintenanceHeaderLegacyAsync(SavePreventiveMaintenanceHeaderLegacyDto request, CancellationToken ct = default);
    Task<Result<PreventiveMaintenanceHeaderLegacyDto>> GetPreventiveMaintenanceHeaderByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeletePreventiveMaintenanceHeaderLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<PreventiveMaintenanceOperationResultDto>> AddPreventiveMaintenanceDetailLegacyAsync(SavePreventiveMaintenanceDetailLegacyDto request, CancellationToken ct = default);
    Task<Result<string>> DeletePreventiveMaintenanceDetailLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<PreventiveMonitoringDateKmLegacyDto>> GetPreventiveMonitoringDateKmsLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<PreventiveMonitoringDateKmLegacyDto>> SavePreventiveMonitoringDateKmsLegacyAsync(int companyId, SavePreventiveMonitoringDateKmLegacyRequest request, string user, CancellationToken ct = default);

    // Sub-lot D-01.187: L1004 brwprogramaciontareas.aspx & L1006 brwPronosticoPreventivoCalendario.aspx
    Task<Result<IReadOnlyList<PreventiveTaskScheduleItemLegacyDto>>> QueryPreventiveTaskScheduleLegacyAsync(int companyId, int? planId = null, int? vehicleId = null, string? search = null, CancellationToken ct = default);
    Task<Result<PreventiveCalendarMonthResultLegacyDto>> QueryPreventiveCalendarMonitorLegacyAsync(int companyId, int year, int month, DateTime? selectedDateUtc = null, int? vehicleId = null, CancellationToken ct = default);
}
