using System;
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

public static partial class FuelAndDieselEndpoints
{
    private static void MapD01114ValeDieselParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/lookups", async (
            [FromQuery] DateTime? referenceDateUtc,
            [FromQuery] string? fuelType,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.GetLookupsAsync(cid, referenceDateUtc, fuelType, ct));
        }).WithName("FuelAndDiesel_D01114_GetLookups");

        group.MapGet("/legacy/vouchers", async (
            [FromQuery] string? mode,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.ListVouchersAsync(cid, mode, search, ct));
        }).WithName("FuelAndDiesel_D01114_ListVouchers");

        group.MapGet("/legacy/vouchers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.GetVoucherByIdAsync(cid, id, ct));
        }).WithName("FuelAndDiesel_D01114_GetVoucherById");

        group.MapPost("/legacy/vouchers", async (
            [FromBody] SaveFuelVoucherLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.SaveCompleteOrSimpleAsync(request with { CompanyId = cid, ActorUser = ResolveD01114Act(request.ActorUser, tenantContext) }, ct));
        }).WithName("FuelAndDiesel_D01114_SaveVoucher");

        group.MapPost("/legacy/vouchers/{id:int}/cancel", async (
            int id,
            [FromQuery] string? reason,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.CancelAsync(new FuelVoucherActionRequest(cid, id, reason, ResolveD01114Act(null, tenantContext)), ct));
        }).WithName("FuelAndDiesel_D01114_CancelVoucher");

        group.MapPost("/legacy/vouchers/{id:int}/remove-operator-charge", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.RemoveOperatorChargeAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114Act(null, tenantContext)), ct));
        }).WithName("FuelAndDiesel_D01114_RemoveOperatorCharge");

        group.MapPost("/legacy/vouchers/{id:int}/retransmit", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.RetransmitAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114Act(null, tenantContext)), ct));
        }).WithName("FuelAndDiesel_D01114_Retransmit");

        group.MapPost("/legacy/vouchers/{id:int}/notify", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114CompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114Result(await service.NotifyAsync(new FuelVoucherActionRequest(cid, id, null, ResolveD01114Act(null, tenantContext)), ct));
        }).WithName("FuelAndDiesel_D01114_Notify");
    }

    private static int ResolveD01114CompanyId(int b, int? q, int? h, ITenantContext ctx) =>
        b > 0 ? b : (q is > 0 ? q.Value : (h is > 0 ? h.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    private static string ResolveD01114Act(string? u, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(u) ? u.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToD01114Result<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "VOUCHER_LOCKED" or "ALREADY_AUTHORIZED" or "CONFLICT" => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
