using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class ExtraordinaryExpensesAuditEndpoints
{
    private static void MapD01190ReasonMappingsLegacyParity(RouteGroupBuilder expenseAuditGroup)
    {
        expenseAuditGroup.MapGet("/legacy/reason-mappings/{expenseConceptId:int}", async (
            int expenseConceptId,
            string? search,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryReasonConceptUniverseLegacyAsync(cid, expenseConceptId, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenseAudit_D01190ReasonUniverseLegacy");

        expenseAuditGroup.MapPost("/legacy/reason-mappings/assign", async (
            [FromBody] BatchAssignReasonsConceptLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.BatchAssignReasonsToConceptLegacyAsync(cid, req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenseAudit_D01190AssignReasonsLegacy");

        expenseAuditGroup.MapPost("/legacy/reason-mappings/remove", async (
            [FromBody] BatchRemoveReasonMappingsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExtraordinaryExpenseAuditService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.BatchRemoveReasonConceptMappingsLegacyAsync(cid, req, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExtraordinaryExpenseAudit_D01190RemoveReasonsLegacy");
    }
}
