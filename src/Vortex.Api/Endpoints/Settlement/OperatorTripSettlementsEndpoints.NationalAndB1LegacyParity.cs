using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.OperatorTripSettlements.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class OperatorTripSettlementsEndpoints
{
    private static int ResolveStrictSettlementCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx) =>
        queryCompanyId is > 0 ? queryCompanyId.Value
        : headerCompanyId is > 0 ? headerCompanyId.Value
        : bodyCompanyId is > 0 ? bodyCompanyId.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;

    private static void MapLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/comments-catalog/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListSettlementCommentsCatalogLegacyAsync(cid, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_ListCommentsCatalogLegacy");

        group.MapPost("/comments-catalog/legacy", async (
            [FromBody] SaveSettlementCommentLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveSettlementCommentCatalogLegacyAsync(request with { CompanyId = cid }, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_SaveCommentCatalogLegacy");

        group.MapDelete("/comments-catalog/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteSettlementCommentCatalogLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_DeleteCommentCatalogLegacy");

        group.MapPost("/settlements/national/legacy-preview", async (
            [FromBody] NationalSettlementLegacyPreviewRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CalculateNationalSettlementLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_CalculateNationalPreviewLegacy");

        group.MapPost("/settlements/national/legacy", async (
            [FromBody] SaveNationalSettlementLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveNationalSettlementLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_SaveNationalLegacy");

        group.MapPost("/settlements/b1/legacy-preview", async (
            [FromBody] B1SettlementLegacyPreviewRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CalculateB1SettlementLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_CalculateB1PreviewLegacy");

        group.MapPost("/settlements/b1/legacy", async (
            [FromBody] SaveB1SettlementLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveB1SettlementLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_SaveB1Legacy");
    }
}
