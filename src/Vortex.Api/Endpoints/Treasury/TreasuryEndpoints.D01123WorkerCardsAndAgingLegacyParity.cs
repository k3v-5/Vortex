using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapD01123WorkerCardsAndAgingLegacyParity(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapGet("/legacy/worker-cards", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListWorkerCardAssignmentsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01123_ListWorkerCards");

        treasuryAccountsGroup.MapPost("/legacy/worker-cards/assign", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AssignWorkerCardRequest request,
            IValidator<AssignWorkerCardRequest> validator,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.AssignWorkerCardLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01123_AssignWorkerCard");

        treasuryAccountsGroup.MapPost("/legacy/worker-cards/remove", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] RemoveWorkerCardRequest request,
            IValidator<RemoveWorkerCardRequest> validator,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.RemoveWorkerCardLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01123_RemoveWorkerCard");

        treasuryAccountsGroup.MapGet("/legacy/receivables-aging", async (
            [FromQuery] int? companyId,
            [FromQuery] string? filtro,
            [FromQuery] string? riskLevel,
            [FromQuery] DateTime? asOfDateUtc,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.QueryReceivablesAgingLegacyAsync(cid, filtro, riskLevel, asOfDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01123_QueryReceivablesAging");

        treasuryAccountsGroup.MapGet("/legacy/receivables-aging/export", async (
            [FromQuery] int? companyId,
            [FromQuery] string? filtro,
            [FromQuery] string? riskLevel,
            [FromQuery] DateTime? asOfDateUtc,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ExportReceivablesAgingLegacyAsync(cid, filtro, riskLevel, asOfDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01123_ExportReceivablesAging");
    }
}
