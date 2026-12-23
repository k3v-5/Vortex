using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class AccountingBudgetLedgerEndpoints
{
    private static void MapD01189PolicyRegenerationLegacyParity(RouteGroupBuilder accountingBudgetGroup)
    {
        accountingBudgetGroup.MapGet("/legacy/policy-regeneration/{voucherId:int}", async (
            int voucherId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAccountingBudgetAndXmlLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetPolicyRegenerationOriginLegacyAsync(cid, voucherId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AccountingBudget_D01189GetPolicyOriginLegacy");

        accountingBudgetGroup.MapGet("/legacy/policy-regeneration/{voucherId:int}/period-open", async (
            int voucherId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAccountingBudgetAndXmlLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ValidatePolicyPeriodOpenLegacyAsync(cid, voucherId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AccountingBudget_D01189ValidatePeriodOpenLegacy");

        accountingBudgetGroup.MapPost("/legacy/policy-regeneration/execute", async (
            [FromBody] ExecutePolicyRegenerationLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ExecutePolicyRegenerationLegacyRequest> validator,
            IAccountingBudgetAndXmlLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var res = await service.ExecutePolicyRegenerationLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AccountingBudget_D01189ExecutePolicyRegenerationLegacy");
    }
}
