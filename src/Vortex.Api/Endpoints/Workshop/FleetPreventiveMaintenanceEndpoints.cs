using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetPreventiveMaintenance;
using Vortex.Application.Tenancy;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class FleetPreventiveMaintenanceEndpoints
{
    public static IEndpointRouteBuilder MapFleetPreventiveMaintenanceEndpoints(this IEndpointRouteBuilder app)
    {
        var mttoGroup = app.MapGroup("/api/v1/fleet-maintenance")
            .WithTags("FleetPreventiveMaintenance")
            .RequireRateLimiting("fixed");

        mttoGroup.MapGet("/kpi-summary", async (
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetKpiSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetKpiSummary");

        mttoGroup.MapGet("/systems", async (
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetMechanicalSystemsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetMechanicalSystems");

        mttoGroup.MapPost("/systems", async (
            CreateMechanicalSystemDto request,
            int? companyId,
            IValidator<CreateMechanicalSystemDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateMechanicalSystemAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/systems/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_CreateMechanicalSystem");

        mttoGroup.MapGet("/classifications", async (
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetClassificationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetClassifications");

        mttoGroup.MapPost("/classifications", async (
            CreatePreventiveClassificationDto request,
            int? companyId,
            IValidator<CreatePreventiveClassificationDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateClassificationAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/classifications/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_CreateClassification");

        mttoGroup.MapGet("/plans", async (
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetPreventivePlansAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetPreventivePlans");

        mttoGroup.MapGet("/plans/{id:int}", async (
            int id,
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetPlanByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("FleetMtto_GetPlanById");

        mttoGroup.MapPost("/plans", async (
            CreatePreventivePlanDto request,
            int? companyId,
            IValidator<CreatePreventivePlanDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreatePreventivePlanAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/plans/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_CreatePreventivePlan");

        mttoGroup.MapPost("/plans/{id:int}/tasks", async (
            int id,
            CreatePlanTaskDto request,
            int? companyId,
            IValidator<CreatePlanTaskDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var effectiveReq = request with { PlanId = id };
            var val = await validator.ValidateAsync(effectiveReq, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateTaskToPlanAsync(cid, effectiveReq, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/plans/{id}/tasks/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_AddTaskToPlan");

        mttoGroup.MapGet("/vehicle-assignments", async (
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetVehicleAssignmentsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetVehicleAssignments");

        mttoGroup.MapPost("/vehicle-assignments", async (
            CreateVehicleAssignmentDto request,
            int? companyId,
            IValidator<CreateVehicleAssignmentDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.AssignPlanToVehicleAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/vehicle-assignments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_AssignPlanToVehicle");

        mttoGroup.MapGet("/forecasts", async (
            int? companyId,
            string? alertStatus,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetServiceForecastsAsync(cid, alertStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetServiceForecasts");

        mttoGroup.MapPost("/forecasts/update-odometer", async (
            int vehicleId,
            int newOdometerKms,
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.UpdateVehicleOdometerAndForecastAsync(cid, vehicleId, newOdometerKms, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_UpdateVehicleOdometerAndForecast");

        mttoGroup.MapGet("/appointments", async (
            int? companyId,
            DateTime? fromDate,
            DateTime? toDate,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetAppointmentsAsync(cid, fromDate, toDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetAppointments");

        mttoGroup.MapPost("/appointments", async (
            CreateWorkshopAppointmentDto request,
            int? companyId,
            IValidator<CreateWorkshopAppointmentDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.ScheduleAppointmentAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/appointments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_ScheduleAppointment");

        mttoGroup.MapPut("/appointments/{id:int}/status", async (
            int id,
            string newStatus,
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.UpdateAppointmentStatusAsync(id, cid, newStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_UpdateAppointmentStatus");

        mttoGroup.MapGet("/fault-notices", async (
            int? companyId,
            string? status,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFaultNoticesAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetFaultNotices");

        mttoGroup.MapPost("/fault-notices", async (
            CreateWorkshopNoticeOfFaultDto request,
            int? companyId,
            IValidator<CreateWorkshopNoticeOfFaultDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.ReportNoticeOfFaultAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/fault-notices/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_ReportNoticeOfFault");

        mttoGroup.MapPut("/fault-notices/{id:int}/status", async (
            int id,
            string newStatus,
            int? workOrderId,
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.UpdateFaultNoticeStatusAsync(id, cid, newStatus, workOrderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_UpdateFaultNoticeStatus");

        mttoGroup.MapGet("/billable-orders", async (
            int? companyId,
            string? billingStatus,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetBillableOrdersAsync(cid, billingStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_GetBillableOrders");

        mttoGroup.MapPost("/billable-orders", async (
            CreateMaintenanceBillableOrderDto request,
            int? companyId,
            IValidator<CreateMaintenanceBillableOrderDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateBillableOrderAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/billable-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_CreateBillableOrder");

        mttoGroup.MapPost("/billable-orders/{id:int}/parts", async (
            int id,
            AddAssociatedPartDto request,
            int? companyId,
            IValidator<AddAssociatedPartDto> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var effectiveReq = request with { BillableOrderId = id };
            var val = await validator.ValidateAsync(effectiveReq, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateAssociatedPartAsync(cid, effectiveReq, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-maintenance/billable-orders/{id}/parts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_AddAssociatedPart");

        mttoGroup.MapPost("/billable-orders/{id:int}/authorize-and-bill", async (
            int id,
            string? satUuid,
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.AuthorizeAndBillOrderAsync(id, cid, satUuid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FleetMtto_AuthorizeAndBillOrder");

        MapAppointmentsLegacyParity(mttoGroup);
        MapAvisoPrevioLegacyParity(mttoGroup);
        MapPreventiveCatalogLegacyParityEndpoints(mttoGroup);
        MapPreventiveDateKmsLegacyParityEndpoints(mttoGroup);
        MapD01106OperationsIncidentTypesLegacyParity(mttoGroup);
        MapD01187CalendarAndTasksLegacyParity(mttoGroup);

        return app;
    }
}
