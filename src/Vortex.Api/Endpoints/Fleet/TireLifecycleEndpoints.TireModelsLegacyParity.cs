using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TireLifecycle.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TireLifecycleEndpoints
{
    internal static void MapTireModelsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/models", async (
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListTireModelsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_ListTireModelsLegacy");

        group.MapGet("/legacy/models/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetTireModelLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TireLifecycle_GetTireModelLegacyById");

        group.MapPost("/legacy/models", async (
            [FromBody] SaveTireModelLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = request.User ?? tenantContext.CurrentUser;
            var result = await service.SaveTireModelLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_SaveTireModelLegacy");

        group.MapDelete("/legacy/models/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITireLifecycleService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = user ?? tenantContext.CurrentUser;
            var result = await service.DeleteTireModelLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_DeleteTireModelLegacy");
    }
}
