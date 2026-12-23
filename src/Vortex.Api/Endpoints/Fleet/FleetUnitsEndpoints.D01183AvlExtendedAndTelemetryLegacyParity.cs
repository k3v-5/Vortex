using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01183AvlExtendedAndTelemetryLegacyParity(RouteGroupBuilder fleetUnitsGroup)
    {
        fleetUnitsGroup.MapGet("/avl-positions-extended", async (
            int? companyId,
            string? assetName,
            int? ignitionState,
            string? locationFilter,
            string? providerName,
            string? showMode,
            string? ecmGpsConnection,
            string? assetType,
            decimal? minSpeedKmH,
            int? baseId,
            bool? isInitialLoad,
            IFleetMasterService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryAvlAssetPositionsExtendedLegacyAsync(
                cid, assetName, ignitionState, locationFilter, providerName, showMode, ecmGpsConnection, assetType, minSpeedKmH, baseId, isInitialLoad ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("FleetUnits_D01183QueryAvlExtended").RequireAuthorization();

        fleetUnitsGroup.MapGet("/avl-positions-extended/export", async (
            int? companyId,
            string? assetName,
            int? ignitionState,
            string? locationFilter,
            string? providerName,
            string? showMode,
            string? ecmGpsConnection,
            string? assetType,
            IFleetMasterService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.ExportAvlAssetPositionsExtendedLegacyAsync(
                cid, assetName, ignitionState, locationFilter, providerName, showMode, ecmGpsConnection, assetType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("FleetUnits_D01183ExportAvlExtended").RequireAuthorization();

        fleetUnitsGroup.MapPost("/avl-positions-extended", async (
            [FromBody] SaveAvlAssetPositionExtendedLegacyRequest request,
            IFleetMasterService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SaveAvlAssetPositionExtendedLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("FleetUnits_D01183SaveAvlExtended").RequireAuthorization();

        fleetUnitsGroup.MapGet("/gps-telemetry/live", async (
            int? companyId,
            string? unitEconomicNumber,
            string? providerName,
            bool? isMoving,
            bool? onlyPanic,
            string? search,
            IFleetMasterService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryFleetGpsLivePositionsLegacyAsync(
                cid, unitEconomicNumber, providerName, isMoving, onlyPanic ?? false, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("FleetUnits_D01183QueryGpsLive").RequireAuthorization();

        fleetUnitsGroup.MapGet("/gps-telemetry/history", async (
            int? companyId,
            string? unitEconomicNumber,
            string? locationFilter,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            IFleetMasterService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryFleetEngineTelemetryHistoryLegacyAsync(
                cid, unitEconomicNumber, locationFilter, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("FleetUnits_D01183QueryGpsHistory").RequireAuthorization();

        fleetUnitsGroup.MapPost("/gps-telemetry", async (
            [FromBody] SaveFleetGpsTelemetryPingLegacyRequest request,
            IFleetMasterService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SaveFleetGpsTelemetryPingLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("FleetUnits_D01183SaveGpsTelemetry").RequireAuthorization();
    }
}
