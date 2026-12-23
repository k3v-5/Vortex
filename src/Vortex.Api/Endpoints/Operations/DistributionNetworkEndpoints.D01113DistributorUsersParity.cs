using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Operations;

public static partial class DistributionNetworkEndpoints
{
    private static void MapD01113DistributorUsersParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/distributor-users", async (
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.ListDistributorPortalUsersAsync(cid, search, ct));
        }).WithName("Dist_D01113_ListDistributorPortalUsers");

        group.MapPost("/legacy/distributor-users", async (
            [FromBody] SaveDistributorPortalCredentialRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.ActorUser) ? request.ActorUser : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            return ToLegacyResult(await service.SaveDistributorPortalUserAsync(request with { CompanyId = cid, ActorUser = actor }, ct));
        }).WithName("Dist_D01113_SaveDistributorPortalUser");
    }

    private static int ResolveStrictCid(int b, int? q, int? h, ITenantContext ctx) =>
        b > 0 ? b : (q is > 0 ? q.Value : (h is > 0 ? h.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    private static IResult ToLegacyResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "DISTRIBUTOR_USERNAME_CONFLICT" or "CONFLICT" => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
