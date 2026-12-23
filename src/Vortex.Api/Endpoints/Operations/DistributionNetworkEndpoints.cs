namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.DistributionNetwork.Dtos;
using Vortex.Application.Features.DistributionNetwork.Services;

public static partial class DistributionNetworkEndpoints
{
    public static IEndpointRouteBuilder MapDistributionNetworkEndpoints(this IEndpointRouteBuilder app)
    {
        var distNetworkGroup = app.MapGroup("/api/v1/distribution-network").WithTags("DistributionNetwork - Red de Distribución Logística y Concesionarios");

        distNetworkGroup.MapGet("/centers", async (
            string? zone,
            string? facilityType,
            bool? activeOnly,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCentersAsync(zone, facilityType, activeOnly, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_GetCenters");

        distNetworkGroup.MapGet("/centers/{id:int}", async (
            int id,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFacilityDetailAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Dist_GetFacilityDetail");

        distNetworkGroup.MapPost("/centers", async (
            CreateOrUpdateDistributionCenterPayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateCenterAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/distribution-network/centers/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_CreateCenter");

        distNetworkGroup.MapPut("/centers/{id:int}", async (
            int id,
            CreateOrUpdateDistributionCenterPayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateCenterAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_UpdateCenter");

        distNetworkGroup.MapPost("/centers/{id:int}/address", async (
            int id,
            ConfigureFacilityAddressPayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureAddressAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_ConfigureAddress");

        distNetworkGroup.MapPost("/centers/{id:int}/schedule", async (
            int id,
            ConfigureOperatingSchedulePayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureScheduleAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_ConfigureSchedule");

        distNetworkGroup.MapPost("/centers/{id:int}/clients", async (
            int id,
            AssignClientPayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.AssignClientAsync(id, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/distribution-network/centers/{id}/clients/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_AssignClient");

        distNetworkGroup.MapPost("/centers/{id:int}/sla", async (
            int id,
            ConfigureSlaAgreementPayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureSlaAsync(id, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/distribution-network/centers/{id}/sla/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_ConfigureSla");

        distNetworkGroup.MapPost("/centers/{id:int}/portal-users", async (
            int id,
            RegisterPortalUserPayload payload,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePortalUserAsync(id, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/distribution-network/centers/{id}/portal-users/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_RegisterPortalUser");

        distNetworkGroup.MapPost("/validate-proximity", async (
            ProximityValidationRequest request,
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateDeliveryProximityAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_ValidateProximity");

        distNetworkGroup.MapGet("/summary", async (
            IDistributionNetworkService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Dist_GetSummary");

        MapD01113DistributorUsersParity(distNetworkGroup);
        MapD01118MapaDistribuidoresLegacyParity(distNetworkGroup);

        return app;
    }
}
