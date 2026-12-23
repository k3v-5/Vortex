using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.ScreenControl;

public static class ScreenControlEndpoints
{
    public static IEndpointRouteBuilder MapScreenControlEndpoints(this IEndpointRouteBuilder app)
    {
        // Authenticated & company-verified user read endpoints (self-service screen metadata + flags)
        var userGroup = app.MapGroup("/api/v1/navigation/screen-control")
            .WithTags("Screen Control Runtime")
            .RequireAuthorization();

        userGroup.MapGet("/effective/{screenKey}", async (
            string screenKey,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue || !userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            var result = await service.GetEffectiveManifestForUserAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                screenKey,
                userContext.IsSuperAdmin,
                userContext.Roles,
                ct);

            return MapFailureOrOk(result);
        }).WithName("GetEffectiveScreenManifest");

        userGroup.MapGet("/flags", async (
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            if (!userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            var result = await service.GetEffectiveFlagsAsync(userContext.CompanyId.Value, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEffectiveScreenFeatureFlags");

        // Governance administration endpoints (RBAC mapped to MenuNodeId 912 - Master.TenantBusinessRuleBrowser)
        var adminGroup = app.MapGroup("/api/v1/screen-control")
            .WithTags("Screen Control Governance")
            .RequireAuthorization();

        adminGroup.MapGet("/manifests", async (
            int? companyId,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var result = await service.GetAllManifestSummariesAsync(targetCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AdminListScreenManifests");

        adminGroup.MapGet("/manifests/{screenKey}", async (
            string screenKey,
            int? companyId,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var result = await service.GetManifestDetailForAdminAsync(targetCompanyId, screenKey, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminGetScreenManifest");

        adminGroup.MapPut("/manifests/{screenKey}", async (
            string screenKey,
            UpsertScreenManifestRequest request,
            int? companyId,
            IValidator<UpsertScreenManifestRequest> validator,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            var result = await service.UpsertManifestAsync(targetCompanyId, screenKey, request, actor, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminUpsertScreenManifest");

        adminGroup.MapGet("/flags", async (
            int? companyId,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var result = await service.GetFlagsForAdminAsync(targetCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AdminListTenantFeatureFlags");

        adminGroup.MapPut("/flags/{flagKey}", async (
            string flagKey,
            UpsertTenantFeatureFlagRequest request,
            int? companyId,
            IValidator<UpsertTenantFeatureFlagRequest> validator,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            if (request.Scope?.Equals("GLOBAL", StringComparison.OrdinalIgnoreCase) == true &&
                !userContext.IsSuperAdmin)
            {
                return Results.Json(
                    new { error = "Solo SuperAdmin puede modificar flags globales.", code = "AUTH-403" },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            var result = await service.UpsertFlagAsync(targetCompanyId, flagKey, request, actor, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminUpsertTenantFeatureFlag");

        adminGroup.MapDelete("/flags/{flagKey}", async (
            string flagKey,
            int? companyId,
            ICurrentUserContext userContext,
            IScreenControlService service,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            var result = await service.DeleteTenantFlagOverrideAsync(targetCompanyId, flagKey, actor, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminDeleteTenantFeatureFlagOverride");

        VisualGuideEndpoints.MapVisualGuideEndpoints(userGroup, adminGroup);
        RagKnowledgeEndpoints.MapRagKnowledgeEndpoints(userGroup, adminGroup);
        McpAndQuotaEndpoints.MapMcpAndQuotaEndpoints(userGroup, adminGroup);

        return app;
    }

    private static int ResolveTargetCompanyId(ICurrentUserContext userContext, int? requestedCompanyId)
    {
        if (userContext.IsSuperAdmin && requestedCompanyId.HasValue && requestedCompanyId.Value > 0)
            return requestedCompanyId.Value;

        return userContext.CompanyId.GetValueOrDefault(1);
    }

    private static IResult MapFailureOrOk<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        if (string.Equals(result.ErrorCode, "AUTH-403", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "SENSITIVITY_DENIED", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Json(new { error = result.Error, errorCode = result.ErrorCode }, statusCode: StatusCodes.Status403Forbidden);
        }

        if (string.Equals(result.ErrorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase))
        {
            return Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode });
        }

        return Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
    }
}
