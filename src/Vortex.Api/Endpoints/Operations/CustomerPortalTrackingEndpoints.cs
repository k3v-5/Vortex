using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CustomerPortalTracking.Dtos;
using Vortex.Application.Features.CustomerPortalTracking.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class CustomerPortalTrackingEndpoints
{
    public static IEndpointRouteBuilder MapCustomerPortalTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var customerPortalPhase195Group = app.MapGroup("/api/v1/customer-portal-tracking")
            .WithTags("Portal de Clientes, Extranet y Rastreo Satelital");

        customerPortalPhase195Group.MapGet("/kpis", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPortalKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetKpis");

        customerPortalPhase195Group.MapGet("/shipments", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int? customerId,
            string? status,
            string? search,
            int pageNumber = 1,
            int pageSize = 20,
            ICustomerPortalTrackingService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetShipmentsPagedAsync(cid, customerId, status, search, pageNumber, pageSize, ct);
            return Results.Ok(result);
        }).WithName("CustomerPortalTracking_GetShipmentsPaged");

        customerPortalPhase195Group.MapGet("/shipments/{folio}", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            string folio,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetShipmentByFolioAsync(cid, folio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetShipmentByFolio");

        customerPortalPhase195Group.MapPost("/shipments", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateFreightShipmentRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateShipmentAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_CreateShipment");

        customerPortalPhase195Group.MapPost("/positions", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] RecordGpsPositionRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateGpsPositionAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_RecordGpsPosition");

        customerPortalPhase195Group.MapGet("/positions/recent", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            string? vehicleEconomic,
            int limit = 50,
            ICustomerPortalTrackingService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetRecentPositionsAsync(cid, vehicleEconomic, limit, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetRecentPositions");

        customerPortalPhase195Group.MapPost("/checkpoints", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] RecordCheckpointEventRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateCheckpointEventAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_RecordCheckpointEvent");

        customerPortalPhase195Group.MapGet("/checkpoints/{shipmentId:int}", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int shipmentId,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetShipmentCheckpointsAsync(cid, shipmentId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetShipmentCheckpoints");

        customerPortalPhase195Group.MapPost("/evidence", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] RegisterDeliveryProofRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateDeliveryProofEvidenceAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_RegisterEvidence");

        customerPortalPhase195Group.MapGet("/evidence", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int? shipmentId,
            int? customerId,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDeliveryProofEvidencesAsync(cid, shipmentId, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetEvidences");

        customerPortalPhase195Group.MapPost("/alerts/resolve", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] ResolveSuatAlertRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ResolveSuatAlertAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_ResolveAlert");

        customerPortalPhase195Group.MapGet("/alerts/active", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetActiveSuatAlertsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetActiveAlerts");

        customerPortalPhase195Group.MapGet("/account-statements", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int? customerId,
            string? status,
            int pageNumber = 1,
            int pageSize = 20,
            ICustomerPortalTrackingService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAccountStatementItemsPagedAsync(cid, customerId, status, pageNumber, pageSize, ct);
            return Results.Ok(result);
        }).WithName("CustomerPortalTracking_GetAccountStatements");

        customerPortalPhase195Group.MapGet("/payments/{customerId:int}", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int customerId,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCustomerPaymentReceiptsAsync(cid, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetPayments");

        customerPortalPhase195Group.MapPost("/geofences", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateCustomerGeofenceRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateGeofenceLocationAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_CreateGeofence");

        customerPortalPhase195Group.MapGet("/geofences", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int? customerId,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCustomerGeofencesAsync(cid, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_GetGeofences");

        customerPortalPhase195Group.MapPost("/accounts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateCustomerPortalAccountRequest request,
            ICustomerPortalTrackingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePortalAccountAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CustomerPortalTracking_CreatePortalAccount");

        customerPortalPhase195Group.MapGet("/accounts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int? customerId,
            int pageNumber = 1,
            int pageSize = 20,
            ICustomerPortalTrackingService service = null!,
            CancellationToken ct = default) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPortalAccountsPagedAsync(cid, customerId, pageNumber, pageSize, ct);
            return Results.Ok(result);
        }).WithName("CustomerPortalTracking_GetPortalAccounts");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
