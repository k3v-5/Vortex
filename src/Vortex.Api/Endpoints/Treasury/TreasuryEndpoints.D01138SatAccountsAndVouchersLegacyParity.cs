using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapSubLotD01138SatAccountsAndVouchersLegacyParity(RouteGroupBuilder group)
    {
        // L710: brwcatalogocuentassat.aspx
        group.MapGet("/sat-accounts", async (
            [FromQuery] int companyId,
            [FromQuery] string? filter,
            [FromQuery] string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSatAccountCatalogAsync(companyId, filter, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetSatAccountCatalog")
        .RequireAuthorization();

        group.MapPost("/sat-accounts", async (
            [FromBody] SaveSatAccountCatalogLegacyRequest request,
            IValidator<SaveSatAccountCatalogLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveSatAccountCatalogAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SaveSatAccountCatalog")
        .RequireAuthorization();

        // L711: brwCatalogoPolizasExistentes.aspx
        group.MapGet("/existing-vouchers", async (
            [FromQuery] int companyId,
            [FromQuery] string? journalNumber,
            [FromQuery] string? voucherType,
            [FromQuery] string? periodLabel,
            [FromQuery] string? sourceModule,
            [FromQuery] string? conciliationStatus,
            [FromQuery] string? clientName,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetExistingJournalVouchersAsync(
                companyId, journalNumber, voucherType, periodLabel, sourceModule, conciliationStatus, clientName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetExistingJournalVouchers")
        .RequireAuthorization();

        group.MapGet("/existing-vouchers/{headerVoucherId:int}/details", async (
            int headerVoucherId,
            [FromQuery] int companyId,
            [FromQuery] string? voucherType,
            [FromQuery] string? periodLabel,
            [FromQuery] string? detailStatus,
            [FromQuery] int? entryNumber,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetExistingJournalVoucherDetailsAsync(
                companyId, headerVoucherId, voucherType, periodLabel, detailStatus, entryNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetExistingJournalVoucherDetails")
        .RequireAuthorization();

        group.MapPost("/existing-vouchers/conciliate", async (
            [FromBody] ConciliateExistingJournalVoucherLegacyRequest request,
            IValidator<ConciliateExistingJournalVoucherLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ConciliateExistingJournalVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_ConciliateExistingJournalVoucher")
        .RequireAuthorization();

        group.MapPost("/existing-vouchers/details/conciliate", async (
            [FromBody] ConciliateExistingVoucherDetailLegacyRequest request,
            IValidator<ConciliateExistingVoucherDetailLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ConciliateExistingVoucherDetailAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_ConciliateExistingVoucherDetail")
        .RequireAuthorization();

        group.MapGet("/existing-vouchers/cfdi-documents", async (
            [FromQuery] int companyId,
            [FromQuery] string? issuerRfc,
            [FromQuery] DateTime? documentDate,
            [FromQuery] string? businessName,
            [FromQuery] decimal? totalAmount,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchExistingVoucherCfdiDocumentsAsync(
                companyId, issuerRfc, documentDate, businessName, totalAmount, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SearchExistingVoucherCfdiDocuments")
        .RequireAuthorization();

        group.MapPost("/existing-vouchers/details/attach-cfdi", async (
            [FromBody] AttachCfdiToExistingVoucherDetailLegacyRequest request,
            IValidator<AttachCfdiToExistingVoucherDetailLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.AttachCfdiToExistingVoucherDetailAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_AttachCfdiToExistingVoucherDetail")
        .RequireAuthorization();

        group.MapPost("/existing-vouchers/details/remove-cfdi", async (
            [FromBody] RemoveCfdiFromExistingVoucherDetailLegacyRequest request,
            IValidator<RemoveCfdiFromExistingVoucherDetailLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RemoveCfdiFromExistingVoucherDetailAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_RemoveCfdiFromExistingVoucherDetail")
        .RequireAuthorization();
    }
}
