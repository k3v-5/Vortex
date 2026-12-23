using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapSubLotD01160KpiUserAssignmentsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/kpi-user-assignments", async (
            int targetUserId,
            string? nameFilter,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetUserKpiChartAssignmentsLegacyAsync(resolvedCompanyId, targetUserId, nameFilter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetUserKpiChartAssignmentsD01160");

        group.MapPost("/kpi-user-assignments/assign", async (
            AssignKpiChartsToUserLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.AssignKpiChartsToUserLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(new { assigned = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AssignKpiChartsToUserD01160");

        group.MapPost("/kpi-user-assignments/unassign", async (
            UnassignKpiChartsFromUserLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.UnassignKpiChartsFromUserLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(new { unassigned = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnassignKpiChartsFromUserD01160");
    }
}
