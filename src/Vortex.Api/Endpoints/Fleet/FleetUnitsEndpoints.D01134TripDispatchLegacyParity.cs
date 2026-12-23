// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetUnitsEndpoints.D01134TripDispatchLegacyParity.cs" company="Vortex">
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
        private static void MapSubLotD01134TripDispatchLegacyParity(RouteGroupBuilder group)
        {
            // L688: brwBitacorasDespacho.aspx
            group.MapPost("/trips/dispatch/assignments/search", async (
                TripDispatchEquipmentFilterRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.GetTripDispatchEquipmentAssignmentsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_GetTripDispatchEquipmentAssignments").RequireAuthorization();

            group.MapPost("/trips/dispatch/assign", async (
                AssignDispatchEquipmentRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.AssignDispatchEquipmentAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_AssignDispatchEquipment").RequireAuthorization();

            group.MapPost("/trips/dispatch/confirm-departure", async (
                ConfirmDispatchDepartureRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.ConfirmDispatchDepartureAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_ConfirmDispatchDeparture").RequireAuthorization();

            group.MapPost("/trips/dispatch/cancel", async (
                CancelDispatchDepartureRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.CancelDispatchDepartureAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_CancelDispatchDeparture").RequireAuthorization();

            // L689: brwBitacorasDespacho_v2.aspx
            group.MapPost("/trips/dispatch/stamping-notifications/search", async (
                TripDispatchStampingFilterRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.GetTripDispatchStampingNotificationsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_GetTripDispatchStampingNotifications").RequireAuthorization();

            group.MapPost("/trips/dispatch/stamping-notifications/update", async (
                UpdateStampingNotificationStatusRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.UpdateStampingNotificationStatusAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_UpdateStampingNotificationStatus").RequireAuthorization();

            group.MapPost("/trips/dispatch/distribution-email", async (
                SendDistributionEmailNotificationRequest request,
                IFleetMasterService service,
                CancellationToken ct) =>
            {
                var result = await service.SendDistributionEmailNotificationAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Fleet_SendDistributionEmailNotification").RequireAuthorization();
        }
    }
}
