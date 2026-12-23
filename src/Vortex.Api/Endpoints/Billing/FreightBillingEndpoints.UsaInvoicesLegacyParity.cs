using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FreightBilling.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    private static void MapUsaInvoicesLegacyParity(RouteGroupBuilder freightBillingGroup)
    {
        freightBillingGroup.MapGet("/active-invoices/usa/legacy/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUsaFreightInvoiceLegacyAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightBilling_GetUsaInvoiceLegacy");

        freightBillingGroup.MapPost("/active-invoices/usa/legacy", async (
            [FromBody] SaveUsaFreightInvoiceLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveUsaFreightInvoiceLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_SaveUsaInvoiceLegacy");

        freightBillingGroup.MapPost("/active-invoices/usa/legacy/{id:int}/items", async (
            int id,
            [FromBody] AddUsaFreightInvoiceItemLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.AddUsaFreightInvoiceItemLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_AddUsaInvoiceItemLegacy");

        freightBillingGroup.MapPost("/active-invoices/usa/legacy/{id:int}/issue", async (
            int id,
            [FromBody] IssueUsaFreightInvoiceLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.IssueUsaFreightInvoiceLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_IssueUsaInvoiceLegacy");

        freightBillingGroup.MapPost("/active-invoices/usa/legacy/{id:int}/cancel", async (
            int id,
            [FromBody] CancelUsaFreightInvoiceLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelUsaFreightInvoiceLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_CancelUsaInvoiceLegacy");
    }
}
