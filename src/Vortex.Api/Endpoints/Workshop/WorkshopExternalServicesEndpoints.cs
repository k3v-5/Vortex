using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopExternalServicesEndpoints
{
    public static IEndpointRouteBuilder MapWorkshopExternalServicesEndpoints(this IEndpointRouteBuilder app)
    {
        var workshopExternalServicesGroup = app.MapGroup("/api/v1/workshop-external-services")
            .WithTags("WorkshopExternalServices");

        workshopExternalServicesGroup.MapGet("/dashboard-summary", async (IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_GetDashboardSummary");

        workshopExternalServicesGroup.MapGet("/external-orders", async (string? status, string? vendorRfc, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetExternalWorkOrdersAsync(status, vendorRfc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_GetExternalWorkOrders");

        workshopExternalServicesGroup.MapGet("/external-orders/{id:int}", async (int id, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetExternalWorkOrderByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("WorkshopExternal_GetExternalWorkOrderById");

        workshopExternalServicesGroup.MapPost("/external-orders", async (CreateExternalRepairWorkOrderDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.CreateExternalWorkOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-external-services/external-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_CreateExternalWorkOrder");

        workshopExternalServicesGroup.MapPost("/external-orders/authorize", async (AuthorizeExternalWorkOrderDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeExternalWorkOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_AuthorizeExternalWorkOrder");

        workshopExternalServicesGroup.MapPost("/external-orders/complete", async (CompleteExternalWorkOrderDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.CompleteExternalWorkOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_CompleteExternalWorkOrder");

        workshopExternalServicesGroup.MapGet("/appointments", async (string? status, int? workshopId, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetAppointmentsAsync(status, workshopId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_GetAppointments");

        workshopExternalServicesGroup.MapPost("/appointments", async (CreateShopBayAppointmentDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.CreateAppointmentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-external-services/appointments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_CreateAppointment");

        workshopExternalServicesGroup.MapPost("/appointments/confirm", async (ConfirmShopBayAppointmentDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.ConfirmAppointmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_ConfirmAppointment");

        workshopExternalServicesGroup.MapPost("/appointments/receive", async (ReceiveUnitAtShopBayDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.ReceiveUnitAtShopBayAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_ReceiveUnitAtShopBay");

        workshopExternalServicesGroup.MapGet("/preventative-schedules", async (string? status, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetPreventativeSchedulesAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_GetPreventativeSchedules");

        workshopExternalServicesGroup.MapPost("/preventative-schedules", async (CreatePreventativeScheduleDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.CreatePreventativeScheduleAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-external-services/preventative-schedules/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_CreatePreventativeSchedule");

        workshopExternalServicesGroup.MapPost("/preventative-schedules/odometer", async (UpdateOdometerPreventativeDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.UpdateOdometerPreventativeAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_UpdateOdometerPreventative");

        workshopExternalServicesGroup.MapGet("/tasks", async (string? systemCode, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetMaintenanceTasksAsync(systemCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_GetMaintenanceTasks");

        workshopExternalServicesGroup.MapPost("/tasks", async (CreateMaintenanceTaskStandardDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.CreateMaintenanceTaskAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-external-services/tasks/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_CreateMaintenanceTask");

        workshopExternalServicesGroup.MapGet("/tasks/{taskId:int}/supplies", async (int taskId, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.GetTaskSuppliesAsync(taskId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_GetTaskSupplies");

        workshopExternalServicesGroup.MapPost("/tasks/supplies", async (CreateTaskRequiredSupplyDto request, IWorkshopExternalServicesService service, CancellationToken ct) =>
        {
            var result = await service.CreateTaskSupplyAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-external-services/tasks/supplies/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("WorkshopExternal_CreateTaskSupply");

        MapExternalMaintenanceInvoicesLegacyParity(workshopExternalServicesGroup);
        MapTaskSuppliesLegacyParity(workshopExternalServicesGroup);
        MapTaskActionSuppliesLegacyParity(workshopExternalServicesGroup);
        MapServiceCatalogLegacyParity(workshopExternalServicesGroup);

        return app;
    }
}
