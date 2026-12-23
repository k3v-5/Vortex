using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    private static void MapAutomaticReportsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/automatic-reports/v1/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetAutomaticReportV1LegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_GetV1Legacy");

        group.MapPost("/automatic-reports/v1/legacy", async (
            [FromBody] SaveAutomaticReportV1Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveAutomaticReportV1LegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_SaveV1Legacy");

        group.MapPost("/automatic-reports/v1/legacy/relations", async (
            [FromBody] AddAutomaticReportRelationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.AddAutomaticReportRelationLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_AddV1RelationLegacy");

        group.MapDelete("/automatic-reports/v1/legacy/relations/{relationId:int}", async (
            int relationId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.RemoveAutomaticReportRelationLegacyAsync(cid, relationId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_RemoveV1RelationLegacy");

        group.MapPost("/automatic-reports/v1/legacy/slots", async (
            [FromBody] AddAutomaticReportSlotRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.AddAutomaticReportSlotLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_AddV1SlotLegacy");

        group.MapDelete("/automatic-reports/v1/legacy/slots/{slotId:int}", async (
            int slotId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.RemoveAutomaticReportSlotLegacyAsync(cid, slotId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_RemoveV1SlotLegacy");

        group.MapDelete("/automatic-reports/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteAutomaticReportLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_DeleteLegacy");

        group.MapGet("/automatic-reports/v2/legacy/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetAutomaticReportV2CatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_GetV2CatalogsLegacy");

        group.MapGet("/automatic-reports/v2/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetAutomaticReportV2LegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_GetV2Legacy");

        group.MapPost("/automatic-reports/v2/legacy", async (
            [FromBody] SaveAutomaticReportV2Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveAutomaticReportV2LegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_SaveV2Legacy");

        group.MapGet("/automatic-reports/v2/legacy/{scheduleId:int}/columns", async (
            int scheduleId,
            [FromQuery] string reportType,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListAutomaticReportColumnsLegacyAsync(cid, scheduleId, reportType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_ListV2ColumnsLegacy");

        group.MapPost("/automatic-reports/v2/legacy/columns/move", async (
            [FromBody] MoveReportColumnOrderRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.MoveAutomaticReportColumnOrderLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_MoveV2ColumnOrderLegacy");

        group.MapPut("/automatic-reports/v2/legacy/columns/show", async (
            [FromBody] UpdateReportColumnShowRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.UpdateAutomaticReportColumnShowLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_UpdateV2ColumnShowLegacy");

        group.MapPut("/automatic-reports/v2/legacy/columns/alias", async (
            [FromBody] UpdateReportColumnAliasRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.UpdateAutomaticReportColumnAliasLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_UpdateV2ColumnAliasLegacy");

        group.MapPut("/automatic-reports/v2/legacy/link-generic", async (
            [FromBody] LinkGenericReportRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.LinkGenericReportToAutomaticReportLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_LinkGenericReportLegacy");

        group.MapPost("/automatic-reports/v2/legacy/generic-param", async (
            [FromBody] SaveGenericReportParamValueRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveAutomaticReportGenericParamLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_SaveGenericParamLegacy");
    }
}
