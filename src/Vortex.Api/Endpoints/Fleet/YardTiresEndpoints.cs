using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class YardTiresEndpoints
{
    public static IEndpointRouteBuilder MapYardTiresEndpoints(this IEndpointRouteBuilder app)
    {
        var yardTireGroup = app.MapGroup("/api/v1/yard-tires")
            .WithTags("Control de Neumáticos en Patio y Telemetría");

        yardTireGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetSummary");

        yardTireGroup.MapGet("/tires", async (
            int? companyId,
            string? status,
            string? yardLocation,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTiresAsync(effectiveCompanyId, status, yardLocation, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetTires");

        yardTireGroup.MapGet("/tires/{id:int}", async (
            int id,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTireByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("YardTire_GetTireById");

        yardTireGroup.MapPost("/tires", async (
            CreateYardTireDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTireAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-tires/tires/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_CreateTire");

        yardTireGroup.MapPut("/tires/{id:int}", async (
            int id,
            UpdateYardTireDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID de la ruta no coincide con el payload.");
            var result = await service.UpdateTireAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_UpdateTire");

        yardTireGroup.MapGet("/mountings", async (
            int? companyId,
            bool? activeOnly,
            string? unit,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetMountingsAsync(effectiveCompanyId, activeOnly, unit, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetMountings");

        yardTireGroup.MapPost("/mountings", async (
            MountYardTireDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.MountTireAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-tires/mountings/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_MountTire");

        yardTireGroup.MapPost("/dismount", async (
            DismountYardTireDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.DismountTireAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_DismountTire");

        yardTireGroup.MapGet("/inspections", async (
            int? companyId,
            string? unit,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInspectionsAsync(effectiveCompanyId, unit, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetInspections");

        yardTireGroup.MapPost("/inspections", async (
            RecordMillimeterInspectionDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInspectionAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-tires/inspections/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_RecordInspection");

        yardTireGroup.MapGet("/pending-dismount", async (
            int? companyId,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTiresPendingDismountAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetPendingDismount");

        yardTireGroup.MapGet("/rotations", async (
            int? companyId,
            string? unit,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetRotationsAsync(effectiveCompanyId, unit, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetRotations");

        yardTireGroup.MapPost("/rotations", async (
            ExecuteYardTireRotationDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.ProcessRotationAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-tires/rotations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_ExecuteRotation");

        yardTireGroup.MapGet("/retread-orders", async (
            int? companyId,
            string? status,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetRetreadOrdersAsync(effectiveCompanyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetRetreadOrders");

        yardTireGroup.MapPost("/retread-shipment", async (
            CreateRetreadShipmentDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRetreadShipmentAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-tires/retread-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_CreateRetreadShipment");

        yardTireGroup.MapPost("/retread-reception", async (
            ReceiveRetreadOrderDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.ReceiveRetreadOrderAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_ReceiveRetreadOrder");

        yardTireGroup.MapGet("/scrap-disposals", async (
            int? companyId,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetScrapDisposalsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_GetScrapDisposals");

        yardTireGroup.MapPost("/scrap-disposal", async (
            RecordScrapDisposalDto dto,
            ITenantContext tenantContext, IYardTireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateScrapDisposalAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-tires/scrap-disposals/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardTire_RecordScrapDisposal");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
