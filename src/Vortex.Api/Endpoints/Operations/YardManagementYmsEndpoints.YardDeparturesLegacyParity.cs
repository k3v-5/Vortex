using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Dtos;
using Vortex.Application.Features.YardOperationsYms.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementYmsEndpoints
{
    private static void MapYardDeparturesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/yard-departures/pending-entries", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? parkingTerminalId,
            [FromQuery] int? entryId,
            [FromQuery] string? vin,
            [FromQuery] string? warehouseLocation,
            [FromQuery] string? nameFilter,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdYardDep(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListActiveYardEntriesLegacyAsync(cid, parkingTerminalId, entryId, vin, warehouseLocation, nameFilter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_ListActiveYardEntriesLegacy");

        group.MapGet("/legacy/yard-departures", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? parkingTerminalId,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdYardDep(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListYardDeparturesLegacyAsync(cid, parkingTerminalId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_ListYardDeparturesLegacy");

        group.MapPost("/legacy/yard-departures", async (
            [FromBody] RegisterYardDepartureBatchLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdYardDep(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.RegisterYardDepartureBatchLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_RegisterYardDepartureBatchLegacy");

        group.MapDelete("/legacy/yard-departures/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdYardDep(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeleteYardDepartureBatchLegacyAsync(cid, id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_DeleteYardDepartureBatchLegacy");
    }

    private static int ResolveStrictCompanyIdYardDep(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId.HasValue ? companyId.Value :
        companyIdHeader.HasValue ? companyIdHeader.Value :
        ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
