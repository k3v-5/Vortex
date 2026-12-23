using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class IsoQualityDocumentsEndpointsIsoCatalogsParity
{
    public static void MapIsoCatalogsParity(RouteGroupBuilder isoQualityGroup)
    {
        // 1. Final Dispositions
        isoQualityGroup.MapPost("/legacy-final-dispositions/save", async (
            [FromBody] SaveIsoFinalDispositionLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveFinalDispositionLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = $"El registro <b> {result.Value.Id} </b> fue actualizado!.", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_SaveFinalDispositionLegacy");

        isoQualityGroup.MapDelete("/legacy-final-dispositions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteFinalDispositionLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_DeleteFinalDispositionLegacy");

        isoQualityGroup.MapGet("/legacy-final-dispositions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFinalDispositionByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetFinalDispositionByIdLegacy");

        isoQualityGroup.MapGet("/legacy-final-dispositions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFinalDispositionsLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetFinalDispositionsLegacy");

        // 2. Hierarchies
        isoQualityGroup.MapPost("/legacy-hierarchies/save", async (
            [FromBody] SaveIsoHierarchyLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveHierarchyLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = $"El registro <b> {result.Value.Id} </b> fue actualizado!.", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_SaveHierarchyLegacy");

        isoQualityGroup.MapDelete("/legacy-hierarchies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteHierarchyLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_DeleteHierarchyLegacy");

        isoQualityGroup.MapGet("/legacy-hierarchies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetHierarchyByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetHierarchyByIdLegacy");

        isoQualityGroup.MapGet("/legacy-hierarchies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetHierarchiesLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetHierarchiesLegacy");

        // 3. Uncontrolled Copy Catalogs
        isoQualityGroup.MapPost("/legacy-uncontrolled-copy-catalogs/save", async (
            [FromBody] SaveIsoUncontrolledCopyCatalogLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveUncontrolledCopyCatalogLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = $"El registro <b> {result.Value.Id} </b> fue actualizado!.", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_SaveUncontrolledCopyCatalogLegacy");

        isoQualityGroup.MapDelete("/legacy-uncontrolled-copy-catalogs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteUncontrolledCopyCatalogLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_DeleteUncontrolledCopyCatalogLegacy");

        isoQualityGroup.MapGet("/legacy-uncontrolled-copy-catalogs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetUncontrolledCopyCatalogByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetUncontrolledCopyCatalogByIdLegacy");

        isoQualityGroup.MapGet("/legacy-uncontrolled-copy-catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetUncontrolledCopyCatalogsLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetUncontrolledCopyCatalogsLegacy");

        // 4. Retention Times
        isoQualityGroup.MapPost("/legacy-retention-times/save", async (
            [FromBody] SaveIsoRetentionTimeLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveRetentionTimeLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = $"El registro <b> {result.Value.Id} </b> fue actualizado!.", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_SaveRetentionTimeLegacy");

        isoQualityGroup.MapDelete("/legacy-retention-times/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteRetentionTimeLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_DeleteRetentionTimeLegacy");

        isoQualityGroup.MapGet("/legacy-retention-times/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetRetentionTimeByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetRetentionTimeByIdLegacy");

        isoQualityGroup.MapGet("/legacy-retention-times", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetRetentionTimesLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetRetentionTimesLegacy");

        // 5. Document Types
        isoQualityGroup.MapPost("/legacy-document-types/save", async (
            [FromBody] SaveIsoDocumentTypeLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveDocumentTypeLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = $"El registro <b> {result.Value.Id} </b> fue actualizado!.", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_SaveDocumentTypeLegacy");

        isoQualityGroup.MapDelete("/legacy-document-types/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteDocumentTypeLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_DeleteDocumentTypeLegacy");

        isoQualityGroup.MapGet("/legacy-document-types/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDocumentTypeByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetDocumentTypeByIdLegacy");

        isoQualityGroup.MapGet("/legacy-document-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIsoQualityDocumentService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDocumentTypesLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("IsoQuality_GetDocumentTypesLegacy");
    }
}
