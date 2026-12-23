using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    private static void MapD01120IdleUnitsWithoutTripsLegacyParity(RouteGroupBuilder executiveBiGroup)
    {
        executiveBiGroup.MapGet("/legacy/idle-units-without-trips", async (
            [FromQuery] int? companyId,
            [FromQuery] string? operatorFilter,
            [FromQuery] string? unitFilter,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] bool? canEditUnitStatus,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListIdleUnitsWithoutActiveTripsLegacyAsync(
                cid, operatorFilter, unitFilter, startDate, endDate, canEditUnitStatus ?? true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExecutiveBi_D01120_ListIdleUnitsWithoutTrips");

        executiveBiGroup.MapGet("/legacy/idle-units-without-trips/yards", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListIdleUnitYardsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExecutiveBi_D01120_ListIdleUnitYards");

        executiveBiGroup.MapGet("/legacy/idle-units-without-trips/statuses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListIdleUnitObservationStatusesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExecutiveBi_D01120_ListIdleUnitStatuses");

        executiveBiGroup.MapPost("/legacy/idle-units-without-trips/save-status", async (
            [FromBody] SaveIdleUnitWithoutTripStatusRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveIdleUnitWithoutTripStatusRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            string actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var clean = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveIdleUnitWithoutTripStatusLegacyAsync(cid, clean, actor, ct);
            if (res.IsSuccess) return Results.Ok(new { message = res.Value });
            if (res.ErrorCode == "FORBIDDEN_RULE")
                return Results.Json(new { error = res.Error }, statusCode: StatusCodes.Status403Forbidden);
            return EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExecutiveBi_D01120_SaveIdleUnitStatus");

        executiveBiGroup.MapPost("/legacy/idle-units-without-trips/toggle-hide-operator", async (
            [FromBody] ToggleHideOperatorIdleUnitRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ToggleHideOperatorIdleUnitRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            string actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var clean = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.ToggleHideOperatorIdleUnitLegacyAsync(cid, clean, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExecutiveBi_D01120_ToggleHideOperatorIdleUnit");

        executiveBiGroup.MapGet("/legacy/idle-units-without-trips/export", async (
            [FromQuery] int? companyId,
            [FromQuery] string? operatorFilter,
            [FromQuery] string? unitFilter,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] bool? canEditUnitStatus,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ExportIdleUnitsWithoutTripsLegacyAsync(
                cid, operatorFilter, unitFilter, startDate, endDate, canEditUnitStatus ?? true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ExecutiveBi_D01120_ExportIdleUnitsWithoutTrips");
    }
}
