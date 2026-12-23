using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class PartnerSettlementEndpoints
{
    public static IEndpointRouteBuilder MapPartnerSettlementEndpoints(this IEndpointRouteBuilder app)
    {
        var partnerSettlementGroup = app.MapGroup("/api/v1/partner-settlement").WithTags("Partner Settlement");

        partnerSettlementGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetSummaryKpisAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GetSummaryKpis");

        partnerSettlementGroup.MapGet("/settlements", async (int? companyId, ITenantContext tenantContext, string? status, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetPartnerSettlementsAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GetPartnerSettlements");

        partnerSettlementGroup.MapGet("/settlements/{id:int}", async (int id, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetPartnerSettlementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("PartnerSettlement_GetPartnerSettlementById");

        partnerSettlementGroup.MapPost("/settlements", async (CreateSpecializedPartnerSettlementRequest request, string? user, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "SettlementAdmin";
            var result = await service.CreatePartnerSettlementAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/partner-settlement/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_CreateSettlement");

        partnerSettlementGroup.MapPost("/settlements/authorize", async (AuthorizeSpecializedPartnerSettlementRequest request, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizePartnerSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_AuthorizeSettlement");

        partnerSettlementGroup.MapPost("/settlements/deauthorize", async (DeauthorizePartnerSettlementRequest request, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.DeauthorizePartnerSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_DeauthorizeSettlement");

        partnerSettlementGroup.MapPost("/settlements/exclude-trip", async (ExcludeTripFromSettlementRequest request, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.ExcludeTripFromSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_ExcludeTrip");

        partnerSettlementGroup.MapPost("/settlements/expenses", async (AddPartnerExpenseItemRequest request, string? user, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "SettlementAdmin";
            var result = await service.CreateDeductibleExpenseAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_AddExpense");

        partnerSettlementGroup.MapGet("/allies", async (int? companyId, ITenantContext tenantContext, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetAllyCarrierSettlementsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GetAllySettlements");

        partnerSettlementGroup.MapPost("/allies", async (CreateAllyCarrierSettlementRequest request, string? user, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "SettlementAdmin";
            var result = await service.CreateAllyCarrierSettlementAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/partner-settlement/allies/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_CreateAllySettlement");

        partnerSettlementGroup.MapGet("/yard-movements", async (int? companyId, ITenantContext tenantContext, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetYardMovementSettlementsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GetYardMovementSettlements");

        partnerSettlementGroup.MapPost("/yard-movements", async (CreateYardMovementSettlementRequest request, string? user, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "YardAdmin";
            var result = await service.CreateYardMovementSettlementAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/partner-settlement/yard-movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_CreateYardMovementSettlement");

        partnerSettlementGroup.MapGet("/tie-down-crew", async (int? companyId, ITenantContext tenantContext, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetTieDownCrewSettlementsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GetTieDownCrewSettlements");

        partnerSettlementGroup.MapPost("/tie-down-crew", async (CreateTieDownCrewSettlementRequest request, string? user, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TieDownAdmin";
            var result = await service.CreateTieDownCrewSettlementAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/partner-settlement/tie-down-crew/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_CreateTieDownCrewSettlement");

        partnerSettlementGroup.MapGet("/audit-logs", async (int? companyId, ITenantContext tenantContext, int? settlementId, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(ResolveCompanyId(companyId, tenantContext), settlementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GetAuditLogs");

        partnerSettlementGroup.MapPost("/treasury-layout", async (GeneratePartnerTreasuryLayoutRequest request, IPartnerSettlementService service, CancellationToken ct) =>
        {
            var result = await service.GenerateTreasuryLayoutAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PartnerSettlement_GenerateTreasuryLayout");

        MapSocioGastosLegacyParityEndpoints(partnerSettlementGroup);
        MapAutorizacionLiquidacionesSociosLegacyParityEndpoints(partnerSettlementGroup);
        MapWave17PartnerSettlementOtherEndpoints(partnerSettlementGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
