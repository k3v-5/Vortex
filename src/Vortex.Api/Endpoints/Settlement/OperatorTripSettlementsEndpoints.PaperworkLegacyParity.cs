using System;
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
    private static void MapPaperworkLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/pending-paperwork", async (
            [FromQuery] int? companyId,
            [FromQuery] string? operador,
            [FromQuery] string? unidad,
            [FromQuery] bool? soloPendientes,
            [FromQuery] DateTime? referenceDate,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPendingPaperworkLegacyAsync(
                cid,
                operador,
                unidad,
                soloPendientes ?? false,
                referenceDate,
                ct);

            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_ListPendingPaperworkLegacy");

        group.MapPost("/legacy/pending-paperwork", async (
            [FromBody] SavePendingPaperworkHoldLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid };
            var result = await service.SavePendingPaperworkHoldLegacyAsync(normalized, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_SavePendingPaperworkLegacy");

        group.MapPut("/legacy/pending-paperwork/{id:int}", async (
            int id,
            [FromBody] SavePendingPaperworkHoldLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var normalized = request with { CompanyId = cid, Id = id };
            var result = await service.SavePendingPaperworkHoldLegacyAsync(normalized, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_UpdatePendingPaperworkLegacy");

        group.MapDelete("/legacy/pending-paperwork/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeletePendingPaperworkHoldLegacyAsync(
                cid,
                id,
                user ?? tenantContext.CurrentUser ?? "SYSTEM",
                ct);

            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_DeletePendingPaperworkLegacy");
    }
}
