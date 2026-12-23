using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class EcmTelematicsEndpoints
{
    public static IEndpointRouteBuilder MapEcmTelematicsEndpoints(this IEndpointRouteBuilder app)
    {
        var ecmTelematicsGroup = app.MapGroup("/api/v1/ecm-telematics").WithTags("ECM Telematics and GPS");

        ecmTelematicsGroup.MapPost("/downloads", async (RegisterEcmDownloadRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.CreateEcmDownloadAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/ecm-telematics/downloads/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_RegisterDownload");

        ecmTelematicsGroup.MapGet("/downloads", async (int? unitId, string? status, int? page, int? pageSize, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetEcmDownloadsAsync(unitId, status, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetDownloads");

        ecmTelematicsGroup.MapGet("/downloads/{id:int}", async (int id, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetEcmDownloadByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("EcmTelematics_GetDownloadById");

        ecmTelematicsGroup.MapPost("/downloads/review", async (ReviewEcmAuditRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.ReviewEcmAuditAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_ReviewAudit");

        ecmTelematicsGroup.MapPost("/downloads/authorize-cost", async (AuthorizeExtractionCostRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeExtractionCostAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_AuthorizeExtractionCost");

        ecmTelematicsGroup.MapPost("/events", async (LogCriticalEngineEventRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.LogCriticalEngineEventAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/ecm-telematics/events/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_LogEvent");

        ecmTelematicsGroup.MapPost("/events/resolve", async (ResolveCriticalEventRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.ResolveCriticalEventAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_ResolveEvent");

        ecmTelematicsGroup.MapGet("/events", async (int? unitId, string? severity, int? page, int? pageSize, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetCriticalEventsAsync(unitId, severity, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetEvents");

        ecmTelematicsGroup.MapPost("/hardware", async (RegisterExternalGpsHardwareRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.CreateExternalGpsHardwareAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/ecm-telematics/hardware/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_RegisterHardware");

        ecmTelematicsGroup.MapPut("/hardware/status", async (UpdateHardwareStatusRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.UpdateHardwareStatusAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_UpdateHardwareStatus");

        ecmTelematicsGroup.MapGet("/hardware", async (int? unitId, string? status, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetExternalGpsHardwareListAsync(unitId, status, ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetHardwareList");

        ecmTelematicsGroup.MapPost("/replacements", async (RequestHardwareReplacementRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.RequestHardwareReplacementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/ecm-telematics/replacements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_RequestReplacement");

        ecmTelematicsGroup.MapPost("/replacements/authorize", async (AuthorizeHardwareReplacementRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeHardwareReplacementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_AuthorizeReplacement");

        ecmTelematicsGroup.MapPost("/replacements/confirm-installation", async (ConfirmHardwareInstallationRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.ConfirmHardwareInstallationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_ConfirmInstallation");

        ecmTelematicsGroup.MapGet("/replacements", async (string? status, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetReplacementRequestsAsync(status, ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetReplacements");

        ecmTelematicsGroup.MapPost("/attachments", async (UploadEcmAttachmentRequest request, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.UploadAttachmentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/ecm-telematics/attachments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_UploadAttachment");

        ecmTelematicsGroup.MapGet("/attachments/download/{downloadId:int}", async (int downloadId, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetAttachmentsByDownloadIdAsync(downloadId, ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetAttachments");

        ecmTelematicsGroup.MapGet("/dashboard", async (IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardMetricsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_GetDashboard");

        ecmTelematicsGroup.MapGet("/assets/trail", async (int unitId, DateTime? fromUtc, DateTime? toUtc, IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var start = fromUtc ?? DateTime.UtcNow.AddDays(-1);
            var end = toUtc ?? DateTime.UtcNow;
            var result = await service.GetAssetTrailAsync(unitId, start, end, ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetAssetTrail");

        ecmTelematicsGroup.MapGet("/assets/latest-positions", async (IEcmTelematicsAndGpsService service, CancellationToken ct) =>
        {
            var result = await service.GetLatestAssetPositionsAsync(ct);
            return Results.Ok(result);
        }).WithName("EcmTelematics_GetLatestPositions");

        MapLegacyParityEndpoints(ecmTelematicsGroup);
        MapD01111ExternalGpsParity(ecmTelematicsGroup);

        return app;
    }
}
