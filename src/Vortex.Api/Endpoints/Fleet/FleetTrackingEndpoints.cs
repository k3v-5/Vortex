using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Telemetry.DTOs;
using Vortex.Application.Features.Telemetry.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class FleetTrackingEndpoints
{
    public static IEndpointRouteBuilder MapFleetTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var telemetryGroup = app.MapGroup("/api/v1/telemetry").WithTags("Telemetry & Fleet Tracking");

        telemetryGroup.MapGet("/fleet-live", async (
            int? companyId,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFleetLiveSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFleetLiveSummary");

        telemetryGroup.MapGet("/units/{unitId:int}/history", async (
            int unitId,
            int? companyId,
            int? limit,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetUnitHistoryAsync(cid, unitId, limit ?? 50, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetUnitHistory");

        telemetryGroup.MapPost("/fixes", async (
            int? companyId,
            RecordPositionFixRequest request,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePositionFixAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/telemetry/fixes/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RecordPositionFix");

        telemetryGroup.MapGet("/geofences", async (
            int? companyId,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetGeofencesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetGeofences");

        telemetryGroup.MapPost("/geofences", async (
            int? companyId,
            CreateGeofenceRequest request,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateGeofenceAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/telemetry/geofences/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateGeofence");

        telemetryGroup.MapGet("/alerts", async (
            int? companyId,
            bool? unacknowledgedOnly,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAlertsAsync(cid, unacknowledgedOnly ?? false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTelemetryAlerts");

        telemetryGroup.MapPost("/alerts/ack", async (
            AcknowledgeAlertRequest request,
            int? companyId,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AcknowledgeAlertAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { acknowledged = true }) : Results.BadRequest(result);
        }).WithName("AcknowledgeAlert");

        telemetryGroup.MapPost("/simulate-pulse", async (
            int unitId,
            int? companyId,
            double? deltaSpeed,
            bool? triggerPanic,
            ITenantContext tenantContext, ITelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculatePulseAsync(cid, unitId, deltaSpeed ?? 0.0, triggerPanic ?? false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SimulateTelemetryPulse");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
