using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workforce.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class WorkforceEndpointsD01118AutorizarSolicitudBajaLegacyParity
{
    public static void MapWorkforceD01118AutorizarSolicitudBajaLegacyParity(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/termination-requests", async (
            [FromQuery] int? companyId,
            [FromQuery] string? statusFilter,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListWorkerTerminationRequestsLegacyAsync(cid, statusFilter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workforce_D01118_ListTerminationRequests");

        group.MapPost("/legacy/termination-requests/authorize", async (
            [FromBody] BatchWorkerTerminationRequestLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.AuthorizeWorkerTerminationRequestsLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workforce_D01118_AuthorizeTerminationRequests");

        group.MapPost("/legacy/termination-requests/reject", async (
            [FromBody] BatchWorkerTerminationRequestLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.RejectWorkerTerminationRequestsLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workforce_D01118_RejectTerminationRequests");

        group.MapDelete("/legacy/termination-requests/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = new DeleteSingleWorkerTerminationRequestLegacyDto(
                cid,
                id,
                EndpointTenantResolver.ResolveActor(user, tenantContext));
            var res = await service.DeleteWorkerTerminationRequestLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workforce_D01118_DeleteTerminationRequest");
    }
}
