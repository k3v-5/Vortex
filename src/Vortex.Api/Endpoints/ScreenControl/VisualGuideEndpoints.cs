using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.ScreenControl;

internal static class VisualGuideEndpoints
{
    internal static void MapVisualGuideEndpoints(RouteGroupBuilder userGroup, RouteGroupBuilder adminGroup)
    {
        userGroup.MapGet("/guides/screen/{screenKey}", async (
            string screenKey,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue || !userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            var result = await service.GetApprovedGuidesForScreenAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                screenKey,
                userContext.IsSuperAdmin,
                userContext.Roles,
                ct);

            return MapFailureOrOk(result);
        }).WithName("GetApprovedVisualGuidesForScreen");

        userGroup.MapGet("/guides/by-code/{guideCode}", async (
            string guideCode,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue || !userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            var result = await service.GetGuideByCodeForUserAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                guideCode,
                userContext.IsSuperAdmin,
                userContext.Roles,
                ct);

            return MapFailureOrOk(result);
        }).WithName("GetApprovedVisualGuideByCode");

        userGroup.MapGet("/guides/{guideId:int}/asset", async (
            int guideId,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue || !userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            var result = await service.OpenGuideAssetForUserAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                guideId,
                userContext.IsSuperAdmin,
                userContext.Roles,
                ct);

            if (!result.IsSuccess)
                return MapFailureOrOk(result);

            return Results.File(result.Value.Stream, result.Value.ContentType, enableRangeProcessing: true);
        }).WithName("GetProtectedVisualGuideAsset");

        adminGroup.MapGet("/guides", async (
            int? companyId,
            string? screenKey,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var result = await service.ListGuidesForAdminAsync(targetCompanyId, screenKey, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminListVisualGuides");

        adminGroup.MapPut("/guides/{screenKey}", async (
            string screenKey,
            UpsertVisualGuideRequest request,
            int? companyId,
            IValidator<UpsertVisualGuideRequest> validator,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            int targetCompanyId = request.ApprovalStatus?.Equals("DRAFT", StringComparison.OrdinalIgnoreCase) == true && companyId == 0
                ? 0
                : ResolveTargetCompanyId(userContext, companyId, allowGlobalForSuperAdmin: true);
            string actor = userContext.Username ?? "SYSTEM";
            var result = await service.UpsertGuideAsync(targetCompanyId, screenKey, request, actor, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminUpsertVisualGuide");

        adminGroup.MapPost("/guides/{guideId:int}/approval", async (
            int guideId,
            ApproveVisualGuideRequest request,
            int? companyId,
            IValidator<ApproveVisualGuideRequest> validator,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            var result = await service.SetGuideApprovalAsync(targetCompanyId, guideId, request.ApprovalStatus, actor, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminApproveVisualGuide");

        adminGroup.MapPost("/guides/{screenKey}/asset", async (
            string screenKey,
            IFormFile file,
            int? companyId,
            ICurrentUserContext userContext,
            IVisualGuideService service,
            CancellationToken ct) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest(new { error = "Se requiere una imagen PNG/JPG válida." });

            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            using var stream = file.OpenReadStream();
            var result = await service.UploadGuideAssetAsync(
                targetCompanyId, screenKey, stream, file.FileName, file.ContentType, actor, ct);

            if (!result.IsSuccess)
                return MapFailureOrOk(result);

            return Results.Ok(new { assetObjectKey = result.Value });
        }).DisableAntiforgery().WithName("AdminUploadVisualGuideAsset");
    }

    private static int ResolveTargetCompanyId(
        ICurrentUserContext userContext,
        int? requestedCompanyId,
        bool allowGlobalForSuperAdmin = false)
    {
        if (allowGlobalForSuperAdmin && userContext.IsSuperAdmin && requestedCompanyId == 0)
            return 0;
        if (userContext.IsSuperAdmin && requestedCompanyId.HasValue && requestedCompanyId.Value > 0)
            return requestedCompanyId.Value;
        return userContext.CompanyId.GetValueOrDefault(1);
    }

    private static IResult MapFailureOrOk<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);

        if (string.Equals(result.ErrorCode, "AUTH-403", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "SENSITIVITY_DENIED", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "FEATURE_DISABLED", StringComparison.OrdinalIgnoreCase))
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
