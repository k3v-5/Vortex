using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.ScreenViews.DTOs;
using Vortex.Application.Features.ScreenViews.Services;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Views;

public static class ViewsEndpoints
{
    public static IEndpointRouteBuilder MapViewsEndpoints(this IEndpointRouteBuilder app)
    {
        var viewsGroup = app.MapGroup("/api/v1/views").WithTags("Custom Views Engine");

        viewsGroup.MapGet("/{screenKey}", async (
            string screenKey,
            int? companyId,
            IScreenViewService viewService,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var resolvedCompany = companyId.GetValueOrDefault(tenantContext.CurrentCompanyId);
            var result = await viewService.GetViewConfigurationAsync(screenKey, resolvedCompany, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetViewConfiguration");

        viewsGroup.MapPost("/{screenKey}", async (
            string screenKey,
            SaveScreenViewRequest request,
            IScreenViewService viewService,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            if (!string.Equals(request.ScreenKey, screenKey, StringComparison.OrdinalIgnoreCase))
            {
                request = request with { ScreenKey = screenKey };
            }

            var currentUser = tenantContext.CurrentUser;
            var result = await viewService.UpdateViewConfigurationAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SaveViewConfiguration");

        viewsGroup.MapGet("/support-copilot/company/queue", async (
            string? status,
            int? companyId,
            int? filterCompanyId,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var requestedCompanyId = filterCompanyId ?? companyId;
            var effectiveCompanyId = userContext.IsSuperAdmin
                ? (requestedCompanyId is > 0 ? requestedCompanyId.Value : 0)
                : userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.GetCompanySupportQueueAsync(effectiveCompanyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCompanySupportQueue");

        viewsGroup.MapPost("/support-copilot/company/sessions/{sessionId:int}/claim", async (
            int sessionId,
            int? companyId,
            int? filterCompanyId,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var requestedCompanyId = filterCompanyId ?? companyId;
            var effectiveCompanyId = userContext.IsSuperAdmin
                ? (requestedCompanyId is > 0 ? requestedCompanyId.Value : 0)
                : userContext.CompanyId.GetValueOrDefault(1);
            var effectiveExecutiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveExecutiveName = userContext.Username ?? "Ejecutivo";
            var result = await copilotService.ClaimSessionAsExecutiveAsync(effectiveCompanyId, effectiveExecutiveUserId, effectiveExecutiveName, sessionId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ClaimCompanySupportSession");

        viewsGroup.MapPost("/support-copilot/company/sessions/{sessionId:int}/reply", async (
            int sessionId,
            int? companyId,
            int? filterCompanyId,
            ExecutiveReplyRequestDto request,
            IValidator<ExecutiveReplyRequestDto> validator,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            if (request.SessionId != sessionId)
            {
                request = request with { SessionId = sessionId };
            }
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var requestedCompanyId = filterCompanyId ?? companyId;
            var effectiveCompanyId = userContext.IsSuperAdmin
                ? (requestedCompanyId is > 0 ? requestedCompanyId.Value : 0)
                : userContext.CompanyId.GetValueOrDefault(1);
            var effectiveExecutiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveExecutiveName = userContext.Username ?? "Ejecutivo";
            var result = await copilotService.SendExecutiveReplyAsync(effectiveCompanyId, effectiveExecutiveUserId, effectiveExecutiveName, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SendCompanyExecutiveReply");

        viewsGroup.MapPost("/support-copilot/company/audit-llm", async (
            int? companyId,
            int? filterCompanyId,
            SubmitCompanyLlmAuditRequestDto request,
            IValidator<SubmitCompanyLlmAuditRequestDto> validator,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var requestedCompanyId = filterCompanyId ?? companyId;
            var effectiveCompanyId = userContext.IsSuperAdmin
                ? (requestedCompanyId is > 0 ? requestedCompanyId.Value : 0)
                : userContext.CompanyId.GetValueOrDefault(1);
            var effectiveExecutiveUserId = userContext.UserId.GetValueOrDefault(1);
            var result = await copilotService.SubmitCompanyLlmAuditAsync(effectiveCompanyId, effectiveExecutiveUserId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SubmitCompanyLlmAudit");

        return app;
    }
}
