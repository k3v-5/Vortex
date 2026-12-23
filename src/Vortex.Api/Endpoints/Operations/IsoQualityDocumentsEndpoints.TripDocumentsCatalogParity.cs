using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class IsoQualityDocumentsEndpointsTripDocumentsCatalogParity
{
    public static void MapTripDocumentsCatalogParity(RouteGroupBuilder isoQualityGroup)
    {
        isoQualityGroup.MapPost("/legacy-trip-documents-catalog/save", async (
            [FromBody] SaveTripDocumentCatalogLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveTripDocumentCatalogLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = "Guardado Correctamente", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_SaveTripDocumentCatalogLegacy");

        isoQualityGroup.MapDelete("/legacy-trip-documents-catalog/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteTripDocumentCatalogLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_DeleteTripDocumentCatalogLegacy");

        isoQualityGroup.MapGet("/legacy-trip-documents-catalog/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTripDocumentCatalogByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("IsoQuality_GetTripDocumentCatalogByIdLegacy");

        isoQualityGroup.MapGet("/legacy-trip-documents-catalog", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTripDocumentCatalogsLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetTripDocumentCatalogsLegacy");
    }
}
