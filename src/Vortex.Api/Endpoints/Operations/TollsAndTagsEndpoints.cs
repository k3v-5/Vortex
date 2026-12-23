using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class TollsAndTagsEndpoints
{
    public static IEndpointRouteBuilder MapTollsAndTagsEndpoints(this IEndpointRouteBuilder app)
    {
        var tollGroup = app.MapGroup("/api/v1/tolls-and-tags").WithTags("TollsAndTags");

        tollGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetDashboardSummaryAsync(companyId, ct);
            return Results.Ok(summary);
        }).WithName("TollTag_GetDashboardSummary");

        tollGroup.MapGet("/booths", async (
            int? companyId,
            string? status,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTollBoothsAsync(companyId, status, ct);
            return Results.Ok(list);
        }).WithName("TollTag_GetBooths");

        tollGroup.MapGet("/booths/{id:int}", async (
            int id,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var booth = await service.GetTollBoothByIdAsync(id, companyId, ct);
            return booth != null ? Results.Ok(booth) : Results.NotFound(new { message = $"Caseta #{id} no encontrada." });
        }).WithName("TollTag_GetBoothById");

        tollGroup.MapPost("/booths", async (
            CreateHighwayTollBoothDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateTollBoothAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/tolls-and-tags/booths/{created.Id}", created);
        }).WithName("TollTag_CreateBooth");

        tollGroup.MapPut("/booths/{id:int}", async (
            int id,
            UpdateHighwayTollBoothDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var updated = await service.UpdateTollBoothAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("TollTag_UpdateBooth");

        tollGroup.MapGet("/tags", async (
            int? companyId,
            string? status,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var list = await service.GetElectronicTollTagsAsync(companyId, status, ct);
            return Results.Ok(list);
        }).WithName("TollTag_GetTags");

        tollGroup.MapGet("/tags/{id:int}", async (
            int id,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var tag = await service.GetElectronicTollTagByIdAsync(id, companyId, ct);
            return tag != null ? Results.Ok(tag) : Results.NotFound(new { message = $"Tag #{id} no encontrado." });
        }).WithName("TollTag_GetTagById");

        tollGroup.MapPost("/tags", async (
            CreateElectronicTollTagDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateElectronicTollTagAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/tolls-and-tags/tags/{created.Id}", created);
        }).WithName("TollTag_CreateTag");

        tollGroup.MapPut("/tags/{id:int}", async (
            int id,
            UpdateElectronicTollTagDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var updated = await service.UpdateElectronicTollTagAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("TollTag_UpdateTag");

        tollGroup.MapGet("/routes", async (
            int? companyId,
            string? status,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTollRouteConfigsAsync(companyId, status, ct);
            return Results.Ok(list);
        }).WithName("TollTag_GetRoutes");

        tollGroup.MapGet("/routes/{id:int}", async (
            int id,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var route = await service.GetTollRouteConfigByIdAsync(id, companyId, ct);
            return route != null ? Results.Ok(route) : Results.NotFound(new { message = $"Ruta de casetas #{id} no encontrada." });
        }).WithName("TollTag_GetRouteById");

        tollGroup.MapPost("/routes", async (
            CreateTollRouteConfigDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateTollRouteConfigAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/tolls-and-tags/routes/{created.Id}", created);
        }).WithName("TollTag_CreateRoute");

        tollGroup.MapPut("/routes/{id:int}", async (
            int id,
            UpdateTollRouteConfigDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var updated = await service.UpdateTollRouteConfigAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("TollTag_UpdateRoute");

        tollGroup.MapGet("/crosses", async (
            int? companyId,
            string? matchedStatus,
            string? tagNumber,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTollCrossRecordsAsync(companyId, matchedStatus, tagNumber, ct);
            return Results.Ok(list);
        }).WithName("TollTag_GetCrosses");

        tollGroup.MapGet("/crosses/{id:int}", async (
            int id,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var cross = await service.GetTollCrossRecordByIdAsync(id, companyId, ct);
            return cross != null ? Results.Ok(cross) : Results.NotFound(new { message = $"Registro de cruce #{id} no encontrado." });
        }).WithName("TollTag_GetCrossById");

        tollGroup.MapPost("/crosses", async (
            CreateTollCrossRecordDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateTollCrossRecordAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/tolls-and-tags/crosses/{created.Id}", created);
        }).WithName("TollTag_CreateCross");

        tollGroup.MapPost("/crosses/{id:int}/reconcile", async (
            int id,
            ReconcileTollCrossDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var updated = await service.ReconcileTollCrossAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("TollTag_ReconcileCross");

        tollGroup.MapPost("/crosses/{id:int}/associate-invoice", async (
            int id,
            AssociateSatInvoiceUuidDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var updated = await service.AssociateSatInvoiceUuidAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("TollTag_AssociateInvoice");

        tollGroup.MapPost("/crosses/{id:int}/approve", async (
            int id,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var updated = await service.ApproveTollCrossForSettlementAsync(id, companyId, ct);
            return Results.Ok(updated);
        }).WithName("TollTag_ApproveSettlement");

        tollGroup.MapGet("/disputes", async (
            int? companyId,
            string? claimStatus,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTollDisputeClaimsAsync(companyId, claimStatus, ct);
            return Results.Ok(list);
        }).WithName("TollTag_GetDisputes");

        tollGroup.MapGet("/disputes/{id:int}", async (
            int id,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var claim = await service.GetTollDisputeClaimByIdAsync(id, companyId, ct);
            return claim != null ? Results.Ok(claim) : Results.NotFound(new { message = $"Reclamación #{id} no encontrada." });
        }).WithName("TollTag_GetDisputeById");

        tollGroup.MapPost("/disputes", async (
            CreateTollDisputeClaimDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateTollDisputeClaimAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/tolls-and-tags/disputes/{created.Id}", created);
        }).WithName("TollTag_CreateDispute");

        tollGroup.MapPost("/disputes/{id:int}/resolve", async (
            int id,
            ResolveTollDisputeClaimDto dto,
            int? companyId,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var resolved = await service.ResolveTollDisputeClaimAsync(id, dto, companyId, ct);
            return Results.Ok(resolved);
        }).WithName("TollTag_ResolveDispute");

        tollGroup.MapPost("/booths/legacy", async (
            SaveLegacyTollBoothRequest request,
            int? companyId,
            ITenantContext tenantContext,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : request.CompanyId);
            var adjusted = request with { CompanyId = cid > 0 ? cid : 1, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveLegacyTollBoothAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollTag_SaveLegacyBooth");

        tollGroup.MapDelete("/booths/legacy/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteLegacyTollBoothAsync(id, cid, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollTag_DeleteLegacyBooth");

        tollGroup.MapPost("/crosses/unreconciled", async (
            SaveUnreconciledTollCrossRequest request,
            int? companyId,
            ITenantContext tenantContext,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : request.CompanyId);
            var adjusted = request with { CompanyId = cid > 0 ? cid : 1, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveUnreconciledTollCrossAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollTag_SaveUnreconciledCross");

        tollGroup.MapPost("/crosses/unreconciled/delete-batch", async (
            [FromBody] List<int> ids,
            int? companyId,
            ITenantContext tenantContext,
            ITollAndTagService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteUnreconciledTollCrossBatchAsync(ids, cid, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TollTag_DeleteUnreconciledCrossBatch");

        return app;
    }
}
