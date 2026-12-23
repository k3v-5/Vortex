using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementEndpoints
{
    public static IEndpointRouteBuilder MapYardManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var yardGroup = app.MapGroup("/api/v1/yard-management").WithTags("Yard Management");

        yardGroup.MapGet("/yards", async (
            int? companyId,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetYardsAsync(cid, pageNumber ?? 1, pageSize ?? 10, ct);
            return Results.Ok(result);
        }).WithName("GetYardLocations");

        yardGroup.MapGet("/yards/{id:int}", async (
            int id,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetYardLocationById");

        yardGroup.MapPost("/yards", async (
            CreateYardLocationRequest request,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateYardAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/yards/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateYardLocation");

        yardGroup.MapGet("/gates", async (
            int? companyId,
            int? yardId,
            string? eventType,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetGateEventsAsync(cid, yardId, eventType, pageNumber ?? 1, pageSize ?? 10, ct);
            return Results.Ok(result);
        }).WithName("GetYardGateEvents");

        yardGroup.MapPost("/gates", async (
            RegisterGateEventRequest request,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateGateEventAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/gates/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterYardGateEvent");

        yardGroup.MapPost("/gates/{id:int}/validate-out", async (
            int id,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateGateOutAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateGateOutReadiness");

        yardGroup.MapGet("/nom068", async (
            int? companyId,
            int? yardId,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPhysicalInspectionsAsync(cid, yardId, pageNumber ?? 1, pageSize ?? 10, ct);
            return Results.Ok(result);
        }).WithName("GetNom068Inspections");

        yardGroup.MapGet("/nom068/{id:int}", async (
            int id,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPhysicalInspectionByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetNom068InspectionById");

        yardGroup.MapPost("/nom068", async (
            CreatePhysicalInspectionRequest request,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePhysicalInspectionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/nom068/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateNom068Inspection");

        yardGroup.MapGet("/ctpat", async (
            int? companyId,
            int? yardId,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCtpatInspectionsAsync(cid, yardId, pageNumber ?? 1, pageSize ?? 10, ct);
            return Results.Ok(result);
        }).WithName("GetCtpatInspections");

        yardGroup.MapGet("/ctpat/{id:int}", async (
            int id,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCtpatInspectionByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetCtpatInspectionById");

        yardGroup.MapPost("/ctpat", async (
            CreateCtpatInspectionRequest request,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCtpatInspectionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/ctpat/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCtpatInspection");

        yardGroup.MapGet("/movements", async (
            int? companyId,
            int? yardId,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetYardMovementsAsync(cid, yardId, pageNumber ?? 1, pageSize ?? 10, ct);
            return Results.Ok(result);
        }).WithName("GetYardMovements");

        yardGroup.MapPost("/movements", async (
            CreateYardMovementRequest request,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateYardMovementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/movements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateYardMovement");

        yardGroup.MapPost("/movements/{id:int}/status", async (
            int id,
            string newStatus,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateYardMovementStatusAsync(id, newStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateYardMovementStatus");

        yardGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetYardDashboardSummary");

        MapYardMovementsLegacyParityEndpoints(yardGroup);
        MapContainerMovementsLegacyParityEndpoints(yardGroup);
        MapYardOriginDestinationsLegacyParityEndpoints(yardGroup);
        MapWave07InspectionDamagesEndpoints(yardGroup);

        MapWave10YardPickEndpoints(yardGroup);
        MapWave12YardPickEndpoints(yardGroup);
        MapWave13YardPickEndpoints(yardGroup);
        MapWave14YardPickEndpoints(yardGroup);
        MapWave16YardOtherEndpoints(yardGroup);
        MapWave17YardOtherEndpoints(yardGroup);
        MapWave19YardOtherEndpoints(yardGroup);
        MapWave20YardOtherEndpoints(yardGroup);
        MapWave22YardOtherEndpoints(yardGroup);
        MapWave23YardOtherEndpoints(yardGroup);
        MapWave25YardOtherEndpoints(yardGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
