using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Features.EquipmentChecklist.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class EquipmentChecklistsEndpoints
{
    private static void MapToolHandoverParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/handovers", async (
            [FromQuery] int? unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveHandoverCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetToolHandoversLegacyAsync(cid, unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetToolHandovers");

        group.MapGet("/handovers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveHandoverCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetToolHandoverByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetToolHandoverById");

        group.MapPost("/handovers", async (
            [FromBody] SaveEquipmentToolHandoverLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveHandoverCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var result = await service.SaveToolHandoverLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_SaveToolHandover");

        group.MapPost("/handovers/{id:int}/attachments", async (
            int id,
            [FromBody] UploadEquipmentHandoverAttachmentLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveHandoverCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var normalized = request with { IdEntrega = id };
            var result = await service.AttachHandoverPhotoLegacyAsync(cid, normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_AttachHandoverPhoto");
    }

    private static int ResolveHandoverCid(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId is > 0 ? companyId.Value
        : (companyIdHeader is > 0 ? companyIdHeader.Value
        : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0));
}
