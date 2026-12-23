using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Operations;

public static partial class CarHaulerEndpoints
{
    public static IEndpointRouteBuilder MapCarHaulerEndpoints(this IEndpointRouteBuilder app)
    {
        var carHaulerGroup = app.MapGroup("/api/v1/car-hauler").WithTags("CarHauler");

        carHaulerGroup.MapGet("/carriers", async (int? page, int? pageSize, string? search, string? status, ICarHaulerService service, CancellationToken ct) =>
        {
            var paged = await service.GetCarriersPagedAsync(page ?? 1, pageSize ?? 20, search, status, ct);
            return Results.Ok(paged);
        }).WithName("CarHauler_GetCarriersPaged");

        carHaulerGroup.MapGet("/carriers/{id:int}", async (int id, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.GetCarrierByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CarHauler_GetCarrierById");

        carHaulerGroup.MapPost("/carriers", async (CreateCarHaulerCarrierRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CreateCarrierAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/car-hauler/carriers/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_CreateCarrier");

        carHaulerGroup.MapGet("/vins", async (int? page, int? pageSize, string? search, string? status, int? dealershipId, bool? pendingInvoice, ICarHaulerService service, CancellationToken ct) =>
        {
            var paged = await service.GetVinsPagedAsync(page ?? 1, pageSize ?? 20, search, status, dealershipId, pendingInvoice, ct);
            return Results.Ok(paged);
        }).WithName("CarHauler_GetVinsPaged");

        carHaulerGroup.MapGet("/vins/{id:int}", async (int id, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.GetVinMasterByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CarHauler_GetVinById");

        carHaulerGroup.MapGet("/vins/by-vin/{vin}", async (string vin, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.GetVinMasterByVinAsync(vin, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CarHauler_GetVinByVinString");

        carHaulerGroup.MapPost("/vins", async (CreateVehicleVinMasterRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CreateVinMasterAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/car-hauler/vins/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_CreateVin");

        carHaulerGroup.MapPut("/vins/update-dealership", async (UpdateVinDealershipDestinationRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.UpdateVinDealershipDestinationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_UpdateVinDealership");

        carHaulerGroup.MapPost("/vins/batch-update-dealership", async (BatchUpdateVinDealershipRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.ProcessUpdateVinDealershipAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { updatedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_BatchUpdateVinDealership");

        carHaulerGroup.MapGet("/loading-assignments", async (int? page, int? pageSize, string? status, ICarHaulerService service, CancellationToken ct) =>
        {
            var paged = await service.GetLoadingAssignmentsPagedAsync(page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(paged);
        }).WithName("CarHauler_GetLoadingAssignmentsPaged");

        carHaulerGroup.MapGet("/loading-assignments/{id:int}", async (int id, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.GetLoadingAssignmentByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CarHauler_GetLoadingAssignmentById");

        carHaulerGroup.MapPost("/loading-assignments", async (CreateCarHaulerLoadingAssignmentRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CreateLoadingAssignmentAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/car-hauler/loading-assignments/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_CreateLoadingAssignment");

        carHaulerGroup.MapPost("/loading-assignments/stow-vin", async (StowVinInCarrierRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.StowVinInCarrierAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_StowVin");

        carHaulerGroup.MapPost("/loading-assignments/unstow-vin", async (UnstowVinFromCarrierRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.UnstowVinFromCarrierAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_UnstowVin");

        carHaulerGroup.MapGet("/damage-claims", async (int? page, int? pageSize, string? vin, string? status, ICarHaulerService service, CancellationToken ct) =>
        {
            var paged = await service.GetAiagDamageClaimsPagedAsync(page ?? 1, pageSize ?? 20, vin, status, ct);
            return Results.Ok(paged);
        }).WithName("CarHauler_GetDamageClaimsPaged");

        carHaulerGroup.MapGet("/damage-claims/{id:int}", async (int id, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.GetAiagDamageClaimByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CarHauler_GetDamageClaimById");

        carHaulerGroup.MapPost("/damage-claims", async (CreateAiagDamageClaimRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CreateAiagDamageClaimAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/car-hauler/damage-claims/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_CreateDamageClaim");

        carHaulerGroup.MapPost("/damage-claims/approve-quality", async (ApproveDamageClaimQualityRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.ApproveDamageClaimQualityAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_ApproveQuality");

        carHaulerGroup.MapPost("/damage-claims/assess-liability", async (AssessDriverDamageLiabilityRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.AssessDriverDamageLiabilityAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_AssessLiability");

        carHaulerGroup.MapPost("/damage-claims/add-photo", async (AddDamageEvidencePhotoRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CreateDamageEvidencePhotoAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_AddDamagePhoto");

        carHaulerGroup.MapGet("/delivery-pre-manifests", async (int? page, int? pageSize, ICarHaulerService service, CancellationToken ct) =>
        {
            var paged = await service.GetDeliveryPreManifestsPagedAsync(page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("CarHauler_GetDeliveryPreManifestsPaged");

        carHaulerGroup.MapPost("/delivery-pre-manifests", async (CreateVinDeliveryPreManifestRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CreateVinDeliveryPreManifestAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/car-hauler/delivery-pre-manifests/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_CreateDeliveryPreManifest");

        carHaulerGroup.MapPost("/delivery-pre-manifests/complete-delivery", async (CompleteVinDeliveryRequest request, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.CompleteVinDeliveryAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_CompleteDelivery");

        carHaulerGroup.MapGet("/kpis-summary", async (int? companyId, ICarHaulerService service, CancellationToken ct) =>
        {
            var result = await service.GetFinishedVehicleKpisAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_GetKpisSummary");

        carHaulerGroup.MapCarHaulerBitacoraDamageParity();
        MapD01189VinDamageConfirmationsLegacyParity(carHaulerGroup);
        MapD01191HyundaiEdiControlLegacyParity(carHaulerGroup);
        MapWave08CarHaulerPickEndpoints(carHaulerGroup);

        return app;
    }
}
