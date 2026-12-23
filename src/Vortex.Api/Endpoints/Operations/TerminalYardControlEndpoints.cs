using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class TerminalYardControlEndpoints
{
    public static IEndpointRouteBuilder MapTerminalYardControlEndpoints(this IEndpointRouteBuilder app)
    {
        var yardManagementGroup = app.MapGroup("/api/v1/yard-management").WithTags("Yard Management, Spotting & Gate Control");

        yardManagementGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromQuery] int? facilityId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSummaryKpisAsync(cid, facilityId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetSummaryKpis");

        yardManagementGroup.MapGet("/facilities", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetFacilitiesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetFacilities");

        yardManagementGroup.MapGet("/facilities/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetFacilityByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("YardManagement_GetFacilityById");

        yardManagementGroup.MapPost("/facilities", async (
            [FromBody] CreateTerminalYardFacilityRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateFacilityAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/facilities/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_CreateFacility");

        yardManagementGroup.MapGet("/facilities/{facilityId:int}/spots", async (
            int facilityId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetParkingSpotsAsync(facilityId, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetParkingSpots");

        yardManagementGroup.MapPost("/parking-spots", async (
            [FromBody] CreateTerminalYardParkingSpotRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateParkingSpotAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/parking-spots/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_CreateParkingSpot");

        yardManagementGroup.MapPut("/parking-spots/status", async (
            [FromBody] UpdateTerminalParkingSpotStatusRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UpdateParkingSpotStatusAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_UpdateParkingSpotStatus");

        yardManagementGroup.MapGet("/gate-events", async (
            [FromQuery] int? facilityId,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetGateAccessEventsAsync(facilityId, cid, fromUtc, toUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetGateAccessEvents");

        yardManagementGroup.MapPost("/gate-events", async (
            [FromBody] RegisterTerminalGateAccessRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateGateAccessAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/gate-events/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_RegisterGateAccess");

        yardManagementGroup.MapGet("/spotting-movements", async (
            [FromQuery] int? facilityId,
            [FromQuery] TerminalMovementStatus? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSpottingMovementsAsync(facilityId, cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetSpottingMovements");

        yardManagementGroup.MapPost("/spotting-movements", async (
            [FromBody] CreateTerminalSpottingMovementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateSpottingMovementAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/spotting-movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_CreateSpottingMovement");

        yardManagementGroup.MapPut("/spotting-movements/{id:int}/start", async (
            int id,
            [FromQuery] decimal? startOdometer,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.StartSpottingMovementAsync(id, cid, "ApiUser", startOdometer, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_StartSpottingMovement");

        yardManagementGroup.MapPut("/spotting-movements/{id:int}/complete", async (
            int id,
            [FromBody] CompleteTerminalSpottingMovementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CompleteSpottingMovementAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_CompleteSpottingMovement");

        yardManagementGroup.MapPost("/operation-expenses", async (
            [FromBody] RegisterTerminalOperationExpenseRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateOperationExpenseAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/operation-expenses/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_RegisterOperationExpense");

        yardManagementGroup.MapGet("/spotting-movements/{movementId:int}/expenses", async (
            int movementId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOperationExpensesByMovementAsync(movementId, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetOperationExpensesByMovement");

        yardManagementGroup.MapGet("/lookups/{category}", async (
            string category,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetYardLookupItemsAsync(category, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardManagement_GetLookups");

        TerminalYardControlEndpointsYardExpenseParity.MapYardExpenseConceptsLegacyParity(yardManagementGroup);
        TerminalYardControlEndpointsComprobarPatiosParity.MapYardComplementsLegacyParity(yardManagementGroup);
        TerminalYardControlEndpointsSpottingTrackingParity.MapSpottingTrackingLegacyParity(yardManagementGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
