using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class CartaPorte31Endpoints
{
    public static IEndpointRouteBuilder MapCartaPorte31Endpoints(this IEndpointRouteBuilder app)
    {
        var cartaPorte31Group = app.MapGroup("/api/v1/carta-porte").WithTags("CartaPorte31");

        cartaPorte31Group.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_GetSummary");

        cartaPorte31Group.MapGet("/comprobantes", async (int? companyId, string? filter, string? status, ITenantContext tenantContext, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetComprobantesAsync(cid, filter, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_GetComprobantes");

        cartaPorte31Group.MapGet("/comprobantes/{id:int}", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.GetComprobanteByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CartaPorte_GetComprobanteById");

        cartaPorte31Group.MapPost("/comprobantes", async (CreateCartaPorteComprobanteDto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.CreateComprobanteAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/carta-porte/comprobantes/{result.Value.Id}", result.Value)
                : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_CreateComprobante");

        cartaPorte31Group.MapPut("/comprobantes/{id:int}/status", async (int id, UpdateCartaPorteStatusDto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID de la ruta no coincide con el cuerpo del mensaje.");
            var result = await service.UpdateStatusAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_UpdateStatus");

        cartaPorte31Group.MapGet("/comprobantes/{id:int}/locations", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.GetLocationsByComprobanteIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_GetLocations");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/locations", async (int id, AddCartaPorteLocationDto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.CartaPorteComprobanteId) return Results.BadRequest("El ID del comprobante no coincide.");
            var result = await service.CreateLocationAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/carta-porte/locations/{result.Value.Id}", result.Value)
                : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_AddLocation");

        cartaPorte31Group.MapDelete("/locations/{id:int}", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.DeleteLocationAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_RemoveLocation");

        cartaPorte31Group.MapGet("/comprobantes/{id:int}/stretches", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.GetStretchesByComprobanteIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_GetStretches");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/stretches", async (int id, AddCartaPorteStretchDto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.CartaPorteComprobanteId) return Results.BadRequest("El ID del comprobante no coincide.");
            var result = await service.CreateStretchAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/carta-porte/stretches/{result.Value.Id}", result.Value)
                : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_AddStretch");

        cartaPorte31Group.MapDelete("/stretches/{id:int}", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.DeleteStretchAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_RemoveStretch");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/stretches/reorder", async (int id, ReorderCartaPorteStretchesDto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.CartaPorteComprobanteId) return Results.BadRequest("El ID del comprobante no coincide.");
            var result = await service.ReorderStretchesAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_ReorderStretches");

        cartaPorte31Group.MapGet("/comprobantes/{id:int}/goods", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.GetGoodsByComprobanteIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_GetGoods");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/goods", async (int id, AddCartaPorteGoodItemDto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.CartaPorteComprobanteId) return Results.BadRequest("El ID del comprobante no coincide.");
            var result = await service.CreateGoodItemAsync(dto, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/carta-porte/goods/{result.Value.Id}", result.Value)
                : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_AddGoodItem");

        cartaPorte31Group.MapDelete("/goods/{id:int}", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.DeleteGoodItemAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_RemoveGoodItem");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/validate", async (int id, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var result = await service.ValidateForStampingAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_ValidateForStamping");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/stamp", async (int id, StampCartaPorte31Dto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID del comprobante no coincide.");
            var result = await service.StampWithPacAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_StampWithPac");

        cartaPorte31Group.MapPost("/comprobantes/{id:int}/cancel", async (int id, CancelCartaPorte31Dto dto, ICartaPorte31Service service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID del comprobante no coincide.");
            var result = await service.CancelCartaPorteAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_Cancel");

        cartaPorte31Group.MapGet("/cancellation-logs", async (int? companyId, ITenantContext tenantContext, ICartaPorte31Service service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCancellationLogsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CartaPorte_GetCancellationLogs");

        cartaPorte31Group.MapCartaPorteCargoProductsLegacyEndpoints();
        MapWave02CartaPorteStampingLegacyParity(cartaPorte31Group);
        MapWave04ClassicCartaPorteEndpoints(cartaPorte31Group);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
