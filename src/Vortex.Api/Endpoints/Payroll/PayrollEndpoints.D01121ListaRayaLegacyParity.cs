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
    private static void MapD01121ListaRayaLegacyParity(RouteGroupBuilder payrollGroup)
    {
        payrollGroup.MapGet("/legacy/lista-raya/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetListaRayaCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01121_GetListaRayaCatalogs");

        payrollGroup.MapGet("/legacy/lista-raya-accumulated", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? status,
            [FromQuery] string? rfc,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? fiscalScheme,
            [FromQuery] string? fiscalAccountCode,
            [FromQuery] string? nonFiscalAccountCode,
            [FromQuery] int? periodFromId,
            [FromQuery] int? periodToId,
            [FromQuery] int? periodTypeId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var filter = new ListaRayaAccumulatedFilterRequest(
                cid, startDate, endDate, payrollNumber, operatorName, status, rfc,
                payrollCatalogId, fiscalScheme, fiscalAccountCode, nonFiscalAccountCode,
                periodFromId, periodToId, periodTypeId);

            var res = await service.GetListaRayaAccumulatedReportLegacyAsync(filter, stampedOnly: false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01121_GetListaRayaAccumulated");

        payrollGroup.MapGet("/legacy/lista-raya-stamped-accumulated", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? payrollNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? status,
            [FromQuery] string? rfc,
            [FromQuery] int? payrollCatalogId,
            [FromQuery] int? fiscalScheme,
            [FromQuery] string? fiscalAccountCode,
            [FromQuery] string? nonFiscalAccountCode,
            [FromQuery] int? periodFromId,
            [FromQuery] int? periodToId,
            [FromQuery] int? periodTypeId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var filter = new ListaRayaAccumulatedFilterRequest(
                cid, startDate, endDate, payrollNumber, operatorName, status, rfc,
                payrollCatalogId, fiscalScheme, fiscalAccountCode, nonFiscalAccountCode,
                periodFromId, periodToId, periodTypeId);

            var res = await service.GetListaRayaAccumulatedReportLegacyAsync(filter, stampedOnly: true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Payroll_D01121_GetListaRayaStampedAccumulated");
    }
}
