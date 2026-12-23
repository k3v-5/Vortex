using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

internal static class SystemAdministrationEndpointsD01113UserDetailsLegacyParity
{
    internal static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/user-expenses/{userId:int}/target", async (
            int userId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToRes(await service.GetExpenseTargetUserAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetExpenseTargetUser");

        group.MapGet("/legacy/user-expenses/{userId:int}", async (
            int userId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToRes(await service.GetUserExpenseComplementsAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetUserExpenses");

        group.MapPost("/legacy/user-expenses/sync", async (
            [FromBody] SyncUserExpenseConceptsRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveAct(request.ActorUser, tenantContext);
            return ToRes(await service.SyncUserExpenseConceptsAsync(request with { CompanyId = cid, ActorUser = actor }, ct));
        }).WithName("SystemAdministration_D01113_SyncUserExpenses");

        group.MapPost("/legacy/user-expenses/link", async (
            [FromBody] SaveUserExpenseComplementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveAct(request.ActorUser, tenantContext);
            return ToRes(await service.LinkUserExpenseComplementAsync(request with { CompanyId = cid, ActorUser = actor }, ct));
        }).WithName("SystemAdministration_D01113_LinkUserExpense");

        group.MapDelete("/legacy/user-expenses/{userId:int}/{assignmentId:int}", async (
            int userId,
            int assignmentId,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IUserGovernanceLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToRes(await service.DeleteUserExpenseComplementAsync(cid, userId, assignmentId, ResolveAct(actorUser, tenantContext), ct));
        }).WithName("SystemAdministration_D01113_DeleteUserExpense");

        group.MapGet("/legacy/users/{userId:int}/alerts", async (
            int userId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.GetUserAlertsAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetUserAlerts");

        group.MapPost("/legacy/users/alerts", async (
            [FromBody] SaveUserAlertSettingRequest req, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(req.CompanyId, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.SaveUserAlertAsync(req with { CompanyId = cid, ActorUser = ResolveAct(req.ActorUser, ctx) }, ct));
        }).WithName("SystemAdministration_D01113_SaveUserAlert");

        group.MapPost("/legacy/users/alerts/parameter", async (
            [FromBody] UpdateUserAlertParamRequest req, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(req.CompanyId, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.UpdateUserAlertParamAsync(req with { CompanyId = cid, ActorUser = ResolveAct(req.ActorUser, ctx) }, ct));
        }).WithName("SystemAdministration_D01113_UpdateUserAlertParam");

        group.MapGet("/legacy/users/{userId:int}/rules", async (
            int userId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.GetUserRulesAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetUserRules");

        group.MapPost("/legacy/users/rules", async (
            [FromBody] SaveUserRuleOverrideRequest req, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(req.CompanyId, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.SaveUserRuleAsync(req with { CompanyId = cid, ActorUser = ResolveAct(req.ActorUser, ctx) }, ct));
        }).WithName("SystemAdministration_D01113_SaveUserRule");

        group.MapGet("/legacy/users/{userId:int}/notifications", async (
            int userId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.GetUserNotificationsAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetUserNotifications");

        group.MapPost("/legacy/users/notifications", async (
            [FromBody] SaveUserNotificationChannelRequest req, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(req.CompanyId, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.SaveUserNotificationAsync(req with { CompanyId = cid, ActorUser = ResolveAct(req.ActorUser, ctx) }, ct));
        }).WithName("SystemAdministration_D01113_SaveUserNotification");

        group.MapGet("/legacy/users/{userId:int}/auto-reports", async (
            int userId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.GetUserAutoReportsAsync(cid, userId, ct));
        }).WithName("SystemAdministration_D01113_GetUserAutoReports");

        group.MapPost("/legacy/users/auto-reports", async (
            [FromBody] AddUserAutoReportSubscriptionRequest req, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(req.CompanyId, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.AddUserAutoReportAsync(req with { CompanyId = cid, ActorUser = ResolveAct(req.ActorUser, ctx) }, ct));
        }).WithName("SystemAdministration_D01113_AddUserAutoReport");

        group.MapDelete("/legacy/users/{userId:int}/auto-reports/{subscriptionId:int}", async (
            int userId, int subscriptionId, [FromQuery] int? companyId, [FromQuery] string? actorUser, [FromHeader(Name = "X-Company-Id")] int? ch, ITenantContext ctx, IUserGovernanceLegacyService svc, CancellationToken ct) =>
        {
            var cid = ResolveCid(0, companyId, ch, ctx);
            return cid <= 0 ? Results.BadRequest(new { error = "Empresa requerida." }) : ToRes(await svc.DeleteUserAutoReportAsync(cid, userId, subscriptionId, ResolveAct(actorUser, ctx), ct));
        }).WithName("SystemAdministration_D01113_DeleteUserAutoReport");
    }

    private static int ResolveCid(int b, int? q, int? h, ITenantContext c) => SystemAdministrationEndpointsD01113UsersLegacyParity.ResolveStrictCompanyId(b, q, h, c);
    private static string ResolveAct(string? u, ITenantContext c) => SystemAdministrationEndpointsD01113UsersLegacyParity.ResolveActor(u, c);
    private static IResult ToRes<T>(Common.Results.Result<T> r) => SystemAdministrationEndpointsD01113UsersLegacyParity.ToResult(r);
}
