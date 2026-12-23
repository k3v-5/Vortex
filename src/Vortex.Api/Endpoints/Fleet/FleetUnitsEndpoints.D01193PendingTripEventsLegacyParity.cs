using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01193PendingTripEventsLegacyParity(RouteGroupBuilder group)
    {
        // L1041 brwReporteBitacorasSinLlegadaReal.aspx & L1042 brwReporteBitacorasSinSalidaReal.aspx
        group.MapGet("/legacy/trip-logs-pending-events", async (
            [FromQuery] string? missingEventType,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? tripId,
            [FromQuery] string? bitacoraFolio,
            [FromQuery] string? unitNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? corridorName,
            [FromQuery] string? movementType,
            [FromQuery] bool? carrierOwnedOnly,
            [FromQuery] string? containerNumber,
            [FromQuery] string? cartaPorteFolio,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTripLogsPendingRealEventLegacyAsync(
                resolvedCompanyId,
                missingEventType ?? "LLEGADA",
                startDateUtc,
                endDateUtc,
                tripId,
                bitacoraFolio,
                unitNumber,
                operatorName,
                corridorName,
                movementType,
                carrierOwnedOnly,
                containerNumber,
                cartaPorteFolio,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FleetUnits_TripLogsPendingRealEventsD01193");

        group.MapPost("/legacy/trip-logs-pending-events/record-timestamp", async (
            [FromBody] RecordTripLogRealTimestampLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<RecordTripLogRealTimestampLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var res = await service.RecordTripLogRealTimestampLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FleetUnits_RecordTripLogRealTimestampD01193");

        group.MapPost("/legacy/trip-logs-pending-events/stage/{stageType}", async (
            string stageType,
            [FromBody] UpdateTripLogStageFlagLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.UpdateTripLogStageFlagLegacyAsync(normalized, stageType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FleetUnits_UpdateTripLogPendingStageD01193");
    }
}
