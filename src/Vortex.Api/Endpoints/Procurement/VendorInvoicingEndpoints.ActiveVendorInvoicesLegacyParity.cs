using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorInvoicingEndpoints
{
    private static void MapActiveVendorInvoicesLegacyParity(RouteGroupBuilder vendorInvoicingGroup)
    {
        vendorInvoicingGroup.MapGet("/active-invoices/legacy/{id:int}", async (
            int id,
            int companyId,
            IVendorInvoicingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetActiveVendorInvoiceLegacyAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("VendorInvoicing_GetActiveInvoiceLegacy");

        vendorInvoicingGroup.MapPost("/active-invoices/legacy", async (
            [FromBody] SaveActiveVendorInvoiceLegacyRequest request,
            IVendorInvoicingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveActiveVendorInvoiceLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorInvoicing_SaveActiveInvoiceLegacy");

        vendorInvoicingGroup.MapPost("/active-invoices/legacy/{id:int}/local-taxes", async (
            int id,
            [FromBody] AddVendorInvoiceLocalTaxRequest request,
            IVendorInvoicingService service,
            CancellationToken ct) =>
        {
            var result = await service.AddVendorInvoiceLocalTaxLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorInvoicing_AddLocalTaxLegacy");

        vendorInvoicingGroup.MapPost("/active-invoices/legacy/{id:int}/stamp", async (
            int id,
            [FromBody] StampActiveVendorInvoiceLegacyRequest request,
            IVendorInvoicingService service,
            CancellationToken ct) =>
        {
            var result = await service.StampActiveVendorInvoiceLegacyAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorInvoicing_StampActiveInvoiceLegacy");
    }
}
