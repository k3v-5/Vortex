using System;
using Vortex.Api.Extensions;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Workshop;

public static class TrailerMaintenanceEndpoints
{
    public static IEndpointRouteBuilder MapTrailerMaintenanceEndpoints(this IEndpointRouteBuilder app)
    {
        var trailerMaintenanceGroup = app.MapGroup("/api/v1/trailer-maintenance")
            .WithTags("TrailerMaintenance");

        trailerMaintenanceGroup.MapGet("/kpis", async (ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var kpis = await service.GetKpisAsync(ct);
            return Results.Ok(kpis);
        }).WithName("TrailerMaintenance_GetKpis");

        trailerMaintenanceGroup.MapGet("/equipments", async (
            int? page,
            int? pageSize,
            string? searchTerm,
            TowingEquipmentType? equipmentType,
            TowingEquipmentStatus? status,
            bool? hasReeferUnit,
            string? yardLocation,
            ITrailerMaintenanceService service,
            CancellationToken ct) =>
        {
            var request = new TrailerMaintenancePagedFilterRequest(
                Page: page ?? 1,
                PageSize: pageSize ?? 50,
                SearchTerm: searchTerm,
                EquipmentType: equipmentType,
                Status: status,
                HasReeferUnit: hasReeferUnit,
                YardLocation: yardLocation
            );
            var paged = await service.GetPagedEquipmentsAsync(request, ct);
            return Results.Ok(paged);
        }).WithName("TrailerMaintenance_GetPagedEquipments");

        trailerMaintenanceGroup.MapGet("/equipments/{id:int}", async (int id, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var equipment = await service.GetEquipmentByIdAsync(id, ct);
            return equipment != null ? Results.Ok(equipment) : Results.NotFound($"Equipo con ID {id} no encontrado.");
        }).WithName("TrailerMaintenance_GetEquipmentById");

        trailerMaintenanceGroup.MapPost("/equipments", async (CreateTowingEquipmentRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var created = await service.CreateEquipmentAsync(request, ct);
                return Results.Created($"/api/v1/trailer-maintenance/equipments/{created.Id}", created);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_CreateEquipment");

        trailerMaintenanceGroup.MapPut("/equipments/{id:int}", async (int id, UpdateTowingEquipmentRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var adjusted = request with { Id = id };
                var updated = await service.UpdateEquipmentAsync(adjusted, ct);
                return Results.Ok(updated);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_UpdateEquipment");

        trailerMaintenanceGroup.MapDelete("/equipments/{id:int}", async (int id, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var deleted = await service.DeleteEquipmentAsync(id, ct);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_DeleteEquipment");

        trailerMaintenanceGroup.MapPost("/equipments/{id:int}/reactivate", async (int id, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var reactivated = await service.ReactivateEquipmentAsync(id, ct);
                return Results.Ok(reactivated);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_ReactivateEquipment");

        trailerMaintenanceGroup.MapGet("/couplings", async (ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var couplings = await service.GetActiveCouplingsAsync(ct);
            return Results.Ok(couplings);
        }).WithName("TrailerMaintenance_GetCouplings");

        trailerMaintenanceGroup.MapPost("/couplings", async (CreateDollyCouplingRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var created = await service.CoupleDollyAsync(request, ct);
                return Results.Created($"/api/v1/trailer-maintenance/couplings/{created.Id}", created);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_CoupleDolly");

        trailerMaintenanceGroup.MapPost("/couplings/decouple", async (DecoupleDollyRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var decoupled = await service.DecoupleDollyAsync(request, ct);
                return Results.Ok(decoupled);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_DecoupleDolly");

        trailerMaintenanceGroup.MapGet("/orders", async (int? equipmentId, MaintenanceOrderStatus? status, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var orders = await service.GetMaintenanceOrdersAsync(equipmentId, status, ct);
            return Results.Ok(orders);
        }).WithName("TrailerMaintenance_GetOrders");

        trailerMaintenanceGroup.MapGet("/orders/{id:int}", async (int id, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var order = await service.GetMaintenanceOrderByIdAsync(id, ct);
            return order != null ? Results.Ok(order) : Results.NotFound($"Orden con ID {id} no encontrada.");
        }).WithName("TrailerMaintenance_GetOrderById");

        trailerMaintenanceGroup.MapPost("/orders", async (CreateEquipmentMaintenanceOrderRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var created = await service.CreateMaintenanceOrderAsync(request, ct);
                return Results.Created($"/api/v1/trailer-maintenance/orders/{created.Id}", created);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_CreateOrder");

        trailerMaintenanceGroup.MapPut("/orders/{id:int}/status", async (int id, UpdateEquipmentMaintenanceOrderStatusRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var adjusted = request with { OrderId = id };
                var updated = await service.UpdateOrderStatusAsync(adjusted, ct);
                return Results.Ok(updated);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_UpdateOrderStatus");

        trailerMaintenanceGroup.MapPost("/orders/{id:int}/certify", async (int id, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var certified = await service.CertifyAndCloseOrderAsync(id, "SUPERVISOR_CALIDAD", ct);
                return Results.Ok(certified);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_CertifyOrder");

        trailerMaintenanceGroup.MapGet("/orders/{orderId:int}/tasks", async (int orderId, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var tasks = await service.GetTasksByOrderIdAsync(orderId, ct);
            return Results.Ok(tasks);
        }).WithName("TrailerMaintenance_GetTasks");

        trailerMaintenanceGroup.MapPost("/orders/{orderId:int}/tasks", async (int orderId, CreateMaintenanceTaskItemRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var adjusted = request with { MaintenanceOrderId = orderId };
            var created = await service.AddTaskItemAsync(adjusted, ct);
            return Results.Created($"/api/v1/trailer-maintenance/orders/{orderId}/tasks/{created.Id}", created);
        }).WithName("TrailerMaintenance_AddTask");

        trailerMaintenanceGroup.MapPost("/tasks/{taskId:int}/complete", async (int taskId, CompleteTaskRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var completed = await service.CompleteTaskItemAsync(taskId, request.Notes ?? "Tarea completada satisfactoriamente", ct);
            return completed ? Results.Ok(new { success = true }) : Results.NotFound();
        }).WithName("TrailerMaintenance_CompleteTask");

        trailerMaintenanceGroup.MapGet("/telemetry/{equipmentId:int}", async (int equipmentId, int? limit, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var logs = await service.GetReeferTelemetryLogsAsync(equipmentId, limit ?? 50, ct);
            return Results.Ok(logs);
        }).WithName("TrailerMaintenance_GetTelemetry");

        trailerMaintenanceGroup.MapPost("/telemetry", async (RecordReeferTelemetryRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var recorded = await service.RecordTelemetryAsync(request, ct);
                return Results.Created($"/api/v1/trailer-maintenance/telemetry/{recorded.Id}", recorded);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_RecordTelemetry");

        trailerMaintenanceGroup.MapGet("/inspections/{equipmentId:int}", async (int equipmentId, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            var inspections = await service.GetInspectionsAsync(equipmentId, ct);
            return Results.Ok(inspections);
        }).WithName("TrailerMaintenance_GetInspections");

        trailerMaintenanceGroup.MapPost("/inspections", async (CreateEquipmentInspectionRequest request, ITrailerMaintenanceService service, CancellationToken ct) =>
        {
            try
            {
                var inspection = await service.CreateInspectionAsync(request, ct);
                return Results.Created($"/api/v1/trailer-maintenance/inspections/{inspection.Id}", inspection);
            }
            catch (Exception ex)
            {
                return EndpointTenantResolver.MapException(ex);
            }
        }).WithName("TrailerMaintenance_CreateInspection");

        TrailerMaintenanceEndpointsDollyLegacyParity.MapDollyLegacyParity(trailerMaintenanceGroup);

        return app;
    }
}
