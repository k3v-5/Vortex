using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01155UnitAvailabilityLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/trailer-availability-monitoring", async (
            [FromQuery] int companyId,
            [FromQuery] string? trailerType,
            [FromQuery] string? unitNumber,
            [FromQuery] string? clientName,
            [FromQuery] string? originLocation,
            [FromQuery] string? destinationLocation,
            [FromQuery] DateTime? movementDateUtc,
            [FromQuery] int? unitGroupId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryTrailerAvailabilityMonitoringLegacyAsync(
                companyId, trailerType, unitNumber, clientName, originLocation, destinationLocation, movementDateUtc, unitGroupId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_QueryTrailerAvailabilityMonitoringLegacy");

        group.MapGet("/tractor-availability-monitoring", async (
            [FromQuery] int companyId,
            [FromQuery] string? classification,
            [FromQuery] string? economicNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? routeName,
            [FromQuery] DateTime? dispatchDateFromUtc,
            [FromQuery] DateTime? dispatchDateToUtc,
            [FromQuery] DateTime? routeEndDateFromUtc,
            [FromQuery] DateTime? routeEndDateToUtc,
            [FromQuery] string? clientName,
            [FromQuery] int? unitGroupId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryTractorAvailabilityMonitoringLegacyAsync(
                companyId, classification, economicNumber, operatorName, routeName,
                dispatchDateFromUtc, dispatchDateToUtc, routeEndDateFromUtc, routeEndDateToUtc, clientName, unitGroupId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_QueryTractorAvailabilityMonitoringLegacy");

        group.MapPost("/availability-monitoring", async (
            [FromBody] UpsertFleetUnitMonitoringLegacyRequest request,
            IValidator<UpsertFleetUnitMonitoringLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertUnitMonitoringSnapshotLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertUnitMonitoringSnapshotLegacy");

        group.MapGet("/yard-availability", async (
            [FromQuery] int companyId,
            [FromQuery] string? unitNumber,
            [FromQuery] string? coordinatorName,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? simulatedTimeOfDayHm,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryUnitAvailabilityGridLegacyAsync(
                companyId, unitNumber, coordinatorName, startDateUtc, endDateUtc, simulatedTimeOfDayHm, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_QueryUnitAvailabilityGridLegacy");

        group.MapPost("/yard-availability/zones-batch", async (
            [FromBody] UpdateUnitAvailabilityZonesBatchLegacyRequest request,
            IValidator<UpdateUnitAvailabilityZonesBatchLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateUnitAvailabilityZonesBatchLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpdateUnitAvailabilityZonesBatchLegacy");

        group.MapPost("/yard-availability/comments-batch", async (
            [FromBody] UpdateUnitAvailabilityCommentsBatchLegacyRequest request,
            IValidator<UpdateUnitAvailabilityCommentsBatchLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpdateUnitAvailabilityCommentsBatchLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpdateUnitAvailabilityCommentsBatchLegacy");

        group.MapPost("/yard-availability/follow-up", async (
            [FromBody] RegisterUnitAvailabilityFollowUpLegacyRequest request,
            IValidator<RegisterUnitAvailabilityFollowUpLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RegisterUnitAvailabilityFollowUpLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_RegisterUnitAvailabilityFollowUpLegacy");

        group.MapPost("/yard-availability/follow-up-windows", async (
            [FromBody] SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest request,
            IValidator<SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveUnitAvailabilityFollowUpWindowConfigLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_SaveUnitAvailabilityFollowUpWindowConfigLegacy");
    }
}
