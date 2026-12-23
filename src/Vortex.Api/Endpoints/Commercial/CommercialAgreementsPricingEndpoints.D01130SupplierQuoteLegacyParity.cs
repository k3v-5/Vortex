using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapD01130SupplierQuoteLegacyParityEndpoints(RouteGroupBuilder group)
    {
        // ==========================================
        // L662: brwAutorizarCotizacionesProveedores.aspx
        // ==========================================
        group.MapGet("/supplier-quotes/authorizations/search", async (
            [AsParameters] SupplierQuoteFilterDto filter,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSupplierQuotesForAuthorizationAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Commercial_SearchSupplierQuotesForAuthorization")
        .RequireAuthorization();

        group.MapPost("/supplier-quotes/authorizations/authorize", async (
            [FromBody] AuthorizeSupplierQuoteRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeSupplierQuoteAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Commercial_AuthorizeSupplierQuote")
        .RequireAuthorization();

        group.MapPost("/supplier-quotes/authorizations/deauthorize", async (
            [FromBody] DeauthorizeSupplierQuoteRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.DeauthorizeSupplierQuoteAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Commercial_DeauthorizeSupplierQuote")
        .RequireAuthorization();
    }
}
