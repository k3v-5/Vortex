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

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TravelExpensesEndpoints
{
    private static void MapAbcViaticosGastosLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/expense-concepts", async (
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            [FromQuery] bool? onlyPettyCash,
            [FromQuery] bool? onlyExpenseRequest,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListExpenseConceptsLegacyAsync(cid, search, onlyPettyCash, onlyExpenseRequest, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01116_ListExpenseConcepts");

        group.MapGet("/legacy/expense-concepts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetExpenseConceptByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01116_GetExpenseConcept");

        group.MapPost("/legacy/expense-concepts", async (
            [FromBody] SaveTravelExpenseConceptLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveTravelExpenseConceptLegacyRequest> validator,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(request.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveExpenseConceptLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01116_SaveExpenseConcept");

        group.MapDelete("/legacy/expense-concepts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.DeleteExpenseConceptLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01116_DeleteExpenseConcept");
    }
}
