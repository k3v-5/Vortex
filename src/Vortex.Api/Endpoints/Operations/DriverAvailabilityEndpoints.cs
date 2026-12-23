using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class DriverAvailabilityEndpoints
{
    public static IEndpointRouteBuilder MapDriverAvailabilityEndpoints(this IEndpointRouteBuilder app)
    {
        var driverAvailabilityGroup = app.MapGroup("/api/v1/driver-availability").WithTags("Driver Shift, Rest and Availability");

        driverAvailabilityGroup.MapGet("/kpis", async (int? companyId, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetAvailabilityKpisAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetKpis");

        driverAvailabilityGroup.MapGet("/daily", async (int? companyId, DateTime? date, string? status, int? cellId, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetDailyAvailabilityRecordsAsync(ResolveCompanyId(companyId, tenantContext), date, status, cellId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetDailyRecords");

        driverAvailabilityGroup.MapPost("/daily", async (RegisterDriverDailyAvailabilityRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.CreateDailyAvailabilityAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/driver-availability/daily/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_RegisterDailyRecord");

        driverAvailabilityGroup.MapGet("/rest-cycles", async (int? companyId, int? driverId, bool? onlyViolations, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetRestCyclesAsync(ResolveCompanyId(companyId, tenantContext), driverId, onlyViolations, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetRestCycles");

        driverAvailabilityGroup.MapPost("/rest-cycles/evaluate", async (EvaluateDriverRestCycleRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.EvaluateRestCycleAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/driver-availability/rest-cycles/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_EvaluateRestCycle");

        driverAvailabilityGroup.MapGet("/absences", async (int? companyId, string? status, string? absenceType, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetAbsenceIncidentsAsync(ResolveCompanyId(companyId, tenantContext), status, absenceType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetAbsences");

        driverAvailabilityGroup.MapPost("/absences", async (RegisterDriverAbsenceIncidentRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.CreateAbsenceIncidentAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/driver-availability/absences/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_RegisterAbsence");

        driverAvailabilityGroup.MapPost("/absences/approve", async (ApproveDriverAbsenceIncidentRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.ApproveAbsenceIncidentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_ApproveAbsence");

        driverAvailabilityGroup.MapGet("/cells", async (int? companyId, bool? onlyActive, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetWorkCellsAsync(ResolveCompanyId(companyId, tenantContext), onlyActive ?? true, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetCells");

        driverAvailabilityGroup.MapPost("/cells", async (CreateOperationalWorkCellRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.CreateWorkCellAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/driver-availability/cells/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_CreateCell");

        driverAvailabilityGroup.MapGet("/cells/{cellId:int}/assignments", async (int cellId, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetCellAssignmentsAsync(cellId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetCellAssignments");

        driverAvailabilityGroup.MapPost("/cells/assign", async (AssignDriverToCellRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.AssignDriverToCellAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/driver-availability/cells/assignments/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_AssignDriverToCell");

        driverAvailabilityGroup.MapGet("/schedules", async (int? companyId, int? year, int? week, int? driverId, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.GetWeeklySchedulesAsync(ResolveCompanyId(companyId, tenantContext), year, week, driverId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetSchedules");

        driverAvailabilityGroup.MapPost("/schedules", async (CreateDriverWeeklyShiftScheduleRequest request, ITenantContext tenantContext, IDriverShiftAndAvailabilityService service, CancellationToken ct) =>
        {
            var result = await service.CreateWeeklyScheduleAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/driver-availability/schedules/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_CreateSchedule");

        MapAbsenceTypesLegacyParity(driverAvailabilityGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
