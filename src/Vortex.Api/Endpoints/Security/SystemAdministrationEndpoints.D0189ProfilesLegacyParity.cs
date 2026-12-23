using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Security;

public static class SystemAdministrationEndpointsD0189ProfilesLegacyParity
{
    public static void MapD0189ProfilesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/profiles", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetLegacyProfilesAsync(cid, search, ct));
        }).WithName("SystemAdministration_D0189_ListLegacyProfiles");

        group.MapGet("/legacy/profiles/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetLegacyProfileByIdAsync(cid, id, ct));
        }).WithName("SystemAdministration_D0189_GetLegacyProfileById");

        group.MapPost("/legacy/profiles", async (
            [FromBody] SaveSecurityProfileLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveLegacyProfileAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("SystemAdministration_D0189_SaveLegacyProfile");

        group.MapPost("/legacy/profiles/{id:int}/branch-permissions", async (
            int id,
            [FromBody] AssignProfileBranchPermissionsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.AssignProfileBranchPermissionsLegacyAsync(
                request with { CompanyId = cid, ProfileId = id, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("SystemAdministration_D0189_AssignProfileBranchPermissions");

        group.MapDelete("/legacy/profiles/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteLegacyProfileAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("SystemAdministration_D0189_DeleteLegacyProfile");
    }

    private static int ResolveStrictCid(int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext ctx)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }

    private static string ResolveActor(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return string.Equals(result.ErrorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase)
            ? Results.NotFound(new { error = result.Error, code = result.ErrorCode })
            : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
    }
}
