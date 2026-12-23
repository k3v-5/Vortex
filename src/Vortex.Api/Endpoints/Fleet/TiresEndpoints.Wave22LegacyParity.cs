using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TiresEndpoints
{
    private static void MapWave22TiresOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave22/damage-classification", async (
            [FromBody] TireDamageClassificationWave22Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.RegisterTireDamageClassificationWave22Async(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { recordId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Tires_Wave22DamageClassification");
    }
}
