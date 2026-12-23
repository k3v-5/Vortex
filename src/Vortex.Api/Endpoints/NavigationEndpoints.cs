using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using FluentValidation;
using Vortex.Application.Contracts;
using Vortex.Application.Tenancy;
using Vortex.Application.Features.Navigation;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Api.Endpoints;

public static class NavigationEndpoints
{
    public static IEndpointRouteBuilder MapNavigationEndpoints(this IEndpointRouteBuilder app)
    {
        var navigationGroup = app.MapGroup("/api/v1/navigation").WithTags("Dynamic Navigation & RBAC").RequireAuthorization();

        navigationGroup.MapGet("/user-menu", async (
            string? lang,
            ICurrentUserContext userContext,
            IDynamicMenuNavigationService navigationService,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue)
            {
                return Results.Unauthorized();
            }
            var effectiveUserId = userContext.UserId.Value;
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var effectiveLang = string.IsNullOrWhiteSpace(lang) ? "en" : lang;
            var menu = await navigationService.GetUserMenuAsync(effectiveUserId, effectiveCompanyId, effectiveLang, ct);
            return Results.Ok(menu);
        }).WithName("GetUserMenu");

        navigationGroup.MapGet("/user-context", async (
            ICurrentUserContext userContext,
            IDynamicMenuNavigationService navigationService,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue)
            {
                return Results.Unauthorized();
            }
            var effectiveUserId = userContext.UserId.Value;
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var context = await navigationService.GetUserContextAsync(effectiveUserId, effectiveCompanyId, ct);
            return Results.Ok(context);
        }).WithName("GetUserContext");

        navigationGroup.MapPost("/support-copilot/diagnostics/evaluate", async (
            EvaluateScreenDiagnosticsRequestDto request,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.EvaluateScreenDiagnosticsAsync(effectiveCompanyId, effectiveUserId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("EvaluateScreenDiagnostics");

        navigationGroup.MapGet("/support-copilot/knowledge/{screenKey}", async (
            string screenKey,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.GetScreenKnowledgeAsync(effectiveCompanyId, screenKey, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetScreenKnowledge");

        navigationGroup.MapGet("/support-copilot/user/sessions", async (
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.GetUserSessionsAsync(effectiveCompanyId, effectiveUserId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetUserSupportSessions");

        navigationGroup.MapGet("/support-copilot/user/sessions/{sessionId:int}", async (
            int sessionId,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.GetSessionByIdAsync(effectiveCompanyId, sessionId, effectiveUserId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetUserSupportSessionById");

        navigationGroup.MapPost("/support-copilot/user/sessions", async (
            CreateSupportSessionRequestDto request,
            IValidator<CreateSupportSessionRequestDto> validator,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var effectiveUsername = userContext.Username ?? "User";
            var result = await copilotService.CreateSessionAsync(effectiveCompanyId, effectiveUserId, effectiveUsername, effectiveUsername, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CreateUserSupportSession");

        navigationGroup.MapPost("/support-copilot/user/sessions/{sessionId:int}/messages", async (
            int sessionId,
            SendSupportMessageRequestDto request,
            IValidator<SendSupportMessageRequestDto> validator,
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

            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var effectiveUsername = userContext.Username ?? "User";
            var result = await copilotService.SendUserMessageAsync(effectiveCompanyId, effectiveUserId, effectiveUsername, effectiveUsername, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SendUserSupportMessage");

        navigationGroup.MapPost("/support-copilot/user/sessions/{sessionId:int}/escalate", async (
            int sessionId,
            EscalateSupportSessionRequestDto request,
            IValidator<EscalateSupportSessionRequestDto> validator,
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

            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.EscalateSessionToExecutiveAsync(effectiveCompanyId, effectiveUserId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("EscalateUserSupportSession");

        navigationGroup.MapPost("/support-copilot/user/feedback", async (
            SubmitUserSupportFeedbackRequestDto request,
            IValidator<SubmitUserSupportFeedbackRequestDto> validator,
            ICurrentUserContext userContext,
            IScreenSupportCopilotService copilotService,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var effectiveUserId = userContext.UserId.GetValueOrDefault(1);
            var effectiveCompanyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await copilotService.SubmitUserFeedbackAsync(effectiveCompanyId, effectiveUserId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("SubmitUserSupportFeedback");

        return app;
    }
}
