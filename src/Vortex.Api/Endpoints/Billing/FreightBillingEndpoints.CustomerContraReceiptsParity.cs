using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Features.FreightBilling.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    private static void MapCustomerContraReceiptsParity(RouteGroupBuilder freightBillingGroup)
    {
        freightBillingGroup.MapGet("/contra-receipts/legacy/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            [FromQuery] int? customerId,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCustomerContraReceiptLegacyAsync(companyId, id, customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightBilling_GetCustomerContraReceiptLegacy");

        freightBillingGroup.MapPost("/contra-receipts/legacy-save", async (
            [FromBody] SaveCustomerContraReceiptLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveCustomerContraReceiptLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_SaveCustomerContraReceiptLegacy");

        freightBillingGroup.MapDelete("/contra-receipts/legacy/links/{linkId:int}", async (
            int linkId,
            [FromQuery] int companyId,
            [FromQuery] string? user,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.UnlinkCustomerContraReceiptInvoiceLegacyAsync(companyId, linkId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_UnlinkCustomerContraReceiptInvoiceLegacy");

        freightBillingGroup.MapDelete("/contra-receipts/legacy/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            [FromQuery] string? user,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteCustomerContraReceiptLegacyAsync(companyId, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_DeleteCustomerContraReceiptLegacy");
    }
}
