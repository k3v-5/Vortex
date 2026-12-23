using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.YardManagement;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementEndpoints
{
    private static void MapWave20YardOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave20/vin-services-schedule", async (
            [FromBody] YardVinServiceScheduleWave20Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.UpdateYardVinServiceScheduleWave20Async(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("YardManagement_Wave20VinServicesSchedule");
    }
}
