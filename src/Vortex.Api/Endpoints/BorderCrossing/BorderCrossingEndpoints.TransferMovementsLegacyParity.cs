using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BorderCrossing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.BorderCrossing;

public static partial class BorderCrossingEndpoints
{
    private static void MapTransferMovementsLegacyParityEndpoints(RouteGroupBuilder borderCrossingGroup)
    {
        borderCrossingGroup.MapPost("/legacy/transfer-movements", async (
            [FromBody] SaveDrayageTransferMovementLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var res = await service.SaveDrayageTransferMovementLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_SaveTransferMovementLegacy");

        borderCrossingGroup.MapGet("/legacy/transfer-movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetDrayageTransferMovementByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("BorderCrossing_GetTransferMovementByIdLegacy");

        borderCrossingGroup.MapDelete("/legacy/transfer-movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeleteDrayageTransferMovementLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_DeleteTransferMovementLegacy");

        borderCrossingGroup.MapGet("/legacy/transfer-movements/find-trailer", async (
            [FromQuery] string? economicNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.FindTransferTrailerByEconomicNumberLegacyAsync(cid, economicNumber ?? string.Empty, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("BorderCrossing_FindTransferTrailerLegacy");

        borderCrossingGroup.MapGet("/legacy/transfer-movements/find-tractor", async (
            [FromQuery] string? economicNumber,
            [FromQuery] bool? esPropio,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.FindTransferTractorByEconomicNumberLegacyAsync(cid, economicNumber ?? string.Empty, esPropio ?? true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_FindTransferTractorLegacy");

        borderCrossingGroup.MapGet("/legacy/transfer-movements/find-order/{idPedido:int}", async (
            int idPedido,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.FindTransferOrderByIdLegacyAsync(cid, idPedido, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("BorderCrossing_FindTransferOrderLegacy");

        borderCrossingGroup.MapPost("/legacy/transfer-segments", async (
            [FromBody] SaveDrayageTransferSegmentLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var res = await service.SaveDrayageTransferSegmentLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_SaveTransferSegmentLegacy");

        borderCrossingGroup.MapGet("/legacy/transfer-segments/{idMovimientoTransfer:int}", async (
            int idMovimientoTransfer,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetDrayageTransferSegmentsLegacyAsync(cid, idMovimientoTransfer, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_GetTransferSegmentsLegacy");

        borderCrossingGroup.MapDelete("/legacy/transfer-segments/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeleteDrayageTransferSegmentLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_DeleteTransferSegmentLegacy");

        borderCrossingGroup.MapPut("/legacy/transfer-segments/trailer", async (
            [FromBody] UpdateDrayageTransferTrailerLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var res = await service.UpdateDrayageTransferTrailerLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BorderCrossing_UpdateTransferSegmentTrailerLegacy");
    }

    private static int ResolveStrictCompanyId(int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext ctx) =>
        bodyCompanyId > 0 ? bodyCompanyId : (queryCompanyId ?? headerCompanyId ?? ctx.CurrentCompanyId);
}
