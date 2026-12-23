using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class CarHaulerEndpoints
{
    public static RouteGroupBuilder MapCarHaulerBitacoraDamageParity(this RouteGroupBuilder group)
    {
        group.MapPost("/bitacora-damages", async (
            [FromBody] AddBitacoraVinDamagesRequest request,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var result = await service.AddBitacoraVinDamagesAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_AddBitacoraDamages");

        group.MapGet("/bitacora-damages", async (
            [FromQuery] int bitacoraId,
            [FromQuery] string? vin,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.GetBitacoraVinDamagesAsync(bitacoraId, vin, cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_GetBitacoraDamages");

        group.MapDelete("/bitacora-damages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.DeleteBitacoraVinDamageAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_DeleteBitacoraDamage");

        group.MapDelete("/bitacora-damages/attachments/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.DeleteBitacoraVinDamageAttachmentAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CarHauler_DeleteBitacoraDamageAttachment");

        group.MapGet("/bitacora-damages/origins", async (
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var origins = await service.GetBitacoraVinDamageOriginsAsync(ct);
            return Results.Ok(origins);
        }).WithName("CarHauler_GetBitacoraDamageOrigins");

        group.MapGet("/bitacora-damages/pick", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.PickBitacoraVinDamagesAsync(filter, cid, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("CarHauler_PickBitacoraDamages");

        return group;
    }
}
