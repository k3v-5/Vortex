using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class ExtraordinaryExpensesEndpoints
{
    private static void MapD01114ManeuversLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/field-maneuver-vouchers/default-vendor", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.GetDefaultFieldVendorAsync(cid, ct));
        }).WithName("ExtraordinaryExpenses_D01114_DefaultVendor");

        group.MapGet("/legacy/field-maneuver-vouchers/{id:int}/verify", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.VerifyFieldVoucherEditableAsync(cid, id, ct));
        }).WithName("ExtraordinaryExpenses_D01114_VerifyFieldVoucher");

        group.MapPost("/legacy/field-maneuver-vouchers", async (
            [FromBody] SaveFieldManeuverVoucherLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.SaveFieldVoucherAsync(request with { CompanyId = cid, ActorUser = ResolveD01114ManeuverAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("ExtraordinaryExpenses_D01114_SaveFieldVoucher");

        group.MapPost("/legacy/field-maneuver-vouchers/{id:int}/notify", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.NotifyFieldVoucherAsync(cid, id, ResolveD01114ManeuverAct(null, tenantContext), ct));
        }).WithName("ExtraordinaryExpenses_D01114_NotifyFieldVoucher");

        group.MapGet("/legacy/container-maneuver-vouchers", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.ListContainerVouchersAsync(cid, search, ct));
        }).WithName("ExtraordinaryExpenses_D01114_ListContainerVouchers");

        group.MapGet("/legacy/container-maneuver-vouchers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.GetContainerVoucherByIdAsync(cid, id, ct));
        }).WithName("ExtraordinaryExpenses_D01114_GetContainerVoucher");

        group.MapPost("/legacy/container-maneuver-vouchers", async (
            [FromBody] SaveYardContainerManeuverVoucherRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.SaveContainerVoucherAsync(request with { CompanyId = cid, ActorUser = ResolveD01114ManeuverAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("ExtraordinaryExpenses_D01114_SaveContainerVoucher");

        group.MapDelete("/legacy/container-maneuver-vouchers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IManeuverVoucherLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD01114ManeuverCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD01114ManeuverResult(await service.DeleteContainerVoucherAsync(new DeleteYardContainerManeuverVoucherRequest(cid, id, ResolveD01114ManeuverAct(null, tenantContext)), ct));
        }).WithName("ExtraordinaryExpenses_D01114_DeleteContainerVoucher");
    }

    private static int ResolveD01114ManeuverCompanyId(int b, int? q, int? h, ITenantContext ctx) =>
        b > 0 ? b : (q is > 0 ? q.Value : (h is > 0 ? h.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    private static string ResolveD01114ManeuverAct(string? u, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(u) ? u.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToD01114ManeuverResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "MANEUVER_VOUCHER_RECONCILED" or "VOUCHER_LOCKED" or "CONFLICT" => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
