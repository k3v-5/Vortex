using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapWave15PayrollOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/wave15/worker-taxes-report", async (
            [FromQuery] int? employeeId,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetWorkerTaxesReportWave15Async(cid, employeeId, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_Wave15WorkerTaxesReport");
    }
}
