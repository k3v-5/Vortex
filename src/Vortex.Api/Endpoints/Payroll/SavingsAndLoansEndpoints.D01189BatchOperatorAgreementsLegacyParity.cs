using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    private static void MapD01189BatchOperatorAgreementsLegacyParity(RouteGroupBuilder savingsGroup)
    {
        savingsGroup.MapPost("/operator-agreements/batch-create", async (
            [FromBody] BatchCreateOperatorAgreementsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.BatchCreateOperatorAgreementsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_D01189BatchCreateOperatorAgreementsLegacy");

        savingsGroup.MapPost("/operator-agreements/batch-authorize", async (
            [FromBody] BatchAuthorizeOperatorAgreementsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.BatchAuthorizeOperatorAgreementsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SavingsAndLoans_D01189BatchAuthorizeOperatorAgreementsLegacy");
    }
}
