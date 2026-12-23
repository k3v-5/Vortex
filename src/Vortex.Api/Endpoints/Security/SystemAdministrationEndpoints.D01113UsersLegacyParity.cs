using System.Security.Claims;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Security;

internal static class SystemAdministrationEndpointsD01113UsersLegacyParity
{
    internal static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/users", async (
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            [FromQuery] string? profileName,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListUsersAsync(cid, search, profileName, status, ct));
        }).WithName("SystemAdministration_D01113_ListUsers");

        group.MapGet("/legacy/users/{userId:int}/v2", async (
            int userId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetUserV2DetailAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetUserV2Detail");

        group.MapPost("/legacy/users/v1", async (
            [FromBody] SaveUserLegacyV1Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.ActorUser, tenantContext);
            return ToResult(await service.SaveUserV1Async(request with { CompanyId = cid, ActorUser = actor }, ct));
        }).WithName("SystemAdministration_D01113_SaveUserV1");

        group.MapPost("/legacy/users/v2", async (
            [FromBody] SaveUserLegacyV2Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.ActorUser, tenantContext);
            return ToResult(await service.SaveUserV2Async(request with { CompanyId = cid, ActorUser = actor }, ct));
        }).WithName("SystemAdministration_D01113_SaveUserV2");

        group.MapDelete("/legacy/users/{userId:int}", async (
            int userId,
            [FromQuery] int? companyId,
            [FromQuery] int? actorUserId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ClaimsPrincipal principal,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            int? resolvedActorId = actorUserId;
            if (!resolvedActorId.HasValue && int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var claimId))
                resolvedActorId = claimId;
            var actor = ResolveActor(actorUser, tenantContext);
            return ToResult(await service.DeleteUserAsync(cid, userId, resolvedActorId, actor, ct));
        }).WithName("SystemAdministration_D01113_DeleteUser");
    }

    internal static int ResolveStrictCompanyId(int bodyCid, int? queryCid, int? headerCid, ITenantContext ctx) =>
        bodyCid > 0 ? bodyCid : (queryCid is > 0 ? queryCid.Value : (headerCid is > 0 ? headerCid.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    internal static string ResolveActor(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    internal static IResult ToResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "FORBIDDEN" => Results.Json(new { error = result.Error, errorCode = result.ErrorCode }, statusCode: StatusCodes.Status403Forbidden),
            "CONFLICT" or "PASSWORD_REUSED" or "EMAIL_LOCKED" or "SELF_DELETE_FORBIDDEN" or "USER_DELETED_REACTIVATABLE" or "DISTRIBUTOR_USERNAME_CONFLICT"
                => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
