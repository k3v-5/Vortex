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
    private static void MapD01197DomainConfrontaReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1064 brwReporteConfrontaNombres.aspx
        group.MapGet("/legacy/names-confronta-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDomainConfrontaReportLegacyAsync(cid, "NOMBRES", employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_NamesConfrontaReportD01197");

        // L1065 brwReporteConfrontaNSS.aspx
        group.MapGet("/legacy/nss-confronta-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDomainConfrontaReportLegacyAsync(cid, "NSS", employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_NssConfrontaReportD01197");

        // L1066 brwReporteConfrontaSalarios.aspx
        group.MapGet("/legacy/salaries-confronta-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDomainConfrontaReportLegacyAsync(cid, "SALARIOS", employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_SalariesConfrontaReportD01197");

        // L1067 brwReporteConfrontaTrabajadoresFonacot.aspx
        group.MapGet("/legacy/fonacot-confronta-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryFonacotConfrontaReportLegacyAsync(cid, employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_FonacotConfrontaReportD01197");

        // L1068 brwReporteConfrontaValorDescuento.aspx
        group.MapGet("/legacy/discount-value-confronta-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDomainConfrontaReportLegacyAsync(cid, "VALOR_DESCUENTO", employeeSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FiscalConfronta_DiscountValueConfrontaReportD01197");
    }
}
