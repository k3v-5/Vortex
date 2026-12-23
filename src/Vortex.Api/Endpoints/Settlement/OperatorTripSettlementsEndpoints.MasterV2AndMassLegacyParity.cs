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
    private static void MapMasterV2AndMassLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/settlements/master-v2/calculate", async (
            [FromBody] CalculateMasterSettlementV2LegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid };
            var res = await service.CalculateMasterSettlementV2LegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_CalculateMasterV2Legacy");

        group.MapPost("/settlements/master-v2", async (
            [FromBody] SaveMasterSettlementV2LegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid };
            var res = await service.SaveMasterSettlementV2LegacyAsync(req, ct);
            return res.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/settlements/master-v2/{res.Value!.Id}", res.Value)
                : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_SaveMasterV2Legacy");

        group.MapGet("/settlements/mass/pending-trips", async (
            [FromQuery] int? companyId,
            [FromQuery] int? operatorId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int? businessUnitId,
            [FromQuery] string? orderBy,
            [FromQuery] bool? liquidacionNegativa,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var filter = new MassSettlementPendingTripsFilter(operatorId, startDate, endDate, businessUnitId, orderBy, liquidacionNegativa ?? false);
            var res = await service.GetPendingTripsMassSettlementLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_GetPendingTripsMassLegacy");

        group.MapPost("/settlements/mass/settle", async (
            [FromQuery] int? companyId,
            [FromBody] ProcessMassSettlementTripRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SettleTripMassLegacyAsync(cid, request, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_SettleTripMassLegacy");

        group.MapPost("/settlements/mass/unsettle", async (
            [FromQuery] int? companyId,
            [FromBody] ProcessMassSettlementTripRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.UnsettleTripMassLegacyAsync(cid, request, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_UnsettleTripMassLegacy");

        group.MapPost("/settlements/piecework/calculate", async (
            [FromBody] PieceworkSettlementCalculationRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(null, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid };
            var res = await service.CalculatePieceworkSettlementLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_CalculatePieceworkLegacy");

        group.MapGet("/company-periods/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? fiscalYear,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListCompanyPeriodsLegacyAsync(cid, fiscalYear, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_ListCompanyPeriodsLegacy");

        group.MapGet("/company-periods/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetCompanyPeriodByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("OperatorSettlements_GetCompanyPeriodByIdLegacy");

        group.MapPost("/company-periods/legacy", async (
            [FromQuery] int? companyId,
            [FromBody] SaveSettlementCompanyPeriodRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveCompanyPeriodLegacyAsync(cid, request, user, ct);
            return res.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/company-periods/legacy/{res.Value!.Id}", res.Value)
                : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_SaveCompanyPeriodLegacy");

        group.MapDelete("/company-periods/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteCompanyPeriodLegacyAsync(cid, id, user, ct);
            return res.IsSuccess ? Results.Ok(new { message = "Se ha eliminado el registro." }) : Results.BadRequest(new { error = res.Error });
        }).WithName("OperatorSettlements_DeleteCompanyPeriodLegacy");
    }
}
