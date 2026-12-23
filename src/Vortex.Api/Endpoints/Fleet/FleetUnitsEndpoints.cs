using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    public static IEndpointRouteBuilder MapFleetUnitsEndpoints(this IEndpointRouteBuilder app)
    {
        var fleetUnitsGroup = app.MapGroup("/api/v1/fleet/units").WithTags("Fleet Units");

        fleetUnitsGroup.MapGet("/", async (
            int? companyId,
            string? status,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUnitsAsync(companyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFleetUnits");

        fleetUnitsGroup.MapGet("/{id:int}", async (
            int id,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUnitByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetFleetUnitById");

        fleetUnitsGroup.MapPost("/", async (
            CreateUnitRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateUnitAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet/units/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateFleetUnit");

        fleetUnitsGroup.MapPut("/{id:int}", async (
            int id,
            UpdateUnitRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateUnitAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateFleetUnit");

        fleetUnitsGroup.MapGet("/{id:int}/readiness", async (
            int id,
            DateTime? departureDate,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateUnitTripReadinessAsync(id, departureDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateUnitTripReadiness");

        fleetUnitsGroup.MapGet("/insurance-alerts", async (
            int? companyId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInsuranceAlertsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetInsuranceAlerts");

        fleetUnitsGroup.MapDelete("/{id:int}", async (
            int id,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteUnitAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DeleteFleetUnit");

        fleetUnitsGroup.MapPost("/{id:int}/reactivate", async (
            int id,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ReactivateUnitAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReactivateFleetUnit");

        fleetUnitsGroup.MapGet("/{id:int}/odometer", async (
            int id,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUnitOdometerInfoAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("GetFleetUnitOdometer");

        fleetUnitsGroup.MapPost("/{id:int}/odometer", async (
            int id,
            UpdateVehicleOdometerRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var command = request with { UnitId = id };
            var result = await service.UpdateUnitOdometerAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("UpdateFleetUnitOdometer");

        MapD01111UnitLegacyParity(fleetUnitsGroup);
        MapD01111UnitSubTabsParity(fleetUnitsGroup);
        MapD01112SpecialUnitsParity(fleetUnitsGroup);
        MapD01120ExternalImportConceptDetailLegacyParity(fleetUnitsGroup);
        MapD01123GeofenceAlertsLegacyParity(fleetUnitsGroup);
        MapD01125CargoLashingLegacyParity(fleetUnitsGroup);
        MapD01127TollBoothAndDispatchAuthorizationsLegacyParity(fleetUnitsGroup);
        MapD01128EcmExpensesLegacyParity(fleetUnitsGroup);
        MapSubLotD01133CancellationAndEcmLegacyParity(fleetUnitsGroup);
        MapSubLotD01134TripMasterLegacyParity(fleetUnitsGroup);
        MapSubLotD01134TripDispatchLegacyParity(fleetUnitsGroup);
        MapSubLotD01134TripOdometerAuditLegacyParity(fleetUnitsGroup);
        MapD01137TollBoothExpenseAuthLegacyParity(fleetUnitsGroup);
        MapD01140OrderCloningLegacyParity(fleetUnitsGroup);
        MapD01143LeaseAndFuelBitacoraLegacyParity(fleetUnitsGroup);
        MapD01144ManeuverAndConsignmentLegacyParity(fleetUnitsGroup);
        MapD01144YardVoucherAndCarrierTripLegacyParity(fleetUnitsGroup);
        MapD01145DispatchDocumentsLegacyParity(fleetUnitsGroup);
        MapD01146ReshipmentRulesLegacyParity(fleetUnitsGroup);
        MapD01148CafeteriaTicketConfirmationLegacyParity(fleetUnitsGroup);
        MapD01150YardGateControlLegacyParity(fleetUnitsGroup);
        MapD01153SavingsFundAndReplenishmentLegacyParity(fleetUnitsGroup);
        MapD01154TripRouteDetailLegacyParity(fleetUnitsGroup);
        MapD01155UnitAvailabilityLegacyParity(fleetUnitsGroup);
        MapD01156OwnerDispatchAndDocsLegacyParity(fleetUnitsGroup);
        MapD01157PettyCashAndExpensesLegacyParity(fleetUnitsGroup);
        MapD01158PermitCarrierEquipmentLegacyParity(fleetUnitsGroup);
        MapD01160ExtraordinaryExpensesAuthLegacyParity(fleetUnitsGroup);
        MapD01161TripLogsAndYardMovementsLegacyParity(fleetUnitsGroup);
        MapD01162AccessoryHistoryLegacyParity(fleetUnitsGroup);
        MapD01163CtpatSecurityInspectionsLegacyParity(fleetUnitsGroup);
        MapD01164ChecklistAndPreTripOrdersLegacyParity(fleetUnitsGroup);
        MapD01166TripMarginBiLegacyParity(fleetUnitsGroup);
        MapD01168LocalityMapAndRouteLegsLegacyParity(fleetUnitsGroup);
        MapD01169AssignmentRouteDeviationsLegacyParity(fleetUnitsGroup);
        MapD01170YardServiceMonitorLegacyParity(fleetUnitsGroup);
        MapD01171PettyCashConfirmLegacyParity(fleetUnitsGroup);
        MapD01172PettyCashRequestsLegacyParity(fleetUnitsGroup);
        MapD01172HostlerAndTransferLegacyParity(fleetUnitsGroup);
        MapD01176MyScaniaFetchQueueLegacyParity(fleetUnitsGroup);
        MapD01177MonitoringPanelLegacyParity(fleetUnitsGroup);
        MapD01178MonitoringPanelV3LegacyParity(fleetUnitsGroup);
        MapD01180DispatchComplianceAndPermitsLegacyParity(fleetUnitsGroup);
        MapD01181DeletedVinSearchLegacyParity(fleetUnitsGroup);
        MapD01182AvlPositionsLegacyParity(fleetUnitsGroup);
        MapD01183AvlExtendedAndTelemetryLegacyParity(fleetUnitsGroup);
        MapD01188AssetTrackingLegacyParity(fleetUnitsGroup);
        MapD01193PendingTripEventsLegacyParity(fleetUnitsGroup);
        MapD01195CedulaAndPlacementReportsLegacyParity(fleetUnitsGroup);
        MapD01200CustomerEvidencesReportLegacyParity(fleetUnitsGroup);
        MapWave02YieldReportLegacyParity(fleetUnitsGroup);
        MapWave03TrafficUnitsReportsLegacyParity(fleetUnitsGroup);
        MapWave04FleetUnitsAndVinsEndpoints(fleetUnitsGroup);
        MapWave07FleetPickEndpoints(fleetUnitsGroup);
        MapWave08FleetUnitsPickEndpoints(fleetUnitsGroup);
        MapWave09FleetUnitsPickEndpoints(fleetUnitsGroup);
        MapWave10FleetUnitsPickEndpoints(fleetUnitsGroup);
        MapWave11FleetUnitsPickEndpoints(fleetUnitsGroup);
        MapWave12FleetUnitsPickEndpoints(fleetUnitsGroup);
        MapWave14FleetUnitsPickEndpoints(fleetUnitsGroup);
        MapWave15FleetUnitsOtherEndpoints(fleetUnitsGroup);
        MapWave16FleetUnitsOtherEndpoints(fleetUnitsGroup);
        MapWave17FleetUnitsOtherEndpoints(fleetUnitsGroup);

        return app;
    }
}
