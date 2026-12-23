using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Tenancy;
using WorkshopMgmt = Vortex.Application.Features.Workshop;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    public static IEndpointRouteBuilder MapWorkshopManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var workshopGroup = app.MapGroup("/api/v1/workshop").WithTags("WorkshopManagement");

        workshopGroup.MapGet("/routines", async (int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetRoutinePlansAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetRoutines");

        workshopGroup.MapPost("/routines", async (WorkshopMgmt.CreateMaintenanceRoutinePlanRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateRoutinePlanAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/routines/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_CreateRoutine");

        workshopGroup.MapGet("/routines/{id:int}", async (int id, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetRoutinePlanByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Workshop_GetRoutineById");

        workshopGroup.MapGet("/tasks", async (int? companyId, int? routinePlanId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetStandardTasksAsync(effectiveCompanyId, routinePlanId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetTasks");

        workshopGroup.MapPost("/tasks", async (WorkshopMgmt.CreateWorkshopStandardTaskRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateStandardTaskAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/tasks/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_CreateTask");

        workshopGroup.MapGet("/tasks/{id:int}", async (int id, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetStandardTaskByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Workshop_GetTaskById");

        workshopGroup.MapPut("/tasks/{id:int}", async (int id, WorkshopMgmt.UpdateWorkshopStandardTaskRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.UpdateStandardTaskAsync(id, request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_UpdateTask");

        workshopGroup.MapDelete("/tasks/{id:int}", async (int id, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.DeleteStandardTaskAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(result.Error);
        }).WithName("Workshop_DeleteTask");

        workshopGroup.MapGet("/appointments", async (int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetAppointmentsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetAppointments");

        workshopGroup.MapPost("/appointments", async (WorkshopMgmt.CreateWorkshopAppointmentRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateAppointmentAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/appointments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_CreateAppointment");

        workshopGroup.MapPut("/appointments/{id:int}/status", async (int id, WorkshopMgmt.UpdateWorkshopAppointmentStatusRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.UpdateAppointmentStatusAsync(id, request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_UpdateAppointmentStatus");

        workshopGroup.MapGet("/external-orders", async (int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetExternalOrdersAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetExternalOrders");

        workshopGroup.MapPost("/external-orders", async (WorkshopMgmt.CreateExternalWorkshopOrderRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.CreateExternalOrderAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/external-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_CreateExternalOrder");

        workshopGroup.MapGet("/external-orders/{id:int}", async (int id, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetExternalOrderByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Workshop_GetExternalOrderById");

        workshopGroup.MapPost("/external-orders/{id:int}/authorize", async (int id, WorkshopMgmt.AuthorizeExternalWorkshopOrderRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.AuthorizeExternalOrderAsync(id, request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_AuthorizeExternalOrder");

        workshopGroup.MapPost("/external-orders/{id:int}/receive", async (int id, WorkshopMgmt.ReceiveExternalWorkshopOrderRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.ReceiveExternalOrderAsync(id, request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_ReceiveExternalOrder");

        workshopGroup.MapPost("/time-logs/start", async (WorkshopMgmt.StartWorkshopTaskTimeLogRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.StartTaskTimeLogAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/time-logs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_StartTimeLog");

        workshopGroup.MapPost("/time-logs/{id:int}/finish", async (int id, WorkshopMgmt.FinishWorkshopTaskTimeLogRequest request, int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.FinishTaskTimeLogAsync(id, request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_FinishTimeLog");

        workshopGroup.MapGet("/time-logs/active", async (int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetActiveTimeLogsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetActiveTimeLogs");

        workshopGroup.MapGet("/dashboard-summary", async (int? companyId, WorkshopMgmt.IWorkshopService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetDashboardSummary");

        workshopGroup.MapGet("/technicians/{leadTechnicianId:int}/helpers", async (
            int leadTechnicianId,
            int? companyId,
            WorkshopMgmt.IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.GetTechnicianHelpersAsync(leadTechnicianId, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_GetTechnicianHelpers");

        workshopGroup.MapPost("/technicians/helpers", async (
            WorkshopMgmt.AssignWorkshopHelperRequest request,
            int? companyId,
            WorkshopMgmt.IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.AssignTechnicianHelperAsync(request, effectiveCompanyId, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop/technicians/helpers/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_AssignTechnicianHelper");

        workshopGroup.MapDelete("/technicians/helpers/{id:int}", async (
            int id,
            int? companyId,
            WorkshopMgmt.IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveEffectiveCompanyId(companyId, tenant);
            var result = await service.RemoveTechnicianHelperAssignmentAsync(id, effectiveCompanyId, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Workshop_RemoveTechnicianHelper");

        MapMaintenanceCatalogLegacyParity(workshopGroup);
        MapRecoveredMaterialLegacyParity(workshopGroup);
        MapSystemsAndTasksLegacyParity(workshopGroup);
        MapWorkOrderValidationLegacyParity(workshopGroup);
        MapServicePlacementRequestsLegacyParity(workshopGroup);
        MapWorkshopsAndTasksD01101Parity(workshopGroup);
        MapD01109ServiceTypesLegacyParity(workshopGroup);
        MapD01115InternalSalesLegacyParity(workshopGroup);
        MapD01120ActionPlanAndFixedAssetLegacyParity(workshopGroup);
        MapD01123DollyAndTireWarehouseLegacyParity(workshopGroup);
        MapD01126PneumaticAuditLegacyParity(workshopGroup);
        MapD01139Nom068AndChecklistsLegacyParity(workshopGroup);
        MapD01140WorkshopAppointmentsAndChecklistLegacyParity(workshopGroup);
        MapD01141CompleteChecklistFormLegacyParity(workshopGroup);
        MapD01145MaintenancePdfTemplateLegacyParity(workshopGroup);
        MapD01147AppointmentConfirmationLegacyParity(workshopGroup);
        MapD01148WorkshopReceiptConfirmationLegacyParity(workshopGroup);
        MapD01154PneumaticAirLeakDiagnosticLegacyParity(workshopGroup);
        MapD01161AssignedToolLoansLegacyParity(workshopGroup);
        MapD01162TrailerSuspensionHistoryLegacyParity(workshopGroup);
        MapD01164TrailerAirBrakeInspectionsLegacyParity(workshopGroup);
        MapD01167TiresAndTrailerMaintenanceLegacyParity(workshopGroup);
        MapD01173MasterBitacoraAndOpenOrdersLegacyParity(workshopGroup);
        MapD01177BillableMaintOrdersLegacyParity(workshopGroup);
        MapD01199TrailerBrakeWearReportLegacyParity(workshopGroup);
        MapWave08WorkshopPickEndpoints(workshopGroup);
        MapWave09WorkshopPickEndpoints(workshopGroup);
        MapWave11WorkshopPickEndpoints(workshopGroup);
        MapWave12WorkshopPickEndpoints(workshopGroup);
        MapWave13WorkshopPickEndpoints(workshopGroup);
        MapWave14WorkshopPickEndpoints(workshopGroup);
        MapWave15WorkshopOtherEndpoints(workshopGroup);
        MapWave16WorkshopOtherEndpoints(workshopGroup);
        MapWave18WorkshopOtherEndpoints(workshopGroup);
        MapWave19WorkshopOtherEndpoints(workshopGroup);
        MapWave20WorkshopOtherEndpoints(workshopGroup);
        MapWave21WorkshopOtherEndpoints(workshopGroup);
        MapWave22WorkshopOtherEndpoints(workshopGroup);
        MapWave23WorkshopOtherEndpoints(workshopGroup);
        MapWave24WorkshopOtherEndpoints(workshopGroup);
        MapWave25WorkshopOtherEndpoints(workshopGroup);
        MapWave26WorkshopOtherEndpoints(workshopGroup);

        return app;
    }
    private static int ResolveEffectiveCompanyId(int? companyId, ITenantContext tenant) =>
        companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
}
