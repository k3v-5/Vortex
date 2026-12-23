using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01199TrailerBrakeWearReportLegacyParity(RouteGroupBuilder group)
    {
        // L1081 brwreportedesgastefrenosremolque.aspx
        group.MapGet("/legacy/trailer-brake-wear-report", async (
            [FromQuery] string? trailerNumber,
            [FromQuery] string? verdict,
            [FromQuery] bool? onlyNonCompliant,
            [FromQuery] decimal? liningWearThresholdMm,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTrailerBrakeWearReportLegacyAsync(
                cid,
                trailerNumber,
                verdict,
                onlyNonCompliant ?? false,
                liningWearThresholdMm ?? 6.0m,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_TrailerBrakeWearReportD01199");
    }
}
