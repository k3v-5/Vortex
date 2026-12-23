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
    private static void MapWave03TicketsTrackingLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/tickets-tracking-report", async (
            [FromQuery] string? status,
            [FromQuery] string? moduleCategory,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTicketsTrackingWave03Async(cid, status, moduleCategory, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ServiceDesk_TicketsTrackingReportWave03");

        group.MapPost("/legacy/tickets-tracking-report/{ticketId:int}/transition", async (
            int ticketId,
            [FromBody] TransitionTicketWave03Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<TransitionTicketWave03Request> validator,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.TransitionTicketWave03Async(cid, ticketId, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ServiceDesk_TransitionTicketWave03");

        group.MapGet("/legacy/it-tickets-tracking-report", async (
            [FromQuery] string? status,
            [FromQuery] string? engineerSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryItTicketsTrackingWave03Async(cid, status, engineerSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ServiceDesk_ItTicketsTrackingReportWave03");

        group.MapPost("/legacy/it-tickets-tracking-report/auto-close", async (
            [FromQuery] int? daysThreshold,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IServiceDeskService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.AutoCloseItTicketsWave03Async(cid, daysThreshold ?? 3, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ServiceDesk_AutoCloseItTicketsWave03");
    }
}
