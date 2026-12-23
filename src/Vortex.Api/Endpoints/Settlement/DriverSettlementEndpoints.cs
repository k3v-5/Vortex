using Vortex.Application.Tenancy;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Settlement;

public static class DriverSettlementEndpoints
{
    public static IEndpointRouteBuilder MapDriverSettlementEndpoints(this IEndpointRouteBuilder app)
    {
        var settlementGroup = app.MapGroup("/api/v1/driver-settlements").WithTags("DriverSettlements");

        settlementGroup.MapGet("/summary", async (
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetDriverSettlementDashboardSummary");

        settlementGroup.MapGet("/", async (
            int? companyId, ITenantContext tenantContext,
            int? page,
            int? pageSize,
            string? status,
            int? operatorId,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSettlementsAsync(compId, page ?? 1, pageSize ?? 20, status, operatorId, ct);
            return Results.Ok(result);
        }).WithName("GetDriverTripSettlements");

        settlementGroup.MapGet("/{id:int}", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSettlementByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetDriverTripSettlementById");

        settlementGroup.MapPost("/", async (
            CreateDriverTripSettlementDto dto,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateSettlementAsync(dto, compId, "LIQUIDACIONES", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/driver-settlements/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateDriverTripSettlement");

        settlementGroup.MapPost("/{id:int}/route-legs", async (
            int id,
            AddRouteLegPaymentDto dto,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateRouteLegAsync(dto with { DriverTripSettlementId = id }, compId, "LIQUIDACIONES", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddDriverRouteLegPayment");

        settlementGroup.MapPost("/{id:int}/perceptions", async (
            int id,
            AddPerceptionDto dto,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePerceptionAsync(dto with { DriverTripSettlementId = id }, compId, "LIQUIDACIONES", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddDriverSettlementPerception");

        settlementGroup.MapPost("/{id:int}/deductions", async (
            int id,
            AddDeductionDto dto,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateDeductionAsync(dto with { DriverTripSettlementId = id }, compId, "LIQUIDACIONES", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddDriverSettlementDeduction");

        settlementGroup.MapPost("/{id:int}/fuel-economy", async (
            int id,
            CalculateFuelEconomyDto dto,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateFuelEconomyAsync(dto with { DriverTripSettlementId = id }, compId, "AUDITORIA_COMBUSTIBLE", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CalculateDriverFuelEconomy");

        settlementGroup.MapPost("/{id:int}/authorize", async (
            int id,
            AuthorizeSettlementDto dto,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeSettlementAsync(id, dto, compId, "GERENCIA_TRAFICO", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeDriverTripSettlement");

        settlementGroup.MapPost("/{id:int}/stamp", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.StampSettlementFiscalCfdiAsync(id, compId, "FISCAL_SAT", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("StampDriverSettlementFiscalCfdi");

        settlementGroup.MapPost("/{id:int}/disburse", async (
            int id,
            string bankReference,
            int? companyId, ITenantContext tenantContext,
            IDriverSettlementService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DisburseSettlementAsync(id, bankReference, compId, "TESORERIA", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DisburseDriverTripSettlement");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
