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

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01111UnitLegacyParity(RouteGroupBuilder fleetUnitsGroup)
    {
        fleetUnitsGroup.MapGet("/legacy/extended-profile", async (
            [FromQuery] int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetUnitLegacyExtendedProfileAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_GetExtendedProfile");

        fleetUnitsGroup.MapPost("/legacy/extended-profile", async (
            [FromBody] SaveUnitLegacyExtendedProfileRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.SaveUnitLegacyExtendedProfileAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: false);
        }).WithName("FleetUnits_D01111_SaveExtendedProfile");

        fleetUnitsGroup.MapPost("/legacy/workshop-status", async (
            [FromBody] ToggleUnitWorkshopStatusRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var res = await service.ToggleUnitWorkshopStatusAsync(request with { CompanyId = cid, User = actor }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_ToggleWorkshopStatus");

        fleetUnitsGroup.MapPost("/legacy/reactivate-baja/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.ReactivateBajaUnitLegacyAsync(cid, unitId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_ReactivateBaja");

        fleetUnitsGroup.MapGet("/legacy/expense-policies", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.ListUnitExpensePoliciesAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_ListExpensePolicies");

        fleetUnitsGroup.MapGet("/legacy/expense-policies/unit/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetUnitExpensePolicyByUnitAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_GetExpensePolicyByUnit");

        fleetUnitsGroup.MapGet("/legacy/expense-policies/history", async (
            [FromQuery] int? unitId,
            [FromQuery] int? policyId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.ListUnitExpensePolicyHistoryAsync(cid, unitId, policyId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_ListExpensePolicyHistory");

        fleetUnitsGroup.MapPost("/legacy/expense-policies", async (
            [FromBody] SaveUnitTravelExpensePolicyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SaveUnitTravelExpensePolicyRequest> validator,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveUnitExpensePolicyAsync(normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_SaveExpensePolicy");

        fleetUnitsGroup.MapDelete("/legacy/expense-policies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitSubTabsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteUnitExpensePolicyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetUnits_D01111_DeleteExpensePolicy");
    }
}
