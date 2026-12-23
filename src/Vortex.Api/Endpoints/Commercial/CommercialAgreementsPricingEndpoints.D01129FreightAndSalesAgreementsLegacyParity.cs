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
    private static void MapD01129FreightAndSalesAgreementsLegacyParityEndpoints(RouteGroupBuilder group)
    {
        // ==========================================
        // 5. Commercial Freight Agreements (brwAutorizarConvenios.aspx / L660)
        // ==========================================
        group.MapGet("/freight-agreements/authorizations/search", async (
            [AsParameters] CommercialFreightAgreementSearchRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchCommercialFreightAgreementsAsync(request, ct);
            return Results.Ok(result);
        })
        .WithName("Commercial_SearchFreightAgreementAuthorizations")
        .RequireAuthorization();

        group.MapPost("/freight-agreements/authorizations/authorize", async (
            [FromBody] AuthorizeCommercialFreightAgreementRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeCommercialFreightAgreementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Commercial_AuthorizeFreightAgreement")
        .RequireAuthorization();

        group.MapPost("/freight-agreements/authorizations/batch-authorize", async (
            [FromBody] BatchAuthorizeCommercialFreightAgreementRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.BatchAuthorizeCommercialFreightAgreementsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Commercial_BatchAuthorizeFreightAgreements")
        .RequireAuthorization();

        // ==========================================
        // 6. Sales Agreement Rate Changes (brwAutorizarConvenioVenta.aspx / L661)
        // ==========================================
        group.MapGet("/sales-agreements/rate-changes/search", async (
            [AsParameters] CommercialSalesAgreementRateChangeSearchRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchSalesAgreementRateChangesAsync(request, ct);
            return Results.Ok(result);
        })
        .WithName("Commercial_SearchSalesAgreementRateChanges")
        .RequireAuthorization();

        group.MapPost("/sales-agreements/rate-changes/authorize", async (
            [FromBody] AuthorizeSalesAgreementRateChangeRequest request,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeSalesAgreementRateChangeAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Commercial_AuthorizeSalesAgreementRateChange")
        .RequireAuthorization();
    }
}
