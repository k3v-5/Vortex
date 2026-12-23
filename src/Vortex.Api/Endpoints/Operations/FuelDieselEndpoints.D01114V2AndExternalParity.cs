using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    private static void MapD01114V2AndExternalParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/diesel-cost", async (
            [FromQuery] bool? borderPrice,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.GetActiveDieselCostAsync(cid, borderPrice ?? false, ct));
        }).WithName("FuelDiesel_D01114_GetActiveDieselCost");

        group.MapPost("/legacy/v2-vouchers", async (
            [FromBody] SaveFuelVoucherV2LegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.SaveV2Async(request with { CompanyId = cid, ActorUser = ResolveD01114FuelAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("FuelDiesel_D01114_SaveV2");

        group.MapGet("/legacy/v2-vouchers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.GetVoucherByIdAsync(cid, id, ct));
        }).WithName("FuelDiesel_D01114_GetV2");

        group.MapGet("/legacy/v2-vouchers/{id:int}/verify", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.VerifyV2EditableAsync(cid, id, ct));
        }).WithName("FuelDiesel_D01114_VerifyV2");

        group.MapPost("/legacy/v2-vouchers/{id:int}/cancel", async (
            int id,
            [FromQuery] string? reason,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.CancelAsync(new FuelVoucherActionRequest(cid, id, reason, ResolveD01114FuelAct(null, tenantContext)), ct));
        }).WithName("FuelDiesel_D01114_CancelV2");

        group.MapPost("/legacy/v2-vouchers/{id:int}/notify", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.NotifyAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114FuelAct(null, tenantContext)), ct));
        }).WithName("FuelDiesel_D01114_NotifyV2");

        group.MapPost("/legacy/external-vouchers", async (
            [FromBody] SaveExternalFuelVoucherLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.SaveExternalAsync(request with { CompanyId = cid, ActorUser = ResolveD01114FuelAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("FuelDiesel_D01114_SaveExternal");

        group.MapGet("/legacy/external-vouchers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.GetVoucherByIdAsync(cid, id, ct));
        }).WithName("FuelDiesel_D01114_GetExternal");

        group.MapPost("/legacy/external-vouchers/{id:int}/authorize", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.AuthorizeExternalAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114FuelAct(null, tenantContext)), ct));
        }).WithName("FuelDiesel_D01114_AuthorizeExternal");

        group.MapPost("/legacy/external-vouchers/{id:int}/remove-operator-charge", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.RemoveOperatorChargeAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114FuelAct(null, tenantContext)), ct));
        }).WithName("FuelDiesel_D01114_RemoveOperatorChargeExternal");

        group.MapDelete("/legacy/external-vouchers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114FuelCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114FuelResult(await service.DeleteExternalAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114FuelAct(null, tenantContext)), ct));
        }).WithName("FuelDiesel_D01114_DeleteExternal");
    }

    private static int ResolveD01114FuelCompanyId(int b, int? q, int? h, ITenantContext ctx) =>
        b > 0 ? b : (q is > 0 ? q.Value : (h is > 0 ? h.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    private static string ResolveD01114FuelAct(string? u, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(u) ? u.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToD01114FuelResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "VOUCHER_LOCKED" or "ALREADY_AUTHORIZED" or "VOUCHER_INVOICED" or "VOUCHER_SETTLED" or "CONFLICT" => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
