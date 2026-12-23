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
    private static void MapMedidasLlantasLegacyParity(RouteGroupBuilder tireLifecyclePhase193Group)
    {
        tireLifecyclePhase193Group.MapGet("/legacy/sizes", async (
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ListTireSizesCatalogLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_ListTireSizesCatalogLegacy");

        tireLifecyclePhase193Group.MapGet("/legacy/sizes/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetTireSizeCatalogLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TireLifecycle_GetTireSizeCatalogLegacyById");

        tireLifecyclePhase193Group.MapPost("/legacy/sizes", async (
            [FromBody] SaveTireSizeCatalogLegacyRequest request,
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.SaveTireSizeCatalogLegacyAsync(cid, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/tire-lifecycle/legacy/sizes/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_SaveTireSizeCatalogLegacy");

        tireLifecyclePhase193Group.MapDelete("/legacy/sizes/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITireLifecycleService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.DeleteTireSizeCatalogLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecycle_DeleteTireSizeCatalogLegacy");
    }
}
