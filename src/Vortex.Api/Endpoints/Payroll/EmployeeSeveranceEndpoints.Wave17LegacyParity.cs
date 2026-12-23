using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeSeveranceEndpoints
{
    private static void MapWave17EmployeeSeveranceOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave17/manage", async (
            [FromBody] ManageSeveranceConceptWave17Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeSeveranceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ManageSeveranceConceptWave17Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { netPayableAmount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EmployeeSeverance_Wave17ManageConcept");
    }
}
