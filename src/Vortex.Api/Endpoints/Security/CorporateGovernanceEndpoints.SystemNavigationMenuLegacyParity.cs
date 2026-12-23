using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapSystemNavigationMenuLegacyParity(RouteGroupBuilder corporateGovernanceGroup)
    {
        corporateGovernanceGroup.MapGet("/legacy/navigation-menus", async (
            [FromQuery] int? parentModuleId,
            [FromQuery] int? companyId,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ListSystemNavigationMenusLegacyAsync(cid, parentModuleId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListSystemNavigationMenusLegacy");

        corporateGovernanceGroup.MapGet("/legacy/navigation-menus/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetSystemNavigationMenuLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetSystemNavigationMenuLegacyById");

        corporateGovernanceGroup.MapPost("/legacy/navigation-menus", async (
            [FromBody] SaveSystemNavigationMenuRequest request,
            [FromQuery] int? companyId,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.SaveSystemNavigationMenuLegacyAsync(cid, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/legacy/navigation-menus/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveSystemNavigationMenuLegacy");

        corporateGovernanceGroup.MapDelete("/legacy/navigation-menus/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.DeleteSystemNavigationMenuLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteSystemNavigationMenuLegacy");
    }
}
