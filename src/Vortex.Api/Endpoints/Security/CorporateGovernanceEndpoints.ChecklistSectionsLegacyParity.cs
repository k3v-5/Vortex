using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapChecklistSectionsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/checklist-sections", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdSections(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListChecklistSectionsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListChecklistSectionsLegacy");

        group.MapGet("/legacy/checklist-sections/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdSections(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetChecklistSectionByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetChecklistSectionByIdLegacy");

        group.MapPost("/legacy/checklist-sections", async (
            [FromBody] SaveRequisitionChecklistSectionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdSections(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.SaveChecklistSectionLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveChecklistSectionLegacy");

        group.MapDelete("/legacy/checklist-sections/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdSections(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeleteChecklistSectionLegacyAsync(cid, id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteChecklistSectionLegacy");
    }

    private static int ResolveStrictCompanyIdSections(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId.HasValue ? companyId.Value :
        companyIdHeader.HasValue ? companyIdHeader.Value :
        ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
