using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Services;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class TrailerAirBrakesEndpoints
{
    public static IEndpointRouteBuilder MapTrailerAirBrakesEndpoints(this IEndpointRouteBuilder app)
    {
        var trailerMttoGroup = app.MapGroup("/api/v1/trailer-air-brakes-suspension").WithTags("Trailer Maintenance, Air Brakes & Suspension");

        trailerMttoGroup.MapGet("/kpis", async (long companyId, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetKpisAsync(companyId);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetKpis");

        trailerMttoGroup.MapGet("/orders", async (long companyId, string? status, string? trailerNumber, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetOrdersAsync(companyId, status, trailerNumber);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetOrders");

        trailerMttoGroup.MapGet("/orders/{id:long}", async (long id, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetOrderByIdAsync(id);
            return result != null ? Results.Ok(result) : Results.NotFound(new { error = "Orden no encontrada." });
        }).WithName("TrailerMtto_GetOrderById");

        trailerMttoGroup.MapPost("/orders", async (CreateTrailerBrakeOrderRequest request, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.CreateOrderAsync(request);
            return Results.Created($"/api/v1/trailer-air-brakes-suspension/orders/{result.Id}", result);
        }).WithName("TrailerMtto_CreateOrder");

        trailerMttoGroup.MapPost("/orders/{id:long}/complete", async (long id, decimal totalCost, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.CompleteOrderAsync(id, totalCost);
            return result != null ? Results.Ok(result) : Results.NotFound(new { error = "Orden no encontrada." });
        }).WithName("TrailerMtto_CompleteOrder");

        trailerMttoGroup.MapGet("/brakes", async (long companyId, string? trailerNumber, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetBrakeInspectionsAsync(companyId, trailerNumber);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetBrakeInspections");

        trailerMttoGroup.MapGet("/brakes/{id:long}", async (long id, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetBrakeInspectionByIdAsync(id);
            return result != null ? Results.Ok(result) : Results.NotFound(new { error = "Inspección de frenos no encontrada." });
        }).WithName("TrailerMtto_GetBrakeInspectionById");

        trailerMttoGroup.MapPost("/brakes", async (CreateAirBrakeInspectionRequest request, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.CreateBrakeInspectionAsync(request);
            return Results.Created($"/api/v1/trailer-air-brakes-suspension/brakes/{result.Id}", result);
        }).WithName("TrailerMtto_CreateBrakeInspection");

        trailerMttoGroup.MapGet("/suspensions", async (long companyId, string? trailerNumber, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetSuspensionCalibrationsAsync(companyId, trailerNumber);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetSuspensionCalibrations");

        trailerMttoGroup.MapGet("/suspensions/{id:long}", async (long id, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetSuspensionCalibrationByIdAsync(id);
            return result != null ? Results.Ok(result) : Results.NotFound(new { error = "Calibración no encontrada." });
        }).WithName("TrailerMtto_GetSuspensionCalibrationById");

        trailerMttoGroup.MapPost("/suspensions", async (CreateSuspensionCalibrationRequest request, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.CreateSuspensionCalibrationAsync(request);
            return Results.Created($"/api/v1/trailer-air-brakes-suspension/suspensions/{result.Id}", result);
        }).WithName("TrailerMtto_CreateSuspensionCalibration");

        trailerMttoGroup.MapGet("/valves", async (long companyId, string? valveType, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetPneumaticValvesAsync(companyId, valveType);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetPneumaticValves");

        trailerMttoGroup.MapPost("/valves", async (CreatePneumaticValveConfigRequest request, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.CreatePneumaticValveConfigAsync(request);
            return Results.Created($"/api/v1/trailer-air-brakes-suspension/valves/{result.Id}", result);
        }).WithName("TrailerMtto_CreatePneumaticValve");

        trailerMttoGroup.MapGet("/certifications", async (long companyId, string? trailerNumber, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetNom068CertificationsAsync(companyId, trailerNumber);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetNom068Certifications");

        trailerMttoGroup.MapPost("/certifications", async (CreateNom068CertificationRequest request, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.CreateNom068CertificationAsync(request);
            return Results.Created($"/api/v1/trailer-air-brakes-suspension/certifications/{result.Id}", result);
        }).WithName("TrailerMtto_CreateNom068Certification");

        trailerMttoGroup.MapGet("/audit-logs", async (long companyId, string? trailerNumber, ITrailerAirBrakeAndSuspensionService service) =>
        {
            var result = await service.GetAuditLogsAsync(companyId, trailerNumber);
            return Results.Ok(result);
        }).WithName("TrailerMtto_GetAuditLogs");

        MapSuspensionLegacyParityEndpoints(trailerMttoGroup);
        MapValvesLegacyParityEndpoints(trailerMttoGroup);

        return app;
    }
}
