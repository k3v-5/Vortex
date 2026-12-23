using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class ThirdPartyCarrierEndpoints
{
    private static void MapFleetOwnersLegacyParity(RouteGroupBuilder carrierGroup)
    {
        carrierGroup.MapGet("/legacy/fleet-owners", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListFleetOwnersLegacyAsync(cid, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ListFleetOwners");

        carrierGroup.MapGet("/legacy/fleet-owners/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetFleetOwnerLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_GetFleetOwnerById");

        carrierGroup.MapPost("/legacy/fleet-owners", async (
            [FromBody] SaveFleetOwnerLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) || request.User == "SYSTEM" ? tenant.CurrentUser : request.User
            };
            var res = await service.SaveFleetOwnerLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_SaveFleetOwner");

        carrierGroup.MapDelete("/legacy/fleet-owners/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteFleetOwnerLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_DeleteFleetOwner");

        carrierGroup.MapDelete("/legacy/fleet-owners/{id:int}/logo", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IThirdPartyCarrierService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = ResolveOwnerCompanyId(companyId, companyIdHeader, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ClearOwnerLogoAsync(cid, id, tenant.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(new { cleared = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ThirdPartyCarriers_Legacy_ClearFleetOwnerLogo");

        MapFleetOwnersSubSectionsParity(carrierGroup);
    }

    private static int ResolveOwnerCompanyId(int? companyId, int? companyIdHeader, ITenantContext tenant) =>
        companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
}
