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
    private static void MapMarcaLlantasLegacyParity(RouteGroupBuilder tireLifecyclePhase193Group)
    {
        tireLifecyclePhase193Group.MapGet("/legacy/brands", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListTireBrandCatalogsLegacyAsync(effectiveCid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_ListTireBrandCatalogsLegacy");

        tireLifecyclePhase193Group.MapGet("/legacy/brands/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetTireBrandCatalogLegacyByIdAsync(effectiveCid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TireLifecycle_GetTireBrandCatalogLegacyById");

        tireLifecyclePhase193Group.MapPost("/legacy/brands", async (
            [FromBody] SaveTireBrandCatalogLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.SaveTireBrandCatalogLegacyAsync(effectiveCid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_SaveTireBrandCatalogLegacy");

        tireLifecyclePhase193Group.MapDelete("/legacy/brands/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteTireBrandCatalogLegacyAsync(effectiveCid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_DeleteTireBrandCatalogLegacy");
    }
}
