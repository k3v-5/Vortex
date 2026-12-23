using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using Vortex.Application.Features.TrafficControlAndTripTracking.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrafficControlTripTrackingEndpoints
{
    public static IEndpointRouteBuilder MapTrafficControlTripTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var trafficControlGroup = app.MapGroup("/api/v1/traffic-control")
            .WithTags("TrafficControlAndTripTracking - Torre de Control de Tráfico, Bitácora, Reembarques y Alertas");

        trafficControlGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpiMetricsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetKpis");

        trafficControlGroup.MapGet("/tracking-logs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? tripFolio,
            [FromQuery] string? unitCode,
            [FromQuery] string? eventType,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var filter = new TripTrackingFilterDto(cid, tripFolio, unitCode, eventType, fromDate, toDate);
            var result = await service.GetTripTrackingLogsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetTrackingLogs");

        trafficControlGroup.MapPost("/tracking-logs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RecordTripTrackingLogRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateTripTrackingLogAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/traffic-control/tracking-logs/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_RecordTrackingLog");

        trafficControlGroup.MapGet("/monitoring", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? status,
            [FromQuery] string? customerName,
            [FromQuery] bool? onlyLate,
            [FromQuery] bool? onlyAlerts,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var filter = new TrafficControlTowerFilterDto(cid, status, customerName, onlyLate, onlyAlerts);
            var result = await service.GetMasterTrafficMonitoringAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetMonitoringItems");

        trafficControlGroup.MapPut("/monitoring/{id:int}/status", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateTrafficMonitoringStatusRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.UpdateTrafficMonitoringStatusAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_UpdateMonitoringStatus");

        trafficControlGroup.MapGet("/re-shipments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetReShipmentsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetReShipments");

        trafficControlGroup.MapPost("/re-shipments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateTripReShipmentRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateReShipmentAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/traffic-control/re-shipments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_CreateReShipment");

        trafficControlGroup.MapPost("/re-shipments/{id:int}/complete", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CompleteTripReShipmentRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.CompleteReShipmentAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_CompleteReShipment");

        trafficControlGroup.MapGet("/alerts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? alertCategory,
            [FromQuery] string? alertSeverity,
            [FromQuery] bool? onlyUnresolved,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var filter = new OperationalAlertFilterDto(cid, alertCategory, alertSeverity, onlyUnresolved);
            var result = await service.GetOperationalAlertsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetAlerts");

        trafficControlGroup.MapPost("/alerts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] TriggerTripAlertRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.TriggerTripAlertAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/traffic-control/alerts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_TriggerAlert");

        trafficControlGroup.MapPost("/alerts/{id:int}/acknowledge", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AcknowledgeTrafficAlertRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.AcknowledgeAlertAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_AcknowledgeAlert");

        trafficControlGroup.MapPost("/alerts/{id:int}/resolve", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ResolveTrafficAlertRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.ResolveAlertAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_ResolveAlert");

        trafficControlGroup.MapGet("/equipment-placements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetEquipmentPlacementsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetEquipmentPlacements");

        trafficControlGroup.MapPost("/equipment-placements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateFleetEquipmentPlacementRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateEquipmentPlacementAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/traffic-control/equipment-placements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_CreateEquipmentPlacement");

        trafficControlGroup.MapPut("/equipment-placements/{id:int}/status", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateEquipmentPlacementStatusRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.UpdateEquipmentPlacementStatusAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_UpdateEquipmentPlacementStatus");

        trafficControlGroup.MapGet("/proof-of-delivery", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? tripFolio,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetProofOfDeliveryDocumentsAsync(cid, tripFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_GetProofOfDelivery");

        trafficControlGroup.MapPost("/proof-of-delivery", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SubmitTripProofOfDeliveryRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.SubmitProofOfDeliveryAsync(req, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/traffic-control/proof-of-delivery/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_SubmitProofOfDelivery");

        trafficControlGroup.MapPost("/proof-of-delivery/{id:int}/audit", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AuditProofOfDeliveryRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.AuditProofOfDeliveryAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TrafficControl_AuditProofOfDelivery");

        MapPlacementLegacyParity(trafficControlGroup);
        MapAlertaEmpresaLegacyParity(trafficControlGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
