using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01188AssetTrackingLegacyParity(RouteGroupBuilder fleetUnitsGroup)
    {
        fleetUnitsGroup.MapGet("/asset-tracking", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            int? unitId,
            string? assetName,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? ignitionFilter,
            bool? stoppedOnly,
            decimal? minSpeedKmH,
            decimal? maxSpeedKmH,
            int? topRows,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryAssetTrackingHistoryLegacyAsync(
                cid,
                unitId,
                assetName,
                startDateUtc,
                endDateUtc,
                ignitionFilter,
                stoppedOnly ?? false,
                minSpeedKmH,
                maxSpeedKmH,
                topRows ?? 500,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FleetUnits_D01188AssetTrackingLegacy");
    }
}
