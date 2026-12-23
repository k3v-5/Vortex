using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeSavingsEndpoints
{
    private static void MapD01193SavingsReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1043 brwReporteCajadeAhorroAportaciones.aspx
        group.MapGet("/legacy/contributions-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? contributionId,
            [FromQuery] string? contributionFolio,
            [FromQuery] string? employeeSearch,
            [FromQuery] decimal? contributionAmount,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QuerySavingsContributionsReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                contributionId,
                contributionFolio,
                employeeSearch,
                contributionAmount,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EmployeeSavings_ContributionsReportD01193");

        // L1044 brwReporteCajadeAhorroPrestamos.aspx
        group.MapGet("/legacy/loans-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? loanId,
            [FromQuery] string? loanFolio,
            [FromQuery] string? employeeSearch,
            [FromQuery] decimal? installmentAmount,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QuerySavingsLoansReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                loanId,
                loanFolio,
                employeeSearch,
                installmentAmount,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EmployeeSavings_LoansReportD01193");
    }
}
