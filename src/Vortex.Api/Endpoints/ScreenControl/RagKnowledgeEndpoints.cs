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

internal static class RagKnowledgeEndpoints
{
    internal static void MapRagKnowledgeEndpoints(RouteGroupBuilder userGroup, RouteGroupBuilder adminGroup)
    {
        // Authenticated user semantic/hybrid RAG search (strictly RBAC + sensitivity + tenant pre-filtered)
        userGroup.MapGet("/rag/search", async (
            string? q,
            string? screenKey,
            int? topK,
            ICurrentUserContext userContext,
            IRagKnowledgeService ragService,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue || !userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            if (string.IsNullOrWhiteSpace(q))
                return Results.BadRequest(new { error = "El parámetro de búsqueda 'q' es obligatorio." });

            var req = new RagSearchRequest(q.Trim(), screenKey, Math.Clamp(topK ?? 5, 1, 20));
            var result = await ragService.SearchAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                req,
                userContext.IsSuperAdmin,
                userContext.Roles,
                ct);

            return MapFailureOrOk(result);
        }).WithName("SearchAuthorizedRagKnowledge");

        // Admin governance RAG endpoints (RBAC node 912)
        adminGroup.MapGet("/rag/status", async (
            int? companyId,
            ICurrentUserContext userContext,
            IRagKnowledgeService ragService,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var result = await ragService.GetIndexStatusAsync(targetCompanyId, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminGetRagIndexStatus");

        adminGroup.MapPost("/rag/reindex", async (
            int? companyId,
            ICurrentUserContext userContext,
            IRagKnowledgeService ragService,
            CancellationToken ct) =>
        {
            int? scopeCompanyId = userContext.IsSuperAdmin && !companyId.HasValue
                ? 0
                : ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            var result = await ragService.ReindexAsync(scopeCompanyId, actor, ct);
            return MapFailureOrOk(result);
        }).WithName("AdminReindexRagKnowledge");

        adminGroup.MapPost("/rag/search", async (
            RagSearchRequest request,
            int? companyId,
            IValidator<RagSearchRequest> validator,
            ICurrentUserContext userContext,
            IRagKnowledgeService ragService,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var result = await ragService.SearchAsync(
                userContext.UserId.GetValueOrDefault(1),
                targetCompanyId,
                request,
                userContext.IsSuperAdmin,
                userContext.Roles,
                ct);

            return MapFailureOrOk(result);
        }).WithName("AdminPlaygroundSearchRagKnowledge");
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
            string.Equals(result.ErrorCode, "SENSITIVITY_DENIED", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(result.ErrorCode, "FEATURE_DISABLED", StringComparison.OrdinalIgnoreCase))
        {
            return Results.Json(new { error = result.Error, errorCode = result.ErrorCode }, statusCode: StatusCodes.Status403Forbidden);
        }

        return Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
    }
}
