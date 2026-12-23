using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapMaintenanceCatalogLegacyParity(RouteGroupBuilder workshopGroup)
    {
        workshopGroup.MapGet("/legacy/maintenance-catalogs", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListMaintenanceCatalogsLegacyAsync(effectiveCid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_ListMaintenanceCatalogsLegacy");

        workshopGroup.MapGet("/legacy/maintenance-catalogs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetMaintenanceCatalogLegacyByIdAsync(effectiveCid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Workshop_GetMaintenanceCatalogLegacyById");

        workshopGroup.MapPost("/legacy/maintenance-catalogs", async (
            [FromBody] SaveMaintenanceCatalogLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.SaveMaintenanceCatalogLegacyAsync(effectiveCid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_SaveMaintenanceCatalogLegacy");

        workshopGroup.MapDelete("/legacy/maintenance-catalogs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteMaintenanceCatalogLegacyAsync(effectiveCid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_DeleteMaintenanceCatalogLegacy");
    }
}
