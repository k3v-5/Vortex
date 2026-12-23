using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class PartnerSettlementEndpoints
{
    private static void MapWave17PartnerSettlementOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave17/ally-partner-settle", async (
            [FromBody] PartnerOrAllySettleWave17Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.SettlePartnerOrAllyWave17Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { netAmount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PartnerSettlement_Wave17AllyPartnerSettle");
    }
}
