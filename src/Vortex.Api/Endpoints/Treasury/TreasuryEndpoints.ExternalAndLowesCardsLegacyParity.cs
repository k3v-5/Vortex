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
    private static void MapExternalAndLowesCardsLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/external-cards/systems", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetExternalCardSystemsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_GetExternalCardSystemsLegacy");

        group.MapPost("/legacy/external-cards/systems", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveExternalCardSystemLegacyRequest req, ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var res = await service.SaveExternalCardSystemLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_SaveExternalCardSystemLegacy");

        group.MapGet("/legacy/external-cards/systems/{systemId:int}/products", async (
            int systemId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetExternalCardProductsLegacyAsync(cid, systemId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_GetExternalCardProductsLegacy");

        group.MapPost("/legacy/external-cards/products", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveExternalCardProductLegacyRequest req, ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var res = await service.SaveExternalCardProductLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_SaveExternalCardProductLegacy");

        group.MapGet("/legacy/external-cards", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetExternalCardsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_GetExternalCardsLegacy");

        group.MapGet("/legacy/external-cards/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetExternalCardByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_GetExternalCardByIdLegacy");

        group.MapPost("/legacy/external-cards", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveExternalCardLegacyRequest req, IValidator<SaveExternalCardLegacyRequest> validator,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveExternalCardLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Treasury_SaveExternalCardLegacy");

        group.MapPost("/legacy/external-cards/{id:int}/assign-worker", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AssignExternalCardWorkerLegacyRequest req, ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, ExternalCardId = id, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var res = await service.AssignExternalCardWorkerLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_AssignExternalCardWorkerLegacy");

        group.MapDelete("/legacy/external-cards/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromQuery] string? reason, ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteExternalCardLegacyAsync(new DeleteExternalCardLegacyRequest(cid, id, reason, EndpointTenantResolver.ResolveActor(null, tenantContext)), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_DeleteExternalCardLegacy");

        group.MapGet("/legacy/lowes-cards", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetLowesCardsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_GetLowesCardsLegacy");

        group.MapGet("/legacy/lowes-cards/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetLowesCardByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_GetLowesCardByIdLegacy");

        group.MapPost("/legacy/lowes-cards", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveLowesCardLegacyRequest req, IValidator<SaveLowesCardLegacyRequest> validator,
            ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveLowesCardLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("Treasury_SaveLowesCardLegacy");

        group.MapPost("/legacy/lowes-cards/{id:int}/assign-worker", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AssignLowesCardWorkerLegacyRequest req, ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, LowesCardId = id, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var res = await service.AssignLowesCardWorkerLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_AssignLowesCardWorkerLegacy");

        group.MapDelete("/legacy/lowes-cards/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromQuery] string? motive, ITenantContext tenantContext, ITreasuryService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteLowesCardLegacyAsync(new DeleteLowesCardLegacyRequest(cid, id, motive, EndpointTenantResolver.ResolveActor(null, tenantContext)), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("Treasury_DeleteLowesCardLegacy");
    }
}
