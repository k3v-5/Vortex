using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using FluentValidation;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripIncidentsEndpoints
{
    public static IEndpointRouteBuilder MapTripIncidentsEndpoints(this IEndpointRouteBuilder app)
    {
        var tripIncidentsGroup = app.MapGroup("/api/v1/trip-incidents").WithTags("Trip Incidents & SLAs");

        tripIncidentsGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripIncidentsDashboardSummary");

        tripIncidentsGroup.MapGet("/incidents", async (
            int? companyId,
            string? status,
            string? severity,
            int? customerId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetIncidentsAsync(status, severity, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripOperationalIncidents");

        tripIncidentsGroup.MapGet("/incidents/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetIncidentByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTripOperationalIncidentById");

        tripIncidentsGroup.MapPost("/incidents", async (
            int? companyId,
            CreateTripOperationalIncidentDto dto,
            IValidator<CreateTripOperationalIncidentDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateIncidentAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/trip-incidents/incidents/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateTripOperationalIncident");

        tripIncidentsGroup.MapPost("/incidents/status", async (
            int? companyId,
            UpdateTripOperationalIncidentStatusDto dto,
            IValidator<UpdateTripOperationalIncidentStatusDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.UpdateIncidentStatusAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateTripIncidentStatus");

        tripIncidentsGroup.MapPost("/incidents/resolve", async (
            int? companyId,
            ResolveTripOperationalIncidentDto dto,
            IValidator<ResolveTripOperationalIncidentDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.ResolveIncidentAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ResolveTripOperationalIncident");

        tripIncidentsGroup.MapPost("/incidents/{id:int}/calculate-penalty", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.CalculateIncidentPenaltyAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CalculateTripIncidentPenalty");

        tripIncidentsGroup.MapGet("/notifications", async (
            int? companyId,
            int? incidentId,
            int? customerId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetCustomerNotificationsAsync(incidentId, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCustomerIncidentNotifications");

        tripIncidentsGroup.MapPost("/notifications", async (
            int? companyId,
            CreateCustomerIncidentNotificationDto dto,
            IValidator<CreateCustomerIncidentNotificationDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.SendCustomerNotificationAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/trip-incidents/notifications/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateCustomerIncidentNotification");

        tripIncidentsGroup.MapPost("/notifications/acknowledge", async (
            int? companyId,
            AcknowledgeCustomerNotificationDto dto,
            IValidator<AcknowledgeCustomerNotificationDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.AcknowledgeCustomerNotificationAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AcknowledgeCustomerIncidentNotification");

        tripIncidentsGroup.MapGet("/slas", async (
            int? companyId,
            int? customerId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetCustomerSlasAsync(customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCustomerIncidentSlas");

        tripIncidentsGroup.MapPost("/slas", async (
            int? companyId,
            CreateCustomerSlaIncidentDto dto,
            IValidator<CreateCustomerSlaIncidentDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateCustomerSlaAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/trip-incidents/slas/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateCustomerIncidentSla");

        tripIncidentsGroup.MapGet("/catalogs/types", async (
            int? companyId,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            var result = await service.GetIncidentTypesCatalogAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripIncidentTypesCatalog");

        tripIncidentsGroup.MapPost("/catalogs/types", async (
            int? companyId,
            CreateTripIncidentTypeCatalogDto dto,
            IValidator<CreateTripIncidentTypeCatalogDto> validator,
            ITenantContext tenantContext,
            ICurrentUserContext userContext,
            ITripOperationalIncidentService service,
            CancellationToken ct) =>
        {
            if (await ApplyAuthorizedTenantAsync(companyId, tenantContext, userContext, ct) is { } err) return err;
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, dto, ct) is { } verr) return verr;
            var result = await service.CreateIncidentTypeCatalogAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/trip-incidents/catalogs/types/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateTripIncidentTypeCatalog");

        MapLegacyIncidentsParity(tripIncidentsGroup);
        MapD01106TrafficIncidentTypesLegacyParity(tripIncidentsGroup);
        MapD01107ClientIncidentTypesLegacyParity(tripIncidentsGroup);

        return app;
    }

    private static async System.Threading.Tasks.Task<IResult?> ApplyAuthorizedTenantAsync(
        int? requestedCompanyId,
        ITenantContext tenantContext,
        ICurrentUserContext userContext,
        CancellationToken ct)
    {
        if (!userContext.IsAuthenticated)
            return Results.Unauthorized();

        var effectiveCompanyId = userContext.CompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
        if (requestedCompanyId.HasValue && requestedCompanyId.Value > 0 && requestedCompanyId.Value != effectiveCompanyId)
        {
            if (!userContext.IsSuperAdmin && !await userContext.HasCompanyAccessAsync(requestedCompanyId.Value, ct))
                return Results.Json(new { error = "User does not have access to the specified company.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden);
            effectiveCompanyId = requestedCompanyId.Value;
        }

        if (effectiveCompanyId <= 0)
            return Results.Json(new { error = "Missing or invalid tenant company context.", errorCode = "AUTH-403" }, statusCode: StatusCodes.Status403Forbidden);

        var actor = !string.IsNullOrWhiteSpace(userContext.Username)
            ? userContext.Username.Trim()
            : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
        tenantContext.SetTenant(effectiveCompanyId, actor);
        return null;
    }
}
