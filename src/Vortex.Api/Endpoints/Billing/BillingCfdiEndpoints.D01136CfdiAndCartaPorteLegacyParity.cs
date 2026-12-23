using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapSubLotD01136CfdiAndCartaPorteLegacyParity(RouteGroupBuilder group)
    {
        // L698: brwCancelacionCFDI_v2.aspx
        group.MapGet("/cancellation/v2", async (
            [FromQuery] int companyId,
            [FromQuery] string? folio,
            [FromQuery] string? series,
            [FromQuery] string? status,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInvoiceCancellationV2ListAsync(companyId, folio, series, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetInvoiceCancellationV2List")
        .RequireAuthorization();

        group.MapPost("/cancellation/v2", async (
            [FromBody] RequestInvoiceCancellationV2LegacyRequest request,
            IValidator<RequestInvoiceCancellationV2LegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RequestInvoiceCancellationV2Async(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_RequestInvoiceCancellationV2")
        .RequireAuthorization();

        group.MapPost("/cancellation/v2/link-substitute", async (
            [FromBody] LinkOrdersToSubstituteInvoiceLegacyRequest request,
            IValidator<LinkOrdersToSubstituteInvoiceLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.LinkOrdersToSubstituteInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_LinkOrdersToSubstituteInvoice")
        .RequireAuthorization();

        group.MapPost("/cancellation/v2/recalculate-amounts", async (
            [FromBody] RecalculateCancellationTripAmountsRequest request,
            IValidator<RecalculateCancellationTripAmountsRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RecalculateCancellationTripAmountsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_RecalculateCancellationTripAmounts")
        .RequireAuthorization();

        // L703: brwCartaPorteCancela.aspx
        group.MapGet("/carta-porte/cancellations", async (
            [FromQuery] int companyId,
            [FromQuery] int? cartaPorteId,
            [FromQuery] string? unitCode,
            [FromQuery] string? status,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCartaPorteCancellationsAsync(companyId, cartaPorteId, unitCode, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetCartaPorteCancellations")
        .RequireAuthorization();

        group.MapPost("/carta-porte/cancellations", async (
            [FromBody] RequestCartaPorteCancellationLegacyRequest request,
            IValidator<RequestCartaPorteCancellationLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RequestCartaPorteCancellationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_RequestCartaPorteCancellation")
        .RequireAuthorization();

        group.MapPost("/carta-porte/cancellations/regenerate-batch", async (
            [FromBody] RegenerateCartaPorteBatchLegacyRequest request,
            IValidator<RegenerateCartaPorteBatchLegacyRequest> validator,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RegenerateCartaPorteBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_RegenerateCartaPorteBatch")
        .RequireAuthorization();
    }
}
