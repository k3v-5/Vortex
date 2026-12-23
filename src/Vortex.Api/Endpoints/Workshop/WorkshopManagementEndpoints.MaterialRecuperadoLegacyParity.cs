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
    private static void MapRecoveredMaterialLegacyParity(RouteGroupBuilder workshopGroup)
    {
        workshopGroup.MapGet("/legacy/recovered-materials", async (
            [FromQuery] int? warehouseId,
            [FromQuery] int? companyId,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ListRecoveredMaterialsLegacyAsync(cid, warehouseId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_ListRecoveredMaterialsLegacy");

        workshopGroup.MapPost("/legacy/recovered-materials", async (
            [FromBody] RegisterRecoveredMaterialRequest request,
            [FromQuery] int? companyId,
            IWorkshopService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.RegisterRecoveredMaterialLegacyAsync(cid, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/workshop/legacy/recovered-materials/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_RegisterRecoveredMaterialLegacy");
    }
}
