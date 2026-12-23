using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollIncidentsEndpoints
{
    private static void MapEmailRulesParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/email-rules/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveEmailRuleCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAuthorizationEmailRuleByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("PayrollIncidents_GetEmailRuleById");

        group.MapPost("/email-rules/legacy-save", async (
            [FromBody] SaveIncidentAuthorizationEmailRuleLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveEmailRuleCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var actor = !string.IsNullOrWhiteSpace(request.User)
                ? request.User
                : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            var result = await service.SaveAuthorizationEmailRuleLegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollIncidents_SaveEmailRuleLegacy");

        group.MapDelete("/email-rules/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveEmailRuleCid(companyId, companyIdHeader, tenantContext);
            var actor = !string.IsNullOrWhiteSpace(user)
                ? user
                : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            var result = await service.DeleteAuthorizationEmailRuleLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollIncidents_DeleteEmailRule");
    }

    private static int ResolveEmailRuleCid(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId is > 0 ? companyId.Value
        : (companyIdHeader is > 0 ? companyIdHeader.Value
        : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0));
}
