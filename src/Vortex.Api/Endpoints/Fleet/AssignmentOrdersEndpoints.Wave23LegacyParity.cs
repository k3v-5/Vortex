using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    private static void MapWave23AssignmentOrdersOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave23/trip-concepts-dolly-status", async (
            [FromBody] FleetTripConceptsDollyStatusWave23Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.ManageTripConceptDollyOrUnitStatusWave23Async(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { recordId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave23TripConceptsDollyStatus");
    }
}
