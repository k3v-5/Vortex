using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01161TripLogsAndYardMovementsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/trip-log-history", async (
            string? channelMode,
            string? bitacoraFolio,
            string? unitNumber,
            string? operatorName,
            string? corridorName,
            bool? emptyMovesOnly,
            bool? carrierOwnedOnly,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryTripLogTrackingHistoryLegacyAsync(
                resolvedCompanyId, channelMode, bitacoraFolio, unitNumber, operatorName, corridorName, emptyMovesOnly, carrierOwnedOnly, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryTripLogTrackingHistoryD01161");

        group.MapPost("/trip-log-history", async (
            UpsertTripLogTrackingHistoryLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.UpsertTripLogTrackingHistoryLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertTripLogTrackingHistoryD01161");

        group.MapPost("/trip-log-history/stage/{stageType}", async (
            string stageType,
            UpdateTripLogStageFlagLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.UpdateTripLogStageFlagLegacyAsync(request with { CompanyId = resolvedCompanyId }, stageType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpdateTripLogStageFlagD01161");

        group.MapPost("/trip-log-history/{trackingId:int}/remove-arrival", async (
            int trackingId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.RemoveTripLogRealArrivalLegacyAsync(resolvedCompanyId, trackingId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("RemoveTripLogRealArrivalD01161");

        group.MapGet("/yard-movements-history", async (
            string? movementFolio,
            string? operatorName,
            string? businessUnit,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryYardMovementHistoryLegacyAsync(
                resolvedCompanyId, movementFolio, operatorName, businessUnit, startDateUtc, endDateUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryYardMovementHistoryD01161");

        group.MapPost("/yard-movements-history", async (
            UpsertYardMovementHistoryLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.UpsertYardMovementHistoryLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertYardMovementHistoryD01161");
    }
}
