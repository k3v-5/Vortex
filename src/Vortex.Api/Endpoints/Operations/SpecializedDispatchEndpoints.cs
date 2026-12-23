using System.Linq;
using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Application.Features.SpecializedDispatch.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class SpecializedDispatchEndpoints
{
    public static IEndpointRouteBuilder MapSpecializedDispatchEndpoints(this IEndpointRouteBuilder app)
    {
        var specializedDispatchGroup = app.MapGroup("/api/v1/specialized-dispatch")
            .WithTags("SpecializedDispatch")
            .RequireAuthorization();

        specializedDispatchGroup.MapGet("/summary", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetSummary");

        specializedDispatchGroup.MapGet("/dispatches", async (
            [FromQuery] int? companyId,
            [FromQuery] string? dispatchType,
            [FromQuery] string? status,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDispatchesAsync(compId, dispatchType, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetDispatches");

        specializedDispatchGroup.MapGet("/dispatches/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDispatchByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetDispatchById");

        specializedDispatchGroup.MapPost("/dispatches", async (
            [FromBody] CreateSpecializedDispatchRequest request,
            IValidator<CreateSpecializedDispatchRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.CreateDispatchAsync(compId, username, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/specialized-dispatch/dispatches/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_CreateDispatch");

        specializedDispatchGroup.MapGet("/return-trips", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReturnTripsAsync(compId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetReturnTrips");

        specializedDispatchGroup.MapGet("/return-trips/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReturnTripByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetReturnTripById");

        specializedDispatchGroup.MapPost("/return-trips", async (
            [FromBody] CreateReturnTripRequest request,
            IValidator<CreateReturnTripRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.CreateReturnTripAsync(compId, username, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/specialized-dispatch/return-trips/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_CreateReturnTrip");

        specializedDispatchGroup.MapPost("/return-trips/{id:int}/authorize", async (
            int id,
            [FromBody] AuthorizeReturnTripRequest request,
            IValidator<AuthorizeReturnTripRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.AuthorizeReturnTripAsync(id, compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_AuthorizeReturnTrip");

        specializedDispatchGroup.MapGet("/special-routes", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSpecialRoutesAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetSpecialRoutes");

        specializedDispatchGroup.MapGet("/special-routes/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSpecialRouteByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetSpecialRouteById");

        specializedDispatchGroup.MapPost("/special-routes", async (
            [FromBody] CreateSpecialRouteRequest request,
            IValidator<CreateSpecialRouteRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.CreateSpecialRouteAsync(compId, username, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/specialized-dispatch/special-routes/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_CreateSpecialRoute");

        specializedDispatchGroup.MapGet("/myscania-telemetry", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetMyScaniaSnapshotsAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetMyScaniaSnapshots");

        specializedDispatchGroup.MapPost("/myscania-telemetry/sync", async (
            [FromBody] SyncMyScaniaTelemetryRequest request,
            IValidator<SyncMyScaniaTelemetryRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.SyncMyScaniaTelemetryAsync(compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_SyncMyScaniaTelemetry");

        specializedDispatchGroup.MapGet("/base-reallocations", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetBaseReallocationsAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetBaseReallocations");

        specializedDispatchGroup.MapPost("/base-reallocations", async (
            [FromBody] ReallocateUnitBaseRequest request,
            IValidator<ReallocateUnitBaseRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.ReallocateUnitBaseAsync(compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_ReallocateUnitBase");

        specializedDispatchGroup.MapGet("/retention-holds", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetRetentionHoldsAsync(compId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetRetentionHolds");

        specializedDispatchGroup.MapPost("/retention-holds", async (
            [FromBody] RegisterUnitRetentionHoldRequest request,
            IValidator<RegisterUnitRetentionHoldRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.CreateRetentionHoldAsync(compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_RegisterRetentionHold");

        specializedDispatchGroup.MapPost("/retention-holds/{id:int}/release", async (
            int id,
            [FromBody] ReleaseUnitHoldRequest request,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.ReleaseRetentionHoldAsync(id, compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_ReleaseRetentionHold");

        specializedDispatchGroup.MapGet("/equipment-relations", async (
            [FromQuery] int? companyId,
            [FromQuery] bool? activeOnly,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetEquipmentRelationsAsync(compId, activeOnly, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetEquipmentRelations");

        specializedDispatchGroup.MapPost("/equipment-relations/couple", async (
            [FromBody] CoupleEquipmentRelationRequest request,
            IValidator<CoupleEquipmentRelationRequest> validator,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.CoupleEquipmentAsync(compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_CoupleEquipment");

        specializedDispatchGroup.MapPost("/equipment-relations/{id:int}/decouple", async (
            int id,
            [FromBody] DecoupleEquipmentRelationRequest request,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.DecoupleEquipmentAsync(id, compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_DecoupleEquipment");

        specializedDispatchGroup.MapGet("/carrier-instructions", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCarrierInstructionsAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_GetCarrierInstructions");

        specializedDispatchGroup.MapPost("/carrier-instructions", async (
            [FromBody] UpdateCarrierInstructionRequest request,
            ITenantContext tenantContext, ISpecializedDispatchService service,
            ClaimsPrincipal user,
            [FromQuery] int? companyId,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.UpdateCarrierInstructionAsync(compId, username, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedDispatch_UpdateCarrierInstruction");

        MapReturnOrdersLegacyParity(specializedDispatchGroup);
        MapSpecialRoutesLegacyParity(specializedDispatchGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
