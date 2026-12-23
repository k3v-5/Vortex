using System;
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

public static class TripAdvanceEndpointsAnticiposComplementosAutorizaUsuarioLegacyParity
{
    public static void MapAnticiposComplementosAutorizaUsuarioLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/user-expenses-authorization/concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListTravelExpenseConceptsForUserAuthLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01118_ListUserExpenseConcepts");

        group.MapGet("/legacy/user-expenses-authorization", async (
            [FromQuery] int? companyId,
            [FromQuery] string? expenseConcept,
            [FromQuery] string? statusFilter,
            [FromQuery] string? tripBitacoraFolio,
            [FromQuery] string? operatorSearch,
            [FromQuery] string? unitCode,
            [FromQuery] DateTime? fromDateUtc,
            [FromQuery] DateTime? toDateUtc,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var filter = new UserTrafficExpenseAuthorizationFilterLegacyDto(
                cid, expenseConcept, statusFilter, tripBitacoraFolio, operatorSearch, unitCode, fromDateUtc, toDateUtc, actor);
            var res = await service.GetUserTrafficExpensesForAuthorizationLegacyAsync(filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01118_ListUserTrafficExpenses");

        group.MapPost("/legacy/user-expenses-authorization/generate", async (
            [FromBody] GenerateUserTrafficExpenseAuthorizationLegacyRequest request,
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
            var res = await service.GenerateUserTrafficExpensesAuthorizationLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01118_GenerateUserTrafficExpensesAuthorization");
    }
}
