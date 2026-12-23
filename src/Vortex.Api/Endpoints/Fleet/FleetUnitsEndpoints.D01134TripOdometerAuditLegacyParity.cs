// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetUnitsEndpoints.D01134TripOdometerAuditLegacyParity.cs" company="Vortex">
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
        private static void MapSubLotD01134TripOdometerAuditLegacyParity(RouteGroupBuilder group)
        {
            // L690: brwBitacorasyKilometrosRecorridos.aspx
            group.MapPost("/trips/odometer-audits/search", async (
                TripDistanceOdometerFilterRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.GetTripDistanceOdometerAuditsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_GetTripDistanceOdometerAudits").RequireAuthorization();

            group.MapPost("/trips/odometer-audits/record", async (
                RecordTripOdometerAuditRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.RecordTripOdometerAuditAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_RecordTripOdometerAudit").RequireAuthorization();

            group.MapPost("/trips/odometer-audits/reconcile", async (
                ReconcileTripOdometerAuditRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.ReconcileTripOdometerAuditAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_ReconcileTripOdometerAudit").RequireAuthorization();
        }
    }
}
