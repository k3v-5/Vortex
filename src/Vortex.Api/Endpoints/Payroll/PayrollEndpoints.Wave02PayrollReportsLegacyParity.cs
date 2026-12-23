using System;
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
    private static void MapWave02PayrollReportsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/aguinaldo-provisions-report", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] string? employeeSearch,
            [FromQuery] string? rfc,
            [FromQuery] string? department,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryAguinaldoProvisionsWave02Async(cid, fiscalYear, employeeSearch, rfc, department, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_AguinaldoProvisionsReportWave02");

        group.MapGet("/legacy/stamped-payroll-receipts-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? folio,
            [FromQuery] string? series,
            [FromQuery] int? employeeId,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryStampedPayrollReceiptsWave02Async(cid, startDateUtc, endDateUtc, folio, series, employeeId, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_StampedReceiptsReportWave02");

        group.MapPost("/legacy/stamped-payroll-receipts-report/stamp", async (
            [FromBody] StampPayrollReceiptsWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<StampPayrollReceiptsWave02Request> validator,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.StampPayrollReceiptsWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_StampReceiptsWave02");

        group.MapGet("/legacy/payroll-xml-stamping-report", async (
            [FromQuery] string? periodType,
            [FromQuery] int? periodIdFrom,
            [FromQuery] int? periodIdTo,
            [FromQuery] string? employeeSearch,
            [FromQuery] string? department,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPayrollXmlStampingReportWave02Async(cid, periodType, periodIdFrom, periodIdTo, employeeSearch, department, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_XmlStampingReportWave02");

        group.MapGet("/legacy/workers-master-report", async (
            [FromQuery] string? employeeNumber,
            [FromQuery] string? fullName,
            [FromQuery] string? rfc,
            [FromQuery] string? curp,
            [FromQuery] string? nss,
            [FromQuery] string? clabe,
            [FromQuery] string? bankAccount,
            [FromQuery] string? postalCode,
            [FromQuery] string? department,
            [FromQuery] string? position,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWorkersMasterReportWave02Async(cid, employeeNumber, fullName, rfc, curp, nss, clabe, bankAccount, postalCode, department, position, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_WorkersMasterReportWave02");
    }
}
