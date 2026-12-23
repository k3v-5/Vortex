using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapWave03WorkersAndSeveranceLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/workers-cover-report", async (
            [FromQuery] string? employeeNumber,
            [FromQuery] string? fullName,
            [FromQuery] string? department,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWorkersCoverReportWave03Async(cid, employeeNumber, fullName, department, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_WorkersCoverReportWave03");

        group.MapPost("/legacy/workers-cover-report/export", async (
            [FromBody] ExportWorkersCoverWave03Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ExportWorkersCoverWave03Request> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ExportWorkersCoverWave03Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_ExportWorkersCoverWave03");

        group.MapGet("/legacy/workers-kardex-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] string? department,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWorkersKardexReportWave03Async(cid, employeeSearch, department, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_WorkersKardexReportWave03");

        group.MapGet("/legacy/retroactive-report", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] string? department,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryRetroactiveReportWave03Async(cid, fiscalYear, department, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_RetroactiveReportWave03");

        group.MapGet("/legacy/severance-followup-report", async (
            [FromQuery] string? workerSearch,
            [FromQuery] bool? onlyPending,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QuerySeveranceFollowupWave03Async(cid, workerSearch, onlyPending, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_SeveranceFollowupReportWave03");

        group.MapPost("/legacy/severance-followup-report/return-tool", async (
            [FromBody] ReturnSeveranceToolWave03Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ReturnSeveranceToolWave03Request> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ReturnSeveranceToolWave03Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_ReturnSeveranceToolWave03");
    }
}
