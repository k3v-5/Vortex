using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Contracts;
using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Features.AssignmentOrders.Validators;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    public static IEndpointRouteBuilder MapAssignmentOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var assignmentOrdersGroup = app.MapGroup("/api/v1/assignment-orders").WithTags("Assignment Orders");

        assignmentOrdersGroup.MapGet("/", async (
            int? companyId,
            string? status,
            IAssignmentOrderService service,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated)
                return Results.Unauthorized();

            var authorizedCompanyId = userContext.CompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            var targetCompany = companyId.HasValue && companyId.Value > 0
                ? companyId.Value
                : authorizedCompanyId;
            if (targetCompany <= 0)
                return Results.Json(new { error = "Missing or invalid tenant company context.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden);

            if (authorizedCompanyId > 0 && targetCompany != authorizedCompanyId &&
                !userContext.IsSuperAdmin && !await userContext.HasCompanyAccessAsync(targetCompany, ct))
            {
                return Results.Json(new { error = "User does not have access to the specified company.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden);
            }

            var result = await service.ListAsync(targetCompany, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListAssignmentOrders");

        assignmentOrdersGroup.MapGet("/{id:int}", async (
            int id,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetAssignmentOrderById");

        assignmentOrdersGroup.MapPost("/", async (
            CreateAssignmentOrderRequest request,
            IValidator<CreateAssignmentOrderRequest> validator,
            IAssignmentOrderService service,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated)
                return Results.Unauthorized();

            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<int>.Failure(errors, "VALIDATION_FAILED"));
            }

            var authorizedCompanyId = userContext.CompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (authorizedCompanyId <= 0)
            {
                if (!userContext.IsSuperAdmin || request.CompanyId <= 0)
                {
                    return Results.Json(
                        new { error = "Missing or invalid tenant company context.", errorCode = "AUTH-403" },
                        statusCode: StatusCodes.Status403Forbidden);
                }
            }
            else if (request.CompanyId != authorizedCompanyId && !userContext.IsSuperAdmin)
            {
                return Results.Json(
                    new { error = "User does not have access to the specified company.", errorCode = "AUTH-403" },
                    statusCode: StatusCodes.Status403Forbidden);
            }

            var currentUser = !string.IsNullOrWhiteSpace(userContext.Username)
                ? userContext.Username.Trim()
                : tenantContext.CurrentUser;
            var result = await service.CreateAsync(request, currentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/assignment-orders/{result.Value}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateAssignmentOrder");

        assignmentOrdersGroup.MapPut("/{id:int}/status", async (
            int id,
            UpdateAssignmentOrderStatusRequest request,
            IValidator<UpdateAssignmentOrderStatusRequest> validator,
            IAssignmentOrderService service,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated)
                return Results.Unauthorized();

            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<bool>.Failure(errors, "VALIDATION_FAILED"));
            }

            var currentUser = !string.IsNullOrWhiteSpace(userContext.Username)
                ? userContext.Username.Trim()
                : tenantContext.CurrentUser;
            var result = await service.UpdateStatusAsync(id, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateAssignmentOrderStatus");

        assignmentOrdersGroup.MapPost("/{id:int}/dispatch", async (
            int id,
            IAssignmentOrderService service,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            CancellationToken ct) =>
        {
            if (!userContext.IsAuthenticated)
                return Results.Unauthorized();

            var currentUser = !string.IsNullOrWhiteSpace(userContext.Username)
                ? userContext.Username.Trim()
                : tenantContext.CurrentUser;
            var result = await service.DispatchAsync(id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DispatchAssignmentOrder");

        MapD01125TripDetailsLegacyParity(assignmentOrdersGroup);
        MapD01176DispatchBrowseLegacyParity(assignmentOrdersGroup);
        MapD01179PendingDispatchQueueLegacyParity(assignmentOrdersGroup);
        MapD01182LoadPlanLegacyParity(assignmentOrdersGroup);
        MapWave08AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave09AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave10AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave11AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave12AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave13AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave14AssignmentOrdersPickEndpoints(assignmentOrdersGroup);
        MapWave16AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave17AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave18AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave19AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave20AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave21AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave22AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave23AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave24AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave25AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);
        MapWave26AssignmentOrdersOtherEndpoints(assignmentOrdersGroup);

        return app;
    }
}
