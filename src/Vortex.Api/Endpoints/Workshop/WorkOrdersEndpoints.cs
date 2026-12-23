using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Workshop.DTOs;
using Vortex.Application.Features.Workshop.Services;
using Vortex.Application.Features.Workshop.Validators;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkOrdersEndpoints
{
    public static IEndpointRouteBuilder MapWorkOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var workOrdersGroup = app.MapGroup("/api/v1/work-orders").WithTags("Workshop & Maintenance");

        workOrdersGroup.MapGet("/", async (
            int? companyId,
            string? status,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var targetCompany = companyId.GetValueOrDefault(tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.ListAsync(targetCompany, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListWorkOrders");

        workOrdersGroup.MapGet("/{id:int}", async (
            int id,
            IWorkOrderService service,
            CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetWorkOrderById");

        workOrdersGroup.MapPost("/", async (
            CreateWorkOrderRequest request,
            IValidator<CreateWorkOrderRequest> validator,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<int>.Failure(errors, "VALIDATION_FAILED"));
            }

            var currentUser = tenantContext.CurrentUser;
            var result = await service.CreateAsync(request, currentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/work-orders/{result.Value}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateWorkOrder");

        workOrdersGroup.MapPut("/{id:int}/status", async (
            int id,
            UpdateWorkOrderStatusRequest request,
            IValidator<UpdateWorkOrderStatusRequest> validator,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<bool>.Failure(errors, "VALIDATION_FAILED"));
            }

            var currentUser = tenantContext.CurrentUser;
            var result = await service.UpdateStatusAsync(id, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateWorkOrderStatus");

        workOrdersGroup.MapPost("/{id:int}/tasks", async (
            int id,
            AddWorkOrderTaskRequest request,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var currentUser = tenantContext.CurrentUser;
            var result = await service.CreateTaskAsync(id, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddWorkOrderTask");

        workOrdersGroup.MapPost("/{id:int}/parts", async (
            int id,
            AddWorkOrderPartRequest request,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var currentUser = tenantContext.CurrentUser;
            var result = await service.CreatePartAsync(id, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddWorkOrderPart");

        workOrdersGroup.MapPost("/{id:int}/authorize", async (
            int id,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var approver = tenantContext.CurrentUser;
            var result = await service.AuthorizeAsync(id, approver, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeWorkOrder");

        workOrdersGroup.MapPost("/{id:int}/start", async (
            int id,
            IWorkOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var currentUser = tenantContext.CurrentUser;
            var result = await service.StartExecutionAsync(id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("StartWorkOrderExecution");

        MapD01198WeeklyMaintenanceCostReportLegacyParity(workOrdersGroup);
        MapWave01MaintenanceReportsLegacyParity(workOrdersGroup);
        MapWave03MaintenanceTrackingLegacyParity(workOrdersGroup);

        return app;
    }
}
