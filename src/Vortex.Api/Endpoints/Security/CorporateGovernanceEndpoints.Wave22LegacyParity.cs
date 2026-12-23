using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapWave22CorporateGovernanceOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave22/generic-layout-and-cost-centers", async (
            [FromBody] GovernanceGenericLayoutCostCenterWave22Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.ManageGenericLayoutOrCostCenterWave22Async(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { recordId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CorporateGovernance_Wave22GenericLayoutAndCostCenters");
    }
}
