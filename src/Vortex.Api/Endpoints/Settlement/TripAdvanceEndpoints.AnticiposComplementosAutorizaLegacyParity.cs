using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static class TripAdvanceEndpointsAnticiposComplementosAutorizaLegacyParity
{
    public static void MapAnticiposComplementosAutorizaLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/traffic-expenses-authorization", async (
            [FromQuery] int? companyId,
            [FromQuery] string? tripBitacoraFolio,
            [FromQuery] string? operatorSearch,
            [FromQuery] string? createdByUser,
            [FromQuery] string? unitCode,
            [FromQuery] string? statusFilter,
            [FromQuery] string? coordinatorSearch,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var filter = new TrafficExpenseAuthorizationFilterLegacyDto(
                cid, tripBitacoraFolio, operatorSearch, createdByUser, unitCode, statusFilter, coordinatorSearch);
            var res = await service.GetTrafficExpensesForAuthorizationLegacyAsync(filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01117_ListTrafficExpensesAuthorization");

        group.MapPost("/legacy/traffic-expenses-authorization/authorize", async (
            [FromBody] AuthorizeOrCancelTrafficExpensesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.AuthorizeTrafficExpensesLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01117_AuthorizeTrafficExpenses");

        group.MapPost("/legacy/traffic-expenses-authorization/cancel", async (
            [FromBody] AuthorizeOrCancelTrafficExpensesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.CancelTrafficExpensesAuthorizationLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01117_CancelTrafficExpensesAuthorization");
    }
}
