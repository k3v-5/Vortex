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
    private static void MapD01175DeptTotalsAndVariabilityLegacyParity(RouteGroupBuilder payrollGroup)
    {
        payrollGroup.MapGet("/department-concept-totals", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodTypeId,
            [FromQuery] int? periodFromId,
            [FromQuery] int? periodToId,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? categoryId,
            [FromQuery] string? periodFromLabel,
            [FromQuery] string? periodToLabel,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollDepartmentConceptSummaryLegacyAsync(
                cid, periodTypeId, periodFromId, periodToId, payrollCatalogId, categoryId, periodFromLabel, periodToLabel, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_QueryDepartmentConceptTotals");

        payrollGroup.MapPost("/department-concept-totals", async (
            [FromBody] SavePayrollDepartmentConceptLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollDepartmentConceptLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_SaveDepartmentConcept");

        payrollGroup.MapGet("/worker-department-concept-totals", async (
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
            var res = await service.QueryPayrollWorkerDeptConceptSummaryLegacyAsync(
                cid, periodTypeId, periodFromId, periodToId, payrollCatalogId, periodFromLabel, periodToLabel, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_QueryWorkerDeptConceptTotals");

        payrollGroup.MapPost("/worker-department-concept-totals", async (
            [FromBody] SavePayrollWorkerDeptConceptLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollWorkerDeptConceptLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_SaveWorkerDeptConcept");

        payrollGroup.MapGet("/variability-imss-report", async (
            [FromQuery] int? companyId,
            [FromQuery] int? bimesterNumber,
            [FromQuery] int? associatedPayrollId,
            [FromQuery] int? operatorId,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? employeeName,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollVariabilityImssLegacyAsync(
                cid, bimesterNumber, associatedPayrollId, operatorId, payrollNumber, employeeName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_QueryVariabilityImss");

        payrollGroup.MapPost("/variability-imss-report", async (
            [FromBody] SavePayrollVariabilityImssLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollVariabilityImssLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_SaveVariabilityImss");

        payrollGroup.MapPost("/variability-imss-report/apply-sbc", async (
            [FromBody] ApplyPayrollVariabilityBatchLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ApplyPayrollVariabilityBatchLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01175_ApplyVariabilitySbc");
    }
}
