using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrailerInterchangeEndpoints
{
    private static void MapForeignMovementsLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/foreign-movements", async (
            [FromBody] SaveForeignTrailerMovementDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var req = request with { CompanyId = cid, User = actor };
            var res = await service.SaveForeignTrailerMovementLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_SaveForeignMovementLegacy");

        group.MapGet("/legacy/foreign-movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetForeignTrailerMovementByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("TrailerInterchange_GetForeignMovementByIdLegacy");

        group.MapDelete("/legacy/foreign-movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteForeignTrailerMovementLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_DeleteForeignMovementLegacy");

        group.MapGet("/legacy/foreign-movements/origin-destination", async (
            [FromQuery] int originId,
            [FromQuery] int destinationId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetOriginDestinationDistributionLegacyAsync(cid, originId, destinationId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_GetOriginDestinationDistributionLegacy");

        group.MapPost("/legacy/larmont-movements", async (
            [FromBody] SaveForeignTrailerLarmontMovementDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var req = request with { CompanyId = cid, User = actor };
            var res = await service.SaveForeignTrailerLarmontMovementLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_SaveForeignLarmontMovementLegacy");

        group.MapGet("/legacy/larmont-movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetForeignTrailerLarmontMovementByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("TrailerInterchange_GetForeignLarmontMovementByIdLegacy");

        group.MapDelete("/legacy/larmont-movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteForeignTrailerLarmontMovementLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_DeleteForeignLarmontMovementLegacy");

        group.MapGet("/legacy/larmont-movements/order-trailer-unit/{idBitacora:int}", async (
            int idBitacora,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetOrderTrailerUnitLegacyAsync(cid, idBitacora, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_GetOrderTrailerUnitLegacy");
    }
}
