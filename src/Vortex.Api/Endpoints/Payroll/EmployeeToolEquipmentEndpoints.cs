using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class EmployeeToolEquipmentEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeToolEquipmentEndpoints(this IEndpointRouteBuilder app)
    {
        var toolEquipmentGroup = app.MapGroup("/api/v1/employee-tool-equipment").WithTags("Employee Tool & Equipment Assignment");

        toolEquipmentGroup.MapGet("/categories", async (int companyId, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetCategoriesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_GetCategories");

        toolEquipmentGroup.MapGet("/categories/{id:int}", async (int id, int companyId, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetCategoryByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ToolEquipment_GetCategoryById");

        toolEquipmentGroup.MapPost("/categories", async (CreateToolEquipmentCategoryRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<CreateToolEquipmentCategoryRequest> validator, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateCategoryAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-tool-equipment/categories/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_CreateCategory");

        toolEquipmentGroup.MapPut("/categories/{id:int}", async (int id, UpdateToolEquipmentCategoryRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<UpdateToolEquipmentCategoryRequest> validator, CancellationToken ct) =>
        {
            if (id != request.Id) return Results.BadRequest("ID en ruta no coincide con payload.");
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.UpdateCategoryAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_UpdateCategory");

        toolEquipmentGroup.MapGet("/items", async (int companyId, int? categoryId, ToolItemStatus? status, string? searchTerm, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetItemsPagedAsync(companyId, categoryId, status, searchTerm, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("ToolEquipment_GetItemsPaged");

        toolEquipmentGroup.MapGet("/items/{id:int}", async (int id, int companyId, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetItemByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ToolEquipment_GetItemById");

        toolEquipmentGroup.MapPost("/items", async (CreateToolEquipmentItemRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<CreateToolEquipmentItemRequest> validator, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateItemAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-tool-equipment/items/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_CreateItem");

        toolEquipmentGroup.MapPut("/items/{id:int}", async (int id, UpdateToolEquipmentItemRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<UpdateToolEquipmentItemRequest> validator, CancellationToken ct) =>
        {
            if (id != request.Id) return Results.BadRequest("ID en ruta no coincide con payload.");
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.UpdateItemAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_UpdateItem");

        toolEquipmentGroup.MapGet("/assignments", async (int companyId, int? employeeId, int? unitId, AssignmentStatus? status, string? searchTerm, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetAssignmentsPagedAsync(companyId, employeeId, unitId, status, searchTerm, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("ToolEquipment_GetAssignmentsPaged");

        toolEquipmentGroup.MapGet("/assignments/{id:int}", async (int id, int companyId, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetAssignmentByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ToolEquipment_GetAssignmentById");

        toolEquipmentGroup.MapPost("/assignments", async (CreateToolEquipmentAssignmentRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<CreateToolEquipmentAssignmentRequest> validator, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateAssignmentAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-tool-equipment/assignments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_CreateAssignment");

        toolEquipmentGroup.MapPost("/assignments/{id:int}/return", async (int id, ReturnToolEquipmentAssignmentRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<ReturnToolEquipmentAssignmentRequest> validator, CancellationToken ct) =>
        {
            if (id != request.AssignmentId) return Results.BadRequest("ID en ruta no coincide con payload.");
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.ReturnAssignmentAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_ReturnAssignment");

        toolEquipmentGroup.MapPost("/assignments/{id:int}/transfer", async (int id, TransferCustodyRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<TransferCustodyRequest> validator, CancellationToken ct) =>
        {
            if (id != request.AssignmentId) return Results.BadRequest("ID en ruta no coincide con payload.");
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.TransferCustodyAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_TransferCustody");

        toolEquipmentGroup.MapGet("/assignments/{id:int}/history", async (int id, int companyId, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetTransferHistoryAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_GetTransferHistory");

        toolEquipmentGroup.MapGet("/audits", async (int companyId, int? unitId, DateTime? fromDate, DateTime? toDate, int? pageNumber, int? pageSize, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditsPagedAsync(companyId, unitId, fromDate, toDate, pageNumber ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("ToolEquipment_GetAuditsPaged");

        toolEquipmentGroup.MapPost("/audits", async (CreateVehicleAccessoryAuditRequest request, ITenantContext tenantContext, IEmployeeToolEquipmentService service, IValidator<CreateVehicleAccessoryAuditRequest> validator, CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

            var result = await service.CreateCabAuditAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-tool-equipment/audits/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_CreateCabAudit");

        toolEquipmentGroup.MapGet("/kpis", async (int companyId, ITenantContext tenantContext, IEmployeeToolEquipmentService service, CancellationToken ct) =>
        {
            var result = await service.GetSummaryKpisAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ToolEquipment_GetSummaryKpis");

        return app;
    }
}