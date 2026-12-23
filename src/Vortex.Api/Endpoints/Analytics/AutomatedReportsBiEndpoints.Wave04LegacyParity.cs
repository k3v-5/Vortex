using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    private static void MapWave04AsyncReportsEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/wave04/async-reports-queue", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetAsyncReportsQueueWave04Async(cid, status, search, fromUtc, toUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_Wave04AsyncReportsQueue");
    }
}
