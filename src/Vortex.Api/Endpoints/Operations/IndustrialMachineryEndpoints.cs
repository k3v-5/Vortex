using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class IndustrialMachineryEndpoints
{
    public static IEndpointRouteBuilder MapIndustrialMachineryEndpoints(this IEndpointRouteBuilder app)
    {
        var industrialMachineryGroup = app.MapGroup("/api/v1/industrial-machinery")
            .WithTags("Industrial Machinery, Weighing Scale, Collections & Specialized Operations");

        industrialMachineryGroup.MapGet("/kpi-summary", async (
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpiSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetKpiSummary");

        industrialMachineryGroup.MapGet("/weighing-tickets", async (
            [FromQuery] int? limit,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRecentWeighingTicketsAsync(limit ?? 50, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetWeighingTickets");

        industrialMachineryGroup.MapPost("/weighing-tickets", async (
            [FromBody] CreateWeighingScaleTicketRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateWeighingTicketAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/weighing-tickets/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_CreateWeighingTicket");

        industrialMachineryGroup.MapGet("/weighing-tickets/{id:int}", async (
            int id,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetWeighingTicketByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetWeighingTicketById");

        industrialMachineryGroup.MapGet("/collections", async (
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPendingCollectionsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetPendingCollections");

        industrialMachineryGroup.MapPost("/collections", async (
            [FromBody] CreateMaterialCollectionOrderRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCollectionOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/collections/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_CreateCollectionOrder");

        industrialMachineryGroup.MapGet("/collections/{id:int}", async (
            int id,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCollectionOrderByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetCollectionOrderById");

        industrialMachineryGroup.MapPost("/collections/{id:int}/items", async (
            int id,
            [FromBody] CreateCollectionItemRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCollectionItemManifestAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_AddCollectionItem");

        industrialMachineryGroup.MapGet("/units", async (
            [FromQuery] string? status,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMachineryUnitsAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetMachineryUnits");

        industrialMachineryGroup.MapPost("/units", async (
            [FromBody] RegisterMachineryUnitRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMachineryUnitAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/units/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_RegisterMachineryUnit");

        industrialMachineryGroup.MapGet("/tasks", async (
            [FromQuery] int? unitId,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMachineryTasksAsync(unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetMachineryTasks");

        industrialMachineryGroup.MapPost("/tasks", async (
            [FromBody] LogMachineryWorkTaskRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.LogMachineryTaskAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/tasks/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_LogMachineryTask");

        industrialMachineryGroup.MapGet("/ferry-crossings", async (
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFerryCrossingsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetFerryCrossings");

        industrialMachineryGroup.MapPost("/ferry-crossings", async (
            [FromBody] RegisterFerryCrossingRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateFerryCrossingAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/ferry-crossings/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_RegisterFerryCrossing");

        industrialMachineryGroup.MapGet("/landfill-units", async (
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLandfillUnitsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetLandfillUnits");

        industrialMachineryGroup.MapPost("/landfill-units", async (
            [FromBody] RegisterLandfillUnitRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLandfillUnitAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/landfill-units/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_RegisterLandfillUnit");

        industrialMachineryGroup.MapGet("/cofepris/{orderId:int}", async (
            int orderId,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCofeprisProfileByOrderIdAsync(orderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetCofeprisProfile");

        industrialMachineryGroup.MapPost("/cofepris", async (
            [FromBody] SetCofeprisProfileRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.SetCofeprisProfileAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_SetCofeprisProfile");

        industrialMachineryGroup.MapPost("/tankers", async (
            [FromBody] AssignSpecializedTankerRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.AssignSpecializedTankerAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/tankers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_AssignSpecializedTanker");

        industrialMachineryGroup.MapGet("/beneficiary-types", async (
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBeneficiaryTypesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_GetBeneficiaryTypes");

        industrialMachineryGroup.MapPost("/beneficiary-types", async (
            [FromBody] CreateBeneficiaryTypeRequest request,
            IIndustrialMachineryWeighingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBeneficiaryTypeAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/industrial-machinery/beneficiary-types/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialMachinery_CreateBeneficiaryType");

        MapWave02MachineryTrackingLegacyParity(industrialMachineryGroup);

        return app;
    }
}
