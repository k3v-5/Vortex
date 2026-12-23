using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static class CartaPorte31EndpointsCargoProductsLegacyParity
{
    public static void MapCartaPorteCargoProductsLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/cargo-products/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListCargoProductsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_ListCargoProductsLegacy");

        group.MapGet("/cargo-products/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetCargoProductByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_GetCargoProductByIdLegacy");

        group.MapPost("/cargo-products/legacy", async (
            [FromBody] SaveCargoProductLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveCargoProductLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_SaveCargoProductLegacy");

        group.MapDelete("/cargo-products/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteCargoProductLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_DeleteCargoProductLegacy");

        group.MapPost("/cargo-products/legacy/tariff-fractions", async (
            [FromBody] AddCargoProductTariffFractionRequest request,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddCargoProductTariffFractionLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_AddCargoProductTariffFractionLegacy");

        group.MapDelete("/cargo-products/legacy/tariff-fractions/{tariffId:int}", async (
            int tariffId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteCargoProductTariffFractionLegacyAsync(cid, tariffId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_DeleteCargoProductTariffFractionLegacy");

        group.MapPost("/cargo-products/legacy/pedimentos", async (
            [FromBody] AddCargoProductPedimentoRequest request,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddCargoProductPedimentoLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_AddCargoProductPedimentoLegacy");

        group.MapDelete("/cargo-products/legacy/pedimentos/{pedimentoId:int}", async (
            int pedimentoId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICartaPorte31Service service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteCargoProductPedimentoLegacyAsync(cid, pedimentoId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CartaPorte_DeleteCargoProductPedimentoLegacy");
    }
}
