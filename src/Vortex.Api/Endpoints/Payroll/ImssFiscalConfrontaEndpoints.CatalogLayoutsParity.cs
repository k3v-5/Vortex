using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FiscalAudit.DTOs;
using Vortex.Application.Features.FiscalAudit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ImssFiscalConfrontaEndpoints
{
    private static void MapCatalogLayoutsParity(RouteGroupBuilder fiscalConfrontaGroup)
    {
        fiscalConfrontaGroup.MapGet("/catalog-layouts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCatalogLayoutDownloadsAsync(cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_GetCatalogLayoutDownloads");

        fiscalConfrontaGroup.MapPost("/catalog-layouts/upload", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ExecuteCatalogLayoutRequest request,
            ITenantContext tenantContext,
            IImssFiscalConfrontaService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var adjusted = request with { UploadedBy = tenantContext.CurrentUser ?? request.UploadedBy };
            var result = await service.ExecuteCatalogLayoutUploadAsync(adjusted, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FiscalConfronta_ExecuteCatalogLayoutUpload");
    }
}
