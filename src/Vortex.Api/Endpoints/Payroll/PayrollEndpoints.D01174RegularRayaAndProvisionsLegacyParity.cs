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
    private static void MapD01174RegularRayaAndProvisionsLegacyParity(RouteGroupBuilder payrollGroup)
    {
        payrollGroup.MapGet("/regular-raya-list", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodId,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? employeeName,
            [FromQuery] string? rfc,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? fiscalScheme,
            [FromQuery] int? departmentId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPayrollRegularListaRayaLegacyAsync(
                cid, periodId, payrollNumber, employeeName, rfc, payrollCatalogId, fiscalScheme, departmentId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_QueryRegularRayaList");

        payrollGroup.MapPost("/regular-raya-list", async (
            [FromBody] SavePayrollRegularListaRayaLineLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollRegularListaRayaLineLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_SaveRegularRayaLine");

        payrollGroup.MapGet("/provisions-report", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodId,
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
            var res = await service.QueryPayrollProvisionsReportLegacyAsync(
                cid, periodId, payrollNumber, employeeName, rfc, payrollCatalogId, fiscalScheme, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_QueryProvisionsReport");

        payrollGroup.MapPost("/provisions-report", async (
            [FromBody] SavePayrollProvisionReportLineLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePayrollProvisionReportLineLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01174_SaveProvisionReportLine");
    }
}
