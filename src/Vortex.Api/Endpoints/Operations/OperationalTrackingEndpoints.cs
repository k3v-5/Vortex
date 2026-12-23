namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Application.Features.OperationalTracking.Services;
using Vortex.Application.Tenancy;

public static class OperationalTrackingEndpoints
{
    public static IEndpointRouteBuilder MapOperationalTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var operationalTrackingGroup = app.MapGroup("/api/v1/tracking/operational")
            .WithTags("Operational Tracking & Trip Logs");

        operationalTrackingGroup.MapGet("/trips", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetActiveTripLogsAsync(cid, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_GetActiveTripLogs");

        operationalTrackingGroup.MapGet("/trips/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTripLogDetailAsync(id, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_GetTripLogDetail");

        operationalTrackingGroup.MapPost("/trips", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateTripLogRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? request.CompanyId;
            var reqWithCid = request with { CompanyId = cid };
            var result = await service.CreateTripLogAsync(reqWithCid, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_CreateTripLog");

        operationalTrackingGroup.MapPost("/checkpoints", async (
            AddTripCheckpointRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCheckpointAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_AddCheckpoint");

        operationalTrackingGroup.MapPost("/observations", async (
            AddTripObservationRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateObservationAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_AddObservation");

        operationalTrackingGroup.MapPut("/observations/{id:int}/resolve", async (
            int id,
            string? resolutionNotes,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.ResolveObservationAsync(id, resolutionNotes ?? "Resuelto", ct);
            return ToHttpResult(result);
        }).WithName("Tracking_ResolveObservation");

        operationalTrackingGroup.MapPost("/deviations", async (
            RecordRouteDeviationRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRouteDeviationAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_RecordRouteDeviation");

        operationalTrackingGroup.MapPost("/truncate", async (
            TruncateRouteRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.TruncateRouteAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_TruncateRoute");

        operationalTrackingGroup.MapPost("/finish", async (
            FinishRouteRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.FinishRouteAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_FinishRoute");

        operationalTrackingGroup.MapPut("/loading", async (
            UpdateLoadingStatusRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateLoadingStatusAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_UpdateLoadingStatus");

        operationalTrackingGroup.MapPut("/unloading", async (
            UpdateUnloadingStatusRequest request,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateUnloadingStatusAsync(request, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_UpdateUnloadingStatus");

        operationalTrackingGroup.MapGet("/summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IOperationalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTrackingSummaryAsync(cid, ct);
            return ToHttpResult(result);
        }).WithName("Tracking_GetTrackingSummary");

        operationalTrackingGroup.MapGet("/lookups/{category}", (string category) =>
        {
            var cat = (category ?? string.Empty).Trim().ToUpperInvariant();
            object items = cat switch
            {
                "EVENT_TYPES" => new[] { new { code = "LLEGADA_CLIENTE", name = "Llegada a Cliente" }, new { code = "CARGA", name = "Inicio de Carga" }, new { code = "DESCARGA", name = "Descarga" }, new { code = "CRUCE_CASETA", name = "Cruce de Caseta" }, new { code = "PERNOCTA", name = "Pernocta" } },
                "OBSERVATION_CATEGORIES" => new[] { new { code = "TRAFICO", name = "Tráfico / Retraso" }, new { code = "MECANICA", name = "Falla Mecánica" }, new { code = "SEGURIDAD", name = "Alerta de Seguridad" }, new { code = "CLIENTE", name = "Incidencia en Cliente" } },
                "URGENCY_LEVELS" => new[] { new { code = "BAJA", name = "Baja" }, new { code = "MEDIA", name = "Media" }, new { code = "ALTA", name = "Alta" }, new { code = "CRITICA", name = "Crítica" } },
                _ => new[] { new { code = "GENERAL", name = "General" } }
            };
            return Results.Ok(items);
        }).WithName("Tracking_GetLookups");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static IResult ToHttpResult<T>(Vortex.Common.Results.Result<T> result) =>
        result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
}
