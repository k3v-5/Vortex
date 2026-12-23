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
    private static void MapAbcViaticosLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/reasons", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListReasonsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_ListReasons");

        group.MapPost("/legacy/reasons", async (
            [FromBody] SaveTravelExpenseReasonLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var res = await service.SaveReasonLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_SaveReason");

        group.MapGet("/legacy/requests/{advanceId:int}", async (
            int advanceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetLegacyRequestByIdAsync(cid, advanceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: false);
        }).WithName("TravelExpenses_D01115_GetLegacyRequest");

        group.MapPost("/legacy/requests", async (
            [FromBody] SaveTravelExpenseLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SaveTravelExpenseLegacyRequest> validator,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SaveLegacyRequestAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_SaveLegacyRequest");

        group.MapDelete("/legacy/requests/{advanceId:int}", async (
            int advanceId,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeleteLegacyRequestAsync(cid, advanceId, EndpointTenantResolver.ResolveActor(actorUser, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_DeleteLegacyRequest");

        group.MapPost("/legacy/requests/{advanceId:int}/send-to-review", async (
            int advanceId,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.SendLegacyRequestToReviewAsync(cid, advanceId, EndpointTenantResolver.ResolveActor(actorUser, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_SendToReview");

        group.MapGet("/legacy/requests/{advanceId:int}/companions", async (
            int advanceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListCompanionsLegacyAsync(cid, advanceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_ListCompanions");

        group.MapPost("/legacy/requests/companions", async (
            [FromBody] AddTravelExpenseCompanionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with { CompanyId = cid, ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext) };
            var res = await service.AddCompanionLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_AddCompanion");

        group.MapDelete("/legacy/requests/{advanceId:int}/companions/{companionEmployeeId:int}", async (
            int advanceId,
            int companionEmployeeId,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeleteCompanionLegacyAsync(cid, advanceId, companionEmployeeId, EndpointTenantResolver.ResolveActor(actorUser, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TravelExpenses_D01115_DeleteCompanion");
    }
}
