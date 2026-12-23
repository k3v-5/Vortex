// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetUnitsEndpoints.D01134TripMasterLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet
{
    public static partial class FleetUnitsEndpoints
    {
        private static void MapSubLotD01134TripMasterLegacyParity(RouteGroupBuilder group)
        {
            // L686: brwBitacoraInfo.aspx
            group.MapPost("/trips/operational-summaries/search", async (
                TripMasterLogFilterRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.GetTripMasterLogOperationalSummariesAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_GetTripMasterLogOperationalSummaries").RequireAuthorization();

            group.MapPost("/trips/operational-summaries/save", async (
                SaveTripMasterLogOperationalSummaryRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.SaveTripMasterLogOperationalSummaryAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_SaveTripMasterLogOperationalSummary").RequireAuthorization();

            // L687: brwBitacoraMaster.aspx
            group.MapPost("/trips/pre-logs/conversions/search", async (
                TripMasterPreLogFilterRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.GetTripMasterPreLogConversionsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_GetTripMasterPreLogConversions").RequireAuthorization();

            group.MapPost("/trips/pre-logs/convert", async (
                ConvertPreLogToBitacoraRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.ConvertPreLogToBitacoraAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_ConvertPreLogToBitacora").RequireAuthorization();

            group.MapPost("/trips/pre-logs/cancel", async (
                CancelPreLogRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.CancelPreLogAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_CancelPreLog").RequireAuthorization();
        }
    }
}
