using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapD01130VendorInvoiceLegacyParity(RouteGroupBuilder group)
    {
        // ==========================================
        // L664: brwAutorizarFacturasProveedor.aspx
        // ==========================================
        group.MapGet("/vendor-invoices/authorizations/search", async (
            [AsParameters] VendorInvoiceSearchFilterDto filter,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchVendorInvoicesForAuthorizationAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_SearchVendorInvoicesForAuthorization")
        .RequireAuthorization();

        group.MapPost("/vendor-invoices/authorizations/batch-authorize", async (
            [FromBody] AuthorizeVendorInvoiceBatchRequest request,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeVendorInvoiceBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_BatchAuthorizeVendorInvoices")
        .RequireAuthorization();
    }
}
