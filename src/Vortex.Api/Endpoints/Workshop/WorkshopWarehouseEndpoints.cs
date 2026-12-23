using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.WorkshopAndWarehouse.DTOs;
using Vortex.Application.Features.WorkshopAndWarehouse.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static class WorkshopWarehouseEndpoints
{
    public static IEndpointRouteBuilder MapWorkshopWarehouseEndpoints(this IEndpointRouteBuilder app)
    {
        var workshopWarehouseGroup = app.MapGroup("/api/v1/workshop-warehouse").WithTags("Workshop & Warehouse");

        workshopWarehouseGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetKpis");

        workshopWarehouseGroup.MapGet("/work-orders", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetWorkOrdersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetWorkOrders");

        workshopWarehouseGroup.MapGet("/work-orders/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetWorkOrderByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Workshop_GetWorkOrderById");

        workshopWarehouseGroup.MapPost("/work-orders", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateWorkshopWorkOrderPayload payload,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateWorkOrderAsync(payload, cid, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-warehouse/work-orders/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_CreateWorkOrder");

        workshopWarehouseGroup.MapPost("/work-orders/{id:int}/complete", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CompleteWorkOrderRequest request,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CompleteWorkOrderAsync(id, request.ResolutionNotes, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_CompleteWorkOrder");

        workshopWarehouseGroup.MapGet("/work-orders/{id:int}/parts", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetPartRequisitionsByWorkOrderAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetPartRequisitions");

        workshopWarehouseGroup.MapPost("/part-requisitions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreatePartRequisitionPayload payload,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.RequestPartForWorkOrderAsync(payload, cid, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-warehouse/part-requisitions/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_RequestPart");

        workshopWarehouseGroup.MapPost("/part-requisitions/{id:int}/dispatch", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] DispatchPartRequest request,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DispatchPartRequisitionAsync(id, request.QuantityToDispatch, request.DispatchedBy, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_DispatchPart");

        workshopWarehouseGroup.MapGet("/work-orders/{id:int}/mechanic-actions", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetMechanicActionsByWorkOrderAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetMechanicActions");

        workshopWarehouseGroup.MapPost("/mechanic-actions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateMechanicLaborActionPayload payload,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateMechanicActionAsync(payload, cid, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-warehouse/mechanic-actions/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_RecordMechanicAction");

        workshopWarehouseGroup.MapGet("/warehouse-locations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetWarehouseLocationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetWarehouseLocations");

        workshopWarehouseGroup.MapPost("/warehouse-locations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateWarehouseStorageLocationPayload payload,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateWarehouseLocationAsync(payload, cid, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-warehouse/warehouse-locations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_CreateWarehouseLocation");

        workshopWarehouseGroup.MapGet("/catalog-parts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetCatalogPartsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetCatalogParts");

        workshopWarehouseGroup.MapPost("/catalog-parts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCatalogPartProductPayload payload,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreatePartProductAsync(payload, cid, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-warehouse/catalog-parts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_CreateCatalogPart");

        workshopWarehouseGroup.MapGet("/maintenance-kits", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetMaintenanceKitsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_GetMaintenanceKits");

        workshopWarehouseGroup.MapPost("/maintenance-kits", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateMaintenanceKitPayload payload,
            IWorkshopAndWarehouseService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateMaintenanceKitAsync(payload, cid, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/workshop-warehouse/maintenance-kits/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Workshop_CreateMaintenanceKit");

        return app;
    }
}
