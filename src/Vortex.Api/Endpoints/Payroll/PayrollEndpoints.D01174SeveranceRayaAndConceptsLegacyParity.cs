using System;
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
    private static void MapD01174SeveranceRayaAndConceptsLegacyParity(RouteGroupBuilder payrollGroup)
    {
        payrollGroup.MapGet("/severance-raya-list", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? employeeName,
            [FromQuery] string? rfc,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? fiscalScheme,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollSeveranceRayaListLegacyAsync(
                cid, startDateUtc, endDateUtc, payrollNumber, employeeName, rfc, payrollCatalogId, fiscalScheme, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_QuerySeveranceRayaList");

        payrollGroup.MapPost("/severance-raya-list", async (
            [FromBody] SavePayrollSeveranceRayaLineLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollSeveranceRayaLineLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_SaveSeveranceRayaLine");

        payrollGroup.MapGet("/severance-raya-employer-obligations", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? employeeName,
            [FromQuery] string? rfc,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? fiscalScheme,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollSeveranceEmployerObligationsLegacyAsync(
                cid, startDateUtc, endDateUtc, payrollNumber, employeeName, rfc, payrollCatalogId, fiscalScheme, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_QuerySeveranceEmployerObligations");

        payrollGroup.MapPost("/severance-raya-employer-obligations", async (
            [FromBody] SavePayrollSeveranceEmployerObligationLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollSeveranceEmployerObligationLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_SaveSeveranceEmployerObligation");

        payrollGroup.MapGet("/severance-concept-totals/by-period", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodTypeId,
            [FromQuery] int? periodFromId,
            [FromQuery] int? periodToId,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] string? periodFromLabel,
            [FromQuery] string? periodToLabel,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollSeveranceConceptSummaryByDeptPeriodLegacyAsync(
                cid, periodTypeId, periodFromId, periodToId, payrollCatalogId, periodFromLabel, periodToLabel, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_QuerySeveranceConceptByPeriod");

        payrollGroup.MapPost("/severance-concept-totals/by-period", async (
            [FromBody] SavePayrollSeveranceConceptByDeptPeriodLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollSeveranceConceptByDeptPeriodLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_SaveSeveranceConceptByPeriod");

        payrollGroup.MapGet("/severance-concept-totals/by-date", async (
            [FromQuery] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? monthNumber,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollSeveranceConceptSummaryByDateLegacyAsync(cid, fiscalYear, monthNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_QuerySeveranceConceptByDate");

        payrollGroup.MapPost("/severance-concept-totals/by-date", async (
            [FromBody] SavePayrollSeveranceConceptByDateLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollSeveranceConceptByDateLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_SaveSeveranceConceptByDate");
    }
}
