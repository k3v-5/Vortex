using Vortex.Application.Tenancy;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Features.EquipmentChecklist.Services;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class EquipmentChecklistsEndpoints
{
    public static IEndpointRouteBuilder MapEquipmentChecklistsEndpoints(this IEndpointRouteBuilder app)
    {
        var eclGroup = app.MapGroup("/api/v1/equipment-checklists").WithTags("Equipment Checklists & Workshop Tasks");

        eclGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetKpis");

        eclGroup.MapGet("/templates", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTemplatesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetTemplates");

        eclGroup.MapPost("/templates", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateEquipmentChecklistTemplateRequest request,
            IValidator<CreateEquipmentChecklistTemplateRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateTemplateAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/templates/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateTemplate");

        eclGroup.MapGet("/executions", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetExecutionsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetExecutions");

        eclGroup.MapPost("/executions", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateEquipmentChecklistExecutionRequest request,
            IValidator<CreateEquipmentChecklistExecutionRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateExecutionAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/executions/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateExecution");

        eclGroup.MapPost("/executions/approve", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] ApproveEquipmentChecklistRequest request,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.ApproveExecutionAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_ApproveExecution");

        eclGroup.MapGet("/action-plans", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetActionPlansAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetActionPlans");

        eclGroup.MapPost("/action-plans", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateEquipmentActionPlanRequest request,
            IValidator<CreateEquipmentActionPlanRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateActionPlanAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/action-plans/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateActionPlan");

        eclGroup.MapPost("/action-plans/resolve", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] ResolveEquipmentActionPlanRequest request,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.ResolveActionPlanAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_ResolveActionPlan");

        eclGroup.MapGet("/task-masters", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTaskMastersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetTaskMasters");

        eclGroup.MapPost("/task-masters", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateWorkshopTaskMasterRequest request,
            IValidator<CreateWorkshopTaskMasterRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateTaskMasterAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/task-masters/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateTaskMaster");

        eclGroup.MapGet("/task-classifications", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTaskClassificationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetTaskClassifications");

        eclGroup.MapGet("/preventative-classifications", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPreventativeClassificationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetPreventativeClassifications");

        eclGroup.MapGet("/scheduled-tasks", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetScheduledTasksAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetScheduledTasks");

        eclGroup.MapPost("/scheduled-tasks", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateScheduledTaskAssignmentRequest request,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateScheduledTaskAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/scheduled-tasks/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateScheduledTask");

        eclGroup.MapGet("/tools", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetToolsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetTools");

        eclGroup.MapPost("/tools", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateWorkshopToolItemRequest request,
            IValidator<CreateWorkshopToolItemRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateToolAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/tools/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateTool");

        eclGroup.MapPost("/tools/assign", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] AssignToolRequest request,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.AssignToolAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_AssignTool");

        eclGroup.MapPost("/tools/return", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] ReturnToolRequest request,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.ReturnToolAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_ReturnTool");

        eclGroup.MapGet("/containers", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetContainersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetContainers");

        eclGroup.MapPost("/containers", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateYardContainerInventoryRequest request,
            IValidator<CreateYardContainerInventoryRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateContainerAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/containers/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateContainer");

        eclGroup.MapGet("/service-requests", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetServiceRequestsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetServiceRequests");

        eclGroup.MapPost("/service-requests", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateServiceRequestTicketRequest request,
            IValidator<CreateServiceRequestTicketRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateServiceRequestAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/service-requests/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateServiceRequest");

        eclGroup.MapGet("/assembly-bundles", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAssemblyBundlesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetAssemblyBundles");

        eclGroup.MapPost("/assembly-bundles", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader, ITenantContext tenantContext,
            [FromBody] CreateAssemblyPreparationBundleRequest request,
            IValidator<CreateAssemblyPreparationBundleRequest> validator,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAssemblyBundleAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/equipment-checklists/assembly-bundles/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_CreateAssemblyBundle");

        MapLegacyClassificationsParityEndpoints(eclGroup);
        MapToolHandoverParityEndpoints(eclGroup);
        MapContainersLegacyParityEndpoints(eclGroup);
        MapD01189ToolTransfersLegacyParity(eclGroup);
        return app;
    }

    private static int ResolveCid(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
}
