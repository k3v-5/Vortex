using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    public static void MapD01125TripDetailsLegacyParity(RouteGroupBuilder assignmentOrdersGroup)
    {
        assignmentOrdersGroup.MapGet("/{id:int}/readonly-detail", async (
            int id,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTripDetailReadOnlyAsync(id, useMiles: false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_GetReadOnlyDetail").RequireAuthorization();

        assignmentOrdersGroup.MapGet("/{id:int}/readonly-detail-b1", async (
            int id,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTripDetailReadOnlyAsync(id, useMiles: true, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_GetReadOnlyDetailB1").RequireAuthorization();

        assignmentOrdersGroup.MapPost("/{id:int}/toll-booths", async (
            int id,
            [FromBody] SaveTripTollBoothRequest request,
            IValidator<SaveTripTollBoothRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var command = request with { AssignmentOrderId = id };
            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = command.CompanyId > 0 ? command.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.SaveTripTollBoothAsync(command with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_SaveTollBooth").RequireAuthorization();

        assignmentOrdersGroup.MapDelete("/toll-booths/{id:int}", async (
            int id,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.DeleteTripTollBoothAsync(id, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_DeleteTollBooth").RequireAuthorization();

        assignmentOrdersGroup.MapPost("/{id:int}/validate-tolls", async (
            int id,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.ValidateTripTollBoothsAsync(id, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_ValidateTolls").RequireAuthorization();

        assignmentOrdersGroup.MapPut("/{id:int}/route-tolls", async (
            int id,
            [FromBody] UpdateTripRouteTollsRequest request,
            IValidator<UpdateTripRouteTollsRequest> validator,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var command = request with { AssignmentOrderId = id };
            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.UpdateTripRouteTollsAsync(command, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_UpdateRouteTolls").RequireAuthorization();

        assignmentOrdersGroup.MapPut("/{id:int}/thermo-hours", async (
            int id,
            [FromBody] UpdateReeferThermoHoursRequest request,
            IValidator<UpdateReeferThermoHoursRequest> validator,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var command = request with { AssignmentOrderId = id };
            var validation = await validator.ValidateAsync(command, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.UpdateReeferThermoHoursAsync(command, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_UpdateThermoHours").RequireAuthorization();

        assignmentOrdersGroup.MapPost("/freight-orders/external-data", async (
            [FromBody] SaveFreightOrderExternalDataRequest request,
            IValidator<SaveFreightOrderExternalDataRequest> validator,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.SaveFreightOrderExternalDataAsync(request, username, ct);
            return result.IsSuccess ? Results.Ok(new { orderId = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AssignmentOrders_SaveFreightOrderExternalData").RequireAuthorization();
    }
}
