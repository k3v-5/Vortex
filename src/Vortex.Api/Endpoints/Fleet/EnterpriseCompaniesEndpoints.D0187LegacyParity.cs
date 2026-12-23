using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class EnterpriseCompaniesEndpointsD0187LegacyParity
{
    public static void MapCompanyParametersLegacyParity(RouteGroupBuilder enterpriseGroup)
    {
        enterpriseGroup.MapGet("/legacy/company-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyParamTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetCompanyParametersLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Enterprise_GetCompanyParametersLegacy");

        enterpriseGroup.MapPut("/legacy/company-parameters/{id:int}", async (
            int id,
            [FromBody] SaveCompanyParametersLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = id > 0 ? id : ResolveStrictCompanyParamTenantId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid };
            var result = await service.SaveCompanyParametersLegacyAsync(normalized, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Enterprise_SaveCompanyParametersLegacy");

        enterpriseGroup.MapPost("/legacy/company-parameters/{id:int}/certificate", async (
            int id,
            [FromBody] ValidateCompanyCertificateLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = id > 0 ? id : ResolveStrictCompanyParamTenantId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid };
            var result = await service.ValidateAndSaveCompanyCertificateLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Enterprise_ValidateCompanyCertificateLegacy");
    }

    private static int ResolveStrictCompanyParamTenantId(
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
