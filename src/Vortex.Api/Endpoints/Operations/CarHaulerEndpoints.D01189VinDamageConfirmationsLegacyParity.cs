using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class CarHaulerEndpoints
{
    private static void MapD01189VinDamageConfirmationsLegacyParity(RouteGroupBuilder carHaulerGroup)
    {
        carHaulerGroup.MapGet("/legacy/vin-damages", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            int? bitacoraId,
            int? dispatchOrderId,
            string? vin,
            string? search,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryVinDamagesLegacyAsync(cid, bitacoraId, dispatchOrderId, vin, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CarHauler_D01189QueryVinDamagesLegacy");

        carHaulerGroup.MapPost("/legacy/vin-damages/confirm-no-damage", async (
            [FromBody] ConfirmVinNoDamageLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ConfirmVinNoDamageLegacyRequest> validator,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var res = await service.ConfirmVinNoDamageLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CarHauler_D01189ConfirmNoDamageLegacy");

        carHaulerGroup.MapDelete("/legacy/vin-damages/{damageId:int}/confirm-no-damage", async (
            int damageId,
            string? confirmationType,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICarHaulerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.DeleteVinNoDamageConfirmationLegacyAsync(cid, damageId, confirmationType ?? string.Empty, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CarHauler_D01189DeleteNoDamageLegacy");
    }
}
