using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BorderCrossing.DTOs;
using Vortex.Application.Features.BorderCrossing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.BorderCrossing;

public static partial class BorderCrossingEndpoints
{
    public static IEndpointRouteBuilder MapBorderCrossingEndpoints(this IEndpointRouteBuilder app)
    {
        var borderCrossingGroup = app.MapGroup("/api/v1/border-crossing").WithTags("BorderCrossing");

        borderCrossingGroup.MapGet("/transfers", async (
            int? companyId,
            string? status,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTransfersAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetBorderCrossingTransfers");

        borderCrossingGroup.MapGet("/transfers/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTransferByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetBorderCrossingTransferById");

        borderCrossingGroup.MapPost("/transfers", async (
            CreateBorderCrossingRequest request,
            int? companyId,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateTransferAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/border-crossing/transfers/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateBorderCrossingTransfer");

        borderCrossingGroup.MapPost("/transfers/{id:int}/status", async (
            int id,
            UpdateTransferStatusRequest request,
            int? companyId,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateTransferStatusAsync(cid, id, request.Status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateBorderCrossingTransferStatus");

        borderCrossingGroup.MapPost("/transfers/dry-run", async (
            MarkDryRunRequest request,
            int? companyId,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.MarkDryRunAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("MarkBorderCrossingDryRun");

        var profitabilityGroup = app.MapGroup("/api/v1/analytics/profitability").WithTags("ProfitabilityBI");

        profitabilityGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetProfitabilitySummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetProfitabilityExecutiveSummary");

        profitabilityGroup.MapPost("/records", async (
            CalculateTripProfitabilityRequest request,
            int? companyId,
            ITenantContext tenantContext, IBorderCrossingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateTripProfitabilityAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/analytics/profitability/records/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RecordTripProfitability");

        MapDeadheadMovementLegacyParityEndpoints(borderCrossingGroup);
        MapTransferMovementsLegacyParityEndpoints(borderCrossingGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
