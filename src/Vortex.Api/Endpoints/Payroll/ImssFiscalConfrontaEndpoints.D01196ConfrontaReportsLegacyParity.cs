using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.FiscalAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ImssFiscalConfrontaEndpoints
{
    private static void MapD01196ConfrontaReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1060 brwReporteConfrontaCreditoInfonavit.aspx
        group.MapGet("/legacy/infonavit-confronta-report", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? monthNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryInfonavitConfrontaReportLegacyAsync(cid, fiscalYear, monthNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_InfonavitConfrontaReportD01196");

        // L1061 brwReporteConfrontaEmpleados.aspx
        group.MapGet("/legacy/employees-confronta-report", async (
            [FromQuery] int? batchId,
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryEmployeeConfrontaReportLegacyAsync(cid, batchId, employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_EmployeesConfrontaReportD01196");

        // L1062 brwReporteConfrontaMovimientos.aspx
        group.MapGet("/legacy/movements-confronta-report", async (
            [FromQuery] string? movementType,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMovementConfrontaReportLegacyAsync(cid, null, null, movementType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_MovementsConfrontaReportD01196");

        // L1063 brwReporteConfrontaMovimientosFecha.aspx
        group.MapGet("/legacy/movements-confronta-by-date-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? movementType,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMovementConfrontaReportLegacyAsync(cid, startDateUtc, endDateUtc, movementType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_MovementsConfrontaByDateReportD01196");
    }
}
