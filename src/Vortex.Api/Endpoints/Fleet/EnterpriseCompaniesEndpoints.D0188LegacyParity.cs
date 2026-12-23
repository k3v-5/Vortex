using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class EnterpriseCompaniesEndpointsD0188LegacyParity
{
    public static void MapCompanyPayrollRiskLegacyParity(RouteGroupBuilder enterpriseGroup)
    {
        enterpriseGroup.MapGet("/legacy/work-risk-classes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListWorkRiskClassesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Enterprise_ListWorkRiskClassesLegacy");

        enterpriseGroup.MapGet("/legacy/payroll-risk-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListCompanyPayrollRiskParametersLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Enterprise_ListPayrollRiskParametersLegacy");

        enterpriseGroup.MapPut("/legacy/payroll-risk-parameters/{id:int}", async (
            int id,
            [FromBody] SaveCompanyPayrollRiskParametersLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = id > 0 ? id : ResolveStrictTenantId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveCompanyPayrollRiskParametersLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Enterprise_SavePayrollRiskParametersLegacy");
    }

    private static int ResolveStrictTenantId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext tenantContext)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
