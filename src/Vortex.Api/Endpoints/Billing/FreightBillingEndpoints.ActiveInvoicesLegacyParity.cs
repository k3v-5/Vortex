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
    private static void MapActiveInvoicesLegacyParity(RouteGroupBuilder freightBillingGroup)
    {
        freightBillingGroup.MapGet("/active-invoices/legacy/{id:int}", async (
            int id,
            int companyId,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetActiveFreightInvoiceLegacyAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightBilling_GetActiveInvoiceLegacy");

        freightBillingGroup.MapPost("/active-invoices/legacy", async (
            [FromBody] SaveActiveFreightInvoiceLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveActiveFreightInvoiceLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_SaveActiveInvoiceLegacy");

        freightBillingGroup.MapPost("/active-invoices/legacy/{id:int}/local-taxes", async (
            int id,
            [FromBody] AddFreightInvoiceLocalTaxRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.AddFreightInvoiceLocalTaxLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_AddLocalTaxLegacy");

        freightBillingGroup.MapPost("/active-invoices/legacy/{id:int}/cce-merchandise", async (
            int id,
            [FromBody] AddFreightInvoiceCceMerchandiseRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.AddFreightInvoiceCceMerchandiseLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_AddCceMerchandiseLegacy");

        freightBillingGroup.MapPost("/active-invoices/v2/legacy/{id:int}/annex", async (
            int id,
            [FromBody] SaveFreightInvoiceAnnexRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveFreightInvoiceAnnexLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_SaveAnnexV2Legacy");

        freightBillingGroup.MapGet("/active-invoices/legacy/{id:int}/validate-evidences", async (
            int id,
            int companyId,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateFreightInvoiceDownloadEvidencesLegacyAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_ValidateEvidencesLegacy");

        freightBillingGroup.MapPost("/active-invoices/legacy/{id:int}/stamp", async (
            int id,
            [FromBody] StampActiveFreightInvoiceLegacyRequest request,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.StampActiveFreightInvoiceLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightBilling_StampActiveInvoiceLegacy");
    }
}
