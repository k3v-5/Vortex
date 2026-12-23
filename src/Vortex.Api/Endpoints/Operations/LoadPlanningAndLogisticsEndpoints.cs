using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Application.Features.LoadPlanningAndLogistics.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class LoadPlanningAndLogisticsEndpoints
{
    public static IEndpointRouteBuilder MapLoadPlanningAndLogisticsEndpoints(this IEndpointRouteBuilder app)
    {
        var loadPlanningGroup = app.MapGroup("/api/v1/load-planning")
            .WithTags("LoadPlanningAndLogistics - Planes de Carga, Pedidos de Transporte y Madrinas");

        loadPlanningGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetKpis");

        loadPlanningGroup.MapGet("/load-plans", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromQuery] string? status,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = pageNumber <= 0 ? 1 : pageNumber;
            var pSize = pageSize <= 0 ? 20 : pageSize;
            var result = await service.GetLoadPlansAsync(cid, pNum, pSize, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetLoadPlans");

        loadPlanningGroup.MapGet("/load-plans/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLoadPlanByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("LoadPlanning_GetLoadPlanById");

        loadPlanningGroup.MapPost("/load-plans", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateLogisticsLoadPlanRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateLoadPlanAsync(req, "SupervisorTrafico", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/load-planning/load-plans/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_CreateLoadPlan");

        loadPlanningGroup.MapPost("/load-plans/{id:int}/dispatch", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ValidateAndDispatchLoadPlanRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var req = request with { LoadPlanId = id };
            var result = await service.ValidateAndDispatchLoadPlanAsync(req, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_DispatchLoadPlan");

        loadPlanningGroup.MapGet("/transport-orders", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromQuery] string? status,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = pageNumber <= 0 ? 1 : pageNumber;
            var pSize = pageSize <= 0 ? 20 : pageSize;
            var result = await service.GetTransportOrdersAsync(cid, pNum, pSize, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetTransportOrders");

        loadPlanningGroup.MapPost("/transport-orders", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateTransportOrderRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateTransportOrderAsync(req, "EjecutivoVentas", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/load-planning/transport-orders/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_CreateTransportOrder");

        loadPlanningGroup.MapPost("/transport-orders/{orderId:int}/assign-plan/{planId:int}", async (
            int orderId,
            int planId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.AssignOrderToLoadPlanAsync(orderId, planId, cid, "PlanificadorLogistico", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_AssignOrderToPlan");

        loadPlanningGroup.MapGet("/car-haulers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromQuery] string? operationalStatus,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = pageNumber <= 0 ? 1 : pageNumber;
            var pSize = pageSize <= 0 ? 20 : pageSize;
            var result = await service.GetCarHaulersAsync(cid, pNum, pSize, operationalStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetCarHaulers");

        loadPlanningGroup.MapPost("/car-haulers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCarHaulerMadrinaYardItemRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCarHaulerAsync(req, "SupervisorPatio", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/load-planning/car-haulers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_CreateCarHauler");

        loadPlanningGroup.MapGet("/tracked-vins", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromQuery] string? vinNumber,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = pageNumber <= 0 ? 1 : pageNumber;
            var pSize = pageSize <= 0 ? 20 : pageSize;
            var result = await service.GetTrackedVinsAsync(cid, pNum, pSize, vinNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetTrackedVins");

        loadPlanningGroup.MapPost("/tracked-vins", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateVehicleVinTrackingItemRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateVehicleVinAsync(req, "InspectorCarga", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/load-planning/tracked-vins/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_RegisterTrackedVin");

        loadPlanningGroup.MapGet("/rigging-equipments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = pageNumber <= 0 ? 1 : pageNumber;
            var pSize = pageSize <= 0 ? 20 : pageSize;
            var result = await service.GetEquipmentAssignmentsAsync(cid, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetRiggingEquipments");

        loadPlanningGroup.MapPost("/rigging-equipments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCargoRiggingEquipmentAssignmentRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateEquipmentAssignmentAsync(req, "AlmacenRigging", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/load-planning/rigging-equipments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_CreateRiggingEquipment");

        loadPlanningGroup.MapGet("/cargo-classifications", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = pageNumber <= 0 ? 1 : pageNumber;
            var pSize = pageSize <= 0 ? 20 : pageSize;
            var result = await service.GetCargoClassificationsAsync(cid, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_GetCargoClassifications");

        loadPlanningGroup.MapPost("/cargo-classifications", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCargoTypeClassificationRequest request,
            ITenantContext tenantContext, ILoadPlanningAndLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCargoClassificationAsync(req, "AdministradorTrafico", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/load-planning/cargo-classifications/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("LoadPlanning_CreateCargoClassification");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
