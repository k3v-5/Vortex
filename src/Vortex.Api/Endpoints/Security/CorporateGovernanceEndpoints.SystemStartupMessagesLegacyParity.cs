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
    private static void MapSystemStartupMessagesLegacyParity(RouteGroupBuilder corporateGovernanceGroup)
    {
        corporateGovernanceGroup.MapGet("/legacy/startup-messages", async (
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

            var result = await service.ListSystemStartupMessagesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_ListSystemStartupMessagesLegacy");

        corporateGovernanceGroup.MapGet("/legacy/startup-messages/{id:int}", async (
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

            var result = await service.GetSystemStartupMessageLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetSystemStartupMessageLegacyById");

        corporateGovernanceGroup.MapPost("/legacy/startup-messages", async (
            [FromBody] SaveSystemStartupMessageRequest request,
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

            var result = await service.SaveSystemStartupMessageLegacyAsync(cid, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/corporate-governance/legacy/startup-messages/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveSystemStartupMessageLegacy");

        corporateGovernanceGroup.MapDelete("/legacy/startup-messages/{id:int}", async (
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

            var result = await service.DeleteSystemStartupMessageLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteSystemStartupMessageLegacy");
    }
}
