using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ServiceDesk.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ServiceDeskEndpoints
{
    private static void MapLegacyTicketsParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/support-tickets", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.ListLegacySupportTicketsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_ListLegacySupportTickets");

        group.MapPost("/legacy/support-tickets", async (
            [FromBody] CreateLegacySupportTicketRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateLegacySupportTicketRequest> validator,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.RequesterUserName, tenantContext);
            var normalized = request with { CompanyId = cid, RequesterUserName = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.CreateLegacySupportTicketAsync(normalized, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_CreateLegacySupportTicket");

        group.MapPost("/legacy/ti-tickets", async (
            [FromBody] CreateLegacyTiTicketRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateLegacyTiTicketRequest> validator,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.RequesterUserName, tenantContext);
            var normalized = request with { CompanyId = cid, RequesterUserName = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var result = await service.CreateLegacyTiTicketAsync(normalized, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).WithName("ServiceDesk_CreateLegacyTiTicket");
    }
}
