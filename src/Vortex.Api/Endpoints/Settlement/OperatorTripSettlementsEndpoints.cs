using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;
using Vortex.Application.Features.OperatorTripSettlements.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class OperatorTripSettlementsEndpoints
{
    public static IEndpointRouteBuilder MapOperatorTripSettlementsEndpoints(this IEndpointRouteBuilder app)
    {
        var operatorSettlementGroup = app.MapGroup("/api/v1/operator-trip-settlements").WithTags("OperatorTripSettlements");

        operatorSettlementGroup.MapGet("/dashboard-kpis", async (
            int? companyId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var kpis = await service.GetDashboardKpisAsync(resolvedCompanyId, ct);
            return Results.Ok(kpis);
        }).WithName("OperatorSettlements_GetDashboardKpis");

        operatorSettlementGroup.MapGet("/settlements", async (
            int? companyId,
            int? periodId,
            string? status,
            string? search,
            int page = 1,
            int pageSize = 20,
            ITenantContext tenantContext = null!,
            IOperatorTripSettlementService service = null!,
            CancellationToken ct = default) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var paged = await service.GetSettlementsAsync(resolvedCompanyId, periodId, status, search, page, pageSize, ct);
            return Results.Ok(paged);
        }).WithName("OperatorSettlements_GetSettlements");

        operatorSettlementGroup.MapGet("/settlements/{id:int}", async (
            int id,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var settlement = await service.GetSettlementByIdAsync(id, ct);
            return settlement != null ? Results.Ok(settlement) : Results.NotFound(new { error = "Liquidación no encontrada." });
        }).WithName("OperatorSettlements_GetSettlementById");

        operatorSettlementGroup.MapPost("/settlements/preview", async (
            CalculateSettlementPreviewRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            var preview = await service.CalculateSettlementPreviewAsync(request, ct);
            return Results.Ok(preview);
        }).WithName("OperatorSettlements_CalculatePreview");

        operatorSettlementGroup.MapPost("/settlements", async (
            CreateOperatorTripSettlementRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            var result = await service.CreateSettlementAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/settlements/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_CreateSettlement");

        operatorSettlementGroup.MapPost("/settlements/{id:int}/authorize", async (
            int id,
            AuthorizeOperatorTripSettlementRequest request,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            request.SettlementId = id;
            var result = await service.AuthorizeSettlementAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_AuthorizeSettlement");

        operatorSettlementGroup.MapPost("/settlements/mass-process", async (
            MassSettlementProcessRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            var result = await service.ProcessMassSettlementAsync(request, ct);
            return Results.Ok(result);
        }).WithName("OperatorSettlements_ProcessMassSettlement");

        operatorSettlementGroup.MapGet("/periods", async (
            int? companyId,
            int? fiscalYear,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var periods = await service.GetSettlementPeriodsAsync(resolvedCompanyId, fiscalYear, ct);
            return Results.Ok(periods);
        }).WithName("OperatorSettlements_GetPeriods");

        operatorSettlementGroup.MapPost("/periods", async (
            CreateSettlementPeriodRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            var result = await service.CreateSettlementPeriodAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/periods/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_CreatePeriod");

        operatorSettlementGroup.MapPost("/periods/{id:int}/close", async (
            int id,
            string closedBy,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CloseSettlementPeriodAsync(id, closedBy ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = "Periodo cerrado exitosamente." })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_ClosePeriod");

        operatorSettlementGroup.MapGet("/unsettled-trips", async (
            int? companyId,
            int? operatorId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var trips = await service.GetUnsettledTripsAsync(resolvedCompanyId, operatorId, ct);
            return Results.Ok(trips);
        }).WithName("OperatorSettlements_GetUnsettledTrips");

        operatorSettlementGroup.MapGet("/document-holds", async (
            int? companyId,
            int? settlementId,
            bool? onlyPending,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var holds = await service.GetDocumentHoldsAsync(resolvedCompanyId, settlementId, onlyPending, ct);
            return Results.Ok(holds);
        }).WithName("OperatorSettlements_GetDocumentHolds");

        operatorSettlementGroup.MapPost("/document-holds/{id:int}/release", async (
            int id,
            ReleaseDocumentHoldRequest request,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            request.DocumentHoldId = id;
            var result = await service.ReleaseDocumentHoldAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = "Retención liberada satisfactoriamente." })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_ReleaseDocumentHold");

        operatorSettlementGroup.MapGet("/settlements/{id:int}/comments", async (
            int id,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var comments = await service.GetSettlementCommentsAsync(id, ct);
            return Results.Ok(comments);
        }).WithName("OperatorSettlements_GetComments");

        operatorSettlementGroup.MapPost("/settlements/{id:int}/comments", async (
            int id,
            AddSettlementCommentRequest request,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            request.SettlementId = id;
            var result = await service.CreateSettlementCommentAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/settlements/{id}/comments", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_AddComment");

        operatorSettlementGroup.MapGet("/layouts-nf", async (
            int? companyId,
            int? periodId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var layouts = await service.GetNonFiscalLayoutsAsync(resolvedCompanyId, periodId, ct);
            return Results.Ok(layouts);
        }).WithName("OperatorSettlements_GetLayoutsNf");

        operatorSettlementGroup.MapPost("/layouts-nf/generate", async (
            GenerateNonFiscalLayoutRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            if (request.CompanyId <= 0) request.CompanyId = resolvedCompanyId;
            var result = await service.GenerateNonFiscalLayoutAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/layouts-nf/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperatorSettlements_GenerateLayoutNf");

        MapLegacyParityEndpoints(operatorSettlementGroup);
        MapMasterV2AndMassLegacyParityEndpoints(operatorSettlementGroup);
        MapMatrizReglasSueldoLegacyParity(operatorSettlementGroup);
        MapPaperworkLegacyParityEndpoints(operatorSettlementGroup);
        MapAutorizaCambiosLiquidacionesLegacyParityEndpoints(operatorSettlementGroup);

        return app;
    }
}
