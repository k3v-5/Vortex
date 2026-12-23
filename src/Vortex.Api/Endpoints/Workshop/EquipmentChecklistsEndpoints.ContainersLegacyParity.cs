using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.EquipmentChecklist.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class EquipmentChecklistsEndpoints
{
    private static void MapContainersLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/containers/legacy/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetContainerLegacyCatalogsAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_GetContainerLegacyCatalogs");

        group.MapPost("/containers/legacy/search", async (
            [FromBody] SearchContainerInventoryLegacyRequest filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SearchContainersLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_SearchContainersLegacy");

        group.MapPost("/containers/legacy", async (
            [FromBody] SaveContainerInventoryLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveContainerLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_SaveContainerLegacy");

        group.MapPut("/containers/legacy/{id:int}/entry-date", async (
            int id,
            [FromBody] UpdateContainerEntryDateLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.UpdateContainerEntryDateLegacyAsync(cid, id, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_UpdateContainerEntryDateLegacy");

        group.MapDelete("/containers/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.CancelContainerLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_CancelContainerLegacy");

        group.MapGet("/containers/legacy/{id:int}/attachments", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetContainerAttachmentsLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_GetContainerAttachmentsLegacy");

        group.MapPost("/containers/legacy/{id:int}/attachments", async (
            int id,
            [FromBody] AddContainerAttachmentLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.AddContainerAttachmentLegacyAsync(cid, id, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_AddContainerAttachmentLegacy");

        group.MapDelete("/containers/legacy/{id:int}/attachments/{attachmentId:int}", async (
            int id,
            int attachmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveContainerCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteContainerAttachmentLegacyAsync(cid, id, attachmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("EquipmentChecklist_DeleteContainerAttachmentLegacy");
    }

    private static int ResolveContainerCid(int? q, int? h, int? b, ITenantContext ctx) =>
        q is > 0 ? q.Value : (h is > 0 ? h.Value : (b is > 0 ? b.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));
}
