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

namespace Vortex.Api.Endpoints.Operations;

public static partial class ReeferColdChainEndpoints
{
    private static void MapReeferD01115DieselThermosLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/thermo-logs", async (
            [FromQuery] int? companyId,
            [FromQuery] int? assignmentOrderId,
            [FromQuery] string? trailerEconomicNumber,
            [FromQuery] string? status,
            [FromQuery] bool? onlyUnsettled,
            [FromQuery] DateTime? fromDateUtc,
            [FromQuery] DateTime? toDateUtc,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var req = new QueryThermoTripMonitoringLegacyRequest(cid, assignmentOrderId, trailerEconomicNumber, status, onlyUnsettled, fromDateUtc, toDateUtc);
            var res = await service.QueryThermoTripMonitoringLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("ReeferColdChain_D01115_QueryThermoLogs");

        group.MapGet("/legacy/thermo-logs/hours", async (
            [FromQuery] int assignmentOrderId,
            [FromQuery] int? trailerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetDieselThermoHoursLegacyAsync(cid, assignmentOrderId, trailerId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: false);
        }).WithName("ReeferColdChain_D01115_GetThermoHours");

        group.MapPost("/legacy/thermo-logs/hours", async (
            [FromBody] SaveDieselThermoHoursLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveDieselThermoHoursLegacyRequest> validator,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveDieselThermoHoursLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("ReeferColdChain_D01115_SaveThermoHours");

        group.MapPost("/legacy/thermo-logs/milestone", async (
            [FromBody] UpdateThermoTripMilestoneLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdateThermoTripMilestoneLegacyRequest> validator,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.UpdateThermoTripMilestoneLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("ReeferColdChain_D01115_UpdateThermoMilestone");

        group.MapPost("/legacy/thermo-logs/settle", async (
            [FromBody] SettleDieselThermoLogsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SettleDieselThermoLogsLegacyRequest> validator,
            IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SettleDieselThermoLogsLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("ReeferColdChain_D01115_SettleThermoLogs");
    }
}
