using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapWorkshopsAndTasksD01101Parity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/workshops/bases", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOperatingBasesForWorkshopLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Workshop_ListOperatingBasesForWorkshopLegacy");

        group.MapGet("/legacy/workshops", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListWorkshopFacilitiesLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Workshop_ListLegacyWorkshopFacilities");

        group.MapGet("/legacy/workshops/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetWorkshopFacilityByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_GetLegacyWorkshopFacilityById");

        group.MapPost("/legacy/workshops", async (
            [FromBody] SaveWorkshopFacilityLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SaveWorkshopFacilityLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.SaveWorkshopFacilityLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_SaveLegacyWorkshopFacility");

        group.MapDelete("/legacy/workshops/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteWorkshopFacilityLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_DeleteLegacyWorkshopFacility");

        group.MapGet("/legacy/task-catalog/classifications", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListWorkshopTaskClassificationsDropdownLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Workshop_ListLegacySimpleTaskClassifications");

        group.MapGet("/legacy/task-catalog", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListWorkshopSimpleTasksLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Workshop_ListLegacySimpleTasks");

        group.MapGet("/legacy/task-catalog/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetWorkshopSimpleTaskByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_GetLegacySimpleTaskById");

        group.MapPost("/legacy/task-catalog", async (
            [FromBody] SaveWorkshopSimpleTaskLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SaveWorkshopSimpleTaskLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.SaveWorkshopSimpleTaskLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_SaveLegacySimpleTask");

        group.MapDelete("/legacy/task-catalog/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteWorkshopSimpleTaskLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_DeleteLegacySimpleTask");

        group.MapGet("/legacy/machinery-tasks", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListMachineryTasksLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Workshop_ListLegacyMachineryTasks");

        group.MapGet("/legacy/machinery-tasks/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetMachineryTaskByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_GetLegacyMachineryTaskById");

        group.MapPost("/legacy/machinery-tasks", async (
            [FromBody] SaveMachineryTaskLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SaveMachineryTaskLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.SaveMachineryTaskLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_SaveLegacyMachineryTask");

        group.MapDelete("/legacy/machinery-tasks/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteMachineryTaskLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Workshop_DeleteLegacyMachineryTask");
    }
}
