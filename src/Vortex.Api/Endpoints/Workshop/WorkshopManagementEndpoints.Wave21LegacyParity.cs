using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapWave21WorkshopOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave21/accessories-fixed-assets-stores", async (
            [FromBody] WorkshopAccessoriesFixedAssetStoreWave21Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var res = await service.ManageAccessoriesFixedAssetOrStoreWave21Async(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(new { recordId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_Wave21AccessoriesFixedAssetsStores");
    }
}
