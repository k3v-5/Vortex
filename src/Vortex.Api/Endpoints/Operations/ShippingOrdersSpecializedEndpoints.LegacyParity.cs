using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ShippingOrdersSpecialized;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ShippingOrdersSpecializedEndpoints
{
    public static void MapShippingOrderValidationLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/validate-order", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] ValidateShippingOrderCreationLegacyRequest request,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.ValidateShippingOrderCreationLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SpecializedOrders_ValidateShippingOrderCreationLegacy");

        group.MapGet("/legacy/validations/{customerId:int}", async (
            int customerId,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetShippingOrderValidationStatusLegacyAsync(cid, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("SpecializedOrders_GetShippingOrderValidationStatusLegacy");
    }
}
