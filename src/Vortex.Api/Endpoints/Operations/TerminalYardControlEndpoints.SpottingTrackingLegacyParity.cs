using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class TerminalYardControlEndpointsSpottingTrackingParity
{
    public static void MapSpottingTrackingLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/spotting-tracking/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetYardTrackingCatalogsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_GetTrackingCatalogsLegacy");

        group.MapGet("/legacy/spotting-tracking/coordinates", async (
            [FromQuery] int originId,
            [FromQuery] int destinationId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetLocationCoordinatesLegacyAsync(cid, originId, destinationId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_GetLocationCoordinatesLegacy");

        group.MapGet("/legacy/spotting-tracking", async (
            [FromQuery] bool? historic,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListYardMovementTrackingsLegacyAsync(cid, historic ?? false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_ListMovementTrackingsLegacy");

        group.MapGet("/legacy/spotting-tracking/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetYardMovementTrackingByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TerminalYard_GetMovementTrackingByIdLegacy");

        group.MapPost("/legacy/spotting-tracking", async (
            [FromBody] SaveYardMovementTrackingLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.SaveYardMovementTrackingLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_SaveMovementTrackingLegacy");

        group.MapDelete("/legacy/spotting-tracking/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeleteYardMovementTrackingLegacyAsync(cid, id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_DeleteMovementTrackingLegacy");

        group.MapPost("/legacy/spotting-tracking/{id:int}/orders", async (
            int id,
            [FromBody] AddYardMovementOrderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { SpottingMovementId = id > 0 ? id : request.SpottingMovementId };
            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.AddYardMovementOrderLegacyAsync(cid, normalized, currentUser, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_AddMovementOrderLegacy");

        group.MapDelete("/legacy/spotting-tracking/orders/{orderLinkId:int}", async (
            int orderLinkId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeleteYardMovementOrderLegacyAsync(cid, orderLinkId, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_DeleteMovementOrderLegacy");

        group.MapPost("/legacy/spotting-tracking/{id:int}/expenses", async (
            int id,
            [FromBody] AddYardMovementExpenseLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { SpottingMovementId = id > 0 ? id : request.SpottingMovementId };
            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.AddYardMovementExpenseLegacyAsync(cid, normalized, currentUser, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_AddMovementExpenseLegacy");

        group.MapDelete("/legacy/spotting-tracking/expenses/{expenseId:int}", async (
            int expenseId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITerminalYardControlService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeleteYardMovementExpenseLegacyAsync(cid, expenseId, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TerminalYard_DeleteMovementExpenseLegacy");
    }

    private static int ResolveStrictCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId.HasValue ? companyId.Value :
        companyIdHeader.HasValue ? companyIdHeader.Value :
        ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
