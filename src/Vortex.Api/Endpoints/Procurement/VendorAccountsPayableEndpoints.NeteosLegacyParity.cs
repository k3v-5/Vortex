using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Interfaces;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableEndpoints
{
    private static void MapNeteosLegacyParity(RouteGroupBuilder vendorAccountsPayableGroup)
    {
        vendorAccountsPayableGroup.MapGet("/neteos/legacy/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            IVendorAccountsPayableService service,
            CancellationToken ct) =>
        {
            var result = await service.GetNeteoLegacyByIdAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("VendorAccountsPayable_GetNeteoLegacyById");

        vendorAccountsPayableGroup.MapPost("/neteos/legacy", async (
            [FromBody] SaveCustomerVendorNeteoLegacyRequest request,
            IVendorAccountsPayableService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveNeteoLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorAccountsPayable_SaveNeteoLegacy");

        vendorAccountsPayableGroup.MapDelete("/neteos/legacy/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            [FromQuery] string? user,
            IVendorAccountsPayableService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteNeteoLegacyAsync(companyId, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorAccountsPayable_DeleteNeteoLegacy");
    }
}
