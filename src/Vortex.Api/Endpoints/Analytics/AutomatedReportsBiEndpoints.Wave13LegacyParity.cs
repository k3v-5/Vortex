using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    private static void MapWave13ReportsPickEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave13/user-reports/manage", async (
            [FromBody] ManageUserReportAssignmentWave13Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ManageUserReportAssignmentWave13Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_Wave13ManageUserReports");

        group.MapGet("/wave13/clients-stamping-requirements", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAutomatedReportsBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetClientStampingRequirementsWave13Async(cid, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AutomatedReportsBi_Wave13ClientStampingRequirements");
    }
}
