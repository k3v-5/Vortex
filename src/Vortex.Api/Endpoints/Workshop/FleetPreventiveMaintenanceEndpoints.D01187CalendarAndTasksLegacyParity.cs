using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.FleetPreventiveMaintenance;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class FleetPreventiveMaintenanceEndpoints
{
    private static void MapD01187CalendarAndTasksLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/task-scheduling", async (
            [FromQuery] int? planId,
            [FromQuery] int? vehicleId,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPreventiveTaskScheduleLegacyAsync(cid, planId, vehicleId, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("FleetMtto_D01187TaskSchedule");

        group.MapGet("/legacy/preventive-calendar", async (
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] DateTime? selectedDateUtc,
            [FromQuery] int? vehicleId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var today = DateTime.UtcNow.Date;
            var res = await service.QueryPreventiveCalendarMonitorLegacyAsync(
                cid, year ?? today.Year, month ?? today.Month, selectedDateUtc, vehicleId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("FleetMtto_D01187PreventiveCalendar");
    }
}
