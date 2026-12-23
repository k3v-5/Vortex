using System;
using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    public static void MapD01127TollBoothAndDispatchAuthorizationsLegacyParity(RouteGroupBuilder group)
    {
        // 1. brwAutorizaCasetas.aspx
        group.MapGet("/toll-booths/replenishments", async (
            int? companyId,
            string? status,
            DateTime? startDate,
            DateTime? endDate,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListTollBoothAuthorizationsLegacyAsync(companyId ?? 0, status, startDate, endDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListTollBoothAuthorizationsLegacy").RequireAuthorization();

        group.MapGet("/toll-booths/replenishments/{id:long}", async (
            long id,
            int? companyId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollBoothAuthorizationByIdLegacyAsync(companyId ?? 0, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTollBoothAuthorizationByIdLegacy").RequireAuthorization();

        group.MapPost("/toll-booths/replenishments", async (
            [FromBody] CreateTollBoothReplenishmentRequest request,
            int? companyId,
            IValidator<CreateTollBoothReplenishmentRequest> validator,
            IFleetMasterService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CreateTollBoothReplenishmentLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet/units/toll-booths/replenishments/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTollBoothReplenishmentLegacy").RequireAuthorization();

        group.MapPost("/toll-booths/replenishments/{id:long}/process", async (
            long id,
            [FromBody] ProcessTollBoothAuthorizationRequest request,
            int? companyId,
            IValidator<ProcessTollBoothAuthorizationRequest> validator,
            IFleetMasterService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.ProcessTollBoothAuthorizationLegacyAsync(companyId ?? 0, id, request, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ProcessTollBoothAuthorizationLegacy").RequireAuthorization();

        group.MapGet("/toll-booths/replenishments/summary", async (
            int? companyId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollBoothAuthorizationSummaryLegacyAsync(companyId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTollBoothAuthorizationSummaryLegacy").RequireAuthorization();

        // 2. brwAutorizacionPedidosDespacho.aspx
        group.MapGet("/dispatch-orders/authorizations", async (
            int? companyId,
            long? orderId,
            string? loadNumber,
            string? customer,
            DateTime? startDate,
            DateTime? endDate,
            string? origin,
            string? destination,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListPendingDispatchOrdersLegacyAsync(companyId ?? 0, orderId, loadNumber, customer, startDate, endDate, origin, destination, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListPendingDispatchOrdersLegacy").RequireAuthorization();

        group.MapPost("/dispatch-orders/authorizations", async (
            [FromBody] CreateDispatchOrderAuthorizationRequest request,
            int? companyId,
            IValidator<CreateDispatchOrderAuthorizationRequest> validator,
            IFleetMasterService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CreateDispatchOrderAuthorizationLegacyAsync(companyId ?? 0, request, username, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet/units/dispatch-orders/authorizations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateDispatchOrderAuthorizationLegacy").RequireAuthorization();

        group.MapPost("/dispatch-orders/authorizations/{id:long}/validate", async (
            long id,
            [FromBody] ValidateDispatchOrderRequest request,
            int? companyId,
            IValidator<ValidateDispatchOrderRequest> validator,
            IFleetMasterService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
                return Results.BadRequest(valResult.Errors);

            var username = user.Identity?.Name ?? "ADMIN";
            var result = await service.ValidateDispatchOrderLegacyAsync(companyId ?? 0, id, request, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateDispatchOrderLegacy").RequireAuthorization();
    }
}
