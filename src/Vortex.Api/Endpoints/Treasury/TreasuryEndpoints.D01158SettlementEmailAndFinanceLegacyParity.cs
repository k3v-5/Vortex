using System;
using System.Linq;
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
    private static void MapSubLotD01158SettlementEmailAndFinanceLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/settlement-receipt-emails", async (
            [FromQuery] int companyId,
            [FromQuery] string? workerName,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? settlementId,
            [FromQuery] string? folio,
            [FromQuery] bool? emailSent,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.ListSettlementReceiptEmailQueueLegacyAsync(
                companyId, workerName, startDateUtc, endDateUtc, settlementId, folio, emailSent, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_ListSettlementReceiptEmailQueueLegacy");

        group.MapPost("/settlement-receipt-emails", async (
            [FromBody] UpsertSettlementReceiptEmailLegacyRequest request,
            IValidator<UpsertSettlementReceiptEmailLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertSettlementReceiptEmailLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertSettlementReceiptEmailLegacy");

        group.MapPost("/settlement-receipt-emails/send", async (
            [FromBody] SendSettlementReceiptsEmailLegacyRequest request,
            IValidator<SendSettlementReceiptsEmailLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SendSettlementReceiptsEmailLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { sentCount = result.Value }) : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
        }).RequireAuthorization().WithName("Treasury_SendSettlementReceiptsEmailLegacy");

        group.MapGet("/cost-center-specifications", async (
            [FromQuery] int companyId,
            [FromQuery] string? costCenterCode,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryCostCenterSpecificationsLegacyAsync(companyId, costCenterCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_QueryCostCenterSpecificationsLegacy");

        group.MapPost("/cost-center-specifications", async (
            [FromBody] UpsertCostCenterSpecificationLegacyRequest request,
            IValidator<UpsertCostCenterSpecificationLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertCostCenterSpecificationLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertCostCenterSpecificationLegacy");

        group.MapGet("/income-statement-report", async (
            [FromQuery] int companyId,
            [FromQuery] int reportConfigId,
            [FromQuery] int periodYear,
            [FromQuery] int periodMonth,
            [FromQuery] int? costCenterId,
            [FromQuery] bool? compareAgainstBudget,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryIncomeStatementReportLegacyAsync(
                companyId, reportConfigId, periodYear, periodMonth, costCenterId, compareAgainstBudget ?? false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_QueryIncomeStatementReportLegacy");

        group.MapPost("/income-statement-report", async (
            [FromBody] UpsertIncomeStatementLineLegacyRequest request,
            IValidator<UpsertIncomeStatementLineLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertIncomeStatementLineLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertIncomeStatementLineLegacy");
    }
}
