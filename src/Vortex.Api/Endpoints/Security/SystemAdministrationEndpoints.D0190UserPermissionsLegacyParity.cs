using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Security;

internal static class SystemAdministrationEndpointsD0190UserPermissionsLegacyParity
{
    internal static void MapD0190UserPermissionsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/user-permissions/users", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (!TryResolveCompanyId(companyId, companyIdHeader, null, tenantContext, out int cid, out var errorResult))
                return errorResult!;
            var result = await service.GetLegacyPermissionUsersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result);
        }).WithName("SystemAdministration_GetLegacyPermissionUsers");

        group.MapGet("/legacy/user-permissions/users/{userId:int}/summary", async (
            int userId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (!TryResolveCompanyId(companyId, companyIdHeader, null, tenantContext, out int cid, out var errorResult))
                return errorResult!;
            var result = await service.GetLegacyUserPermissionSummaryAsync(cid, userId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result, includeNotFound: true);
        }).WithName("SystemAdministration_GetLegacyUserPermissionSummary");

        group.MapGet("/legacy/user-permissions/users/{userId:int}/menus", async (
            int userId,
            [FromQuery] int? companyId,
            [FromQuery] string? grandparent,
            [FromQuery] string? parent,
            [FromQuery] string? option,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (!TryResolveCompanyId(companyId, companyIdHeader, null, tenantContext, out int cid, out var errorResult))
                return errorResult!;
            var req = new LegacyUserPermissionSearchRequest(cid, userId, grandparent, parent, option);
            var result = await service.SearchLegacyUserMenuPermissionsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : MapFailure(result, includeNotFound: true);
        }).WithName("SystemAdministration_SearchLegacyUserMenuPermissions");

        group.MapPost("/legacy/user-permissions/save", async (
            [FromBody] SaveLegacyUserPermissionsRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            int? bodyCompanyId = request.CompanyId > 0 ? request.CompanyId : null;
            if (!TryResolveCompanyId(null, companyIdHeader, bodyCompanyId, tenantContext, out int cid, out var errorResult))
                return errorResult!;
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveLegacyUserPermissionsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : MapFailure(result);
        }).WithName("SystemAdministration_SaveLegacyUserPermissions");

        group.MapPost("/legacy/user-permissions/clone", async (
            [FromBody] CloneLegacyUserPermissionsRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            int? bodyCompanyId = request.CompanyId > 0 ? request.CompanyId : null;
            if (!TryResolveCompanyId(null, companyIdHeader, bodyCompanyId, tenantContext, out int cid, out var errorResult))
                return errorResult!;
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.CloneLegacyUserPermissionsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : MapFailure(result);
        }).WithName("SystemAdministration_CloneLegacyUserPermissions");

        group.MapDelete("/legacy/user-permissions/users/{userId:int}", async (
            int userId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRbacAdministrationService service,
            CancellationToken ct) =>
        {
            if (!TryResolveCompanyId(companyId, companyIdHeader, null, tenantContext, out int cid, out var errorResult))
                return errorResult!;
            var result = await service.StripAllLegacyUserPermissionsAsync(cid, userId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : MapFailure(result);
        }).WithName("SystemAdministration_StripAllLegacyUserPermissions");
    }

    private static bool TryResolveCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext tenantContext,
        out int companyId,
        out IResult? errorResult)
    {
        companyId = EndpointTenantResolver.ResolveStrictCompanyId(queryCompanyId, headerCompanyId, bodyCompanyId, tenantContext);
        if (companyId > 0)
        {
            errorResult = null;
            return true;
        }

        bool hasAnyScope = tenantContext.CurrentCompanyId > 0 ||
                           queryCompanyId is > 0 ||
                           headerCompanyId is > 0 ||
                           bodyCompanyId is > 0;

        errorResult = hasAnyScope
            ? Results.Json(new { error = "Empresa no autorizada o conflicto de tenant.", errorCode = "TENANT_MISMATCH" }, statusCode: StatusCodes.Status403Forbidden)
            : Results.BadRequest(new { error = "Empresa requerida." });
        return false;
    }

    private static IResult MapFailure<T>(Result<T> result, bool includeNotFound = false)
    {
        if (string.Equals(result.ErrorCode, "UNAUTHORIZED", StringComparison.OrdinalIgnoreCase))
            return Results.Unauthorized();

        if (string.Equals(result.ErrorCode, "AUTH-403", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "TENANT_MISMATCH", StringComparison.OrdinalIgnoreCase))
            return Results.Json(new { error = result.Error, errorCode = result.ErrorCode }, statusCode: StatusCodes.Status403Forbidden);

        if (includeNotFound && string.Equals(result.ErrorCode, "USER_NOT_FOUND", StringComparison.OrdinalIgnoreCase))
            return Results.NotFound(new { error = result.Error });

        return Results.BadRequest(new { error = result.Error });
    }
}
