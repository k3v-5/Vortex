using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<PricingQuoteRouteAuthorizationQueryResultLegacyDto>> QueryPricingQuoteRouteAuthorizationsLegacyAsync(
        int companyId,
        bool includePending = true,
        bool includeAuthorized = false,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PricingQuoteRouteAuthorizationQueryResultLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var effectiveEnd = (endDateUtc ?? DateTime.UtcNow).Date;
        var effectiveStart = (startDateUtc ?? effectiveEnd.AddDays(-30)).Date;
        if (effectiveStart > effectiveEnd)
            return Result<PricingQuoteRouteAuthorizationQueryResultLegacyDto>.Failure("La fecha de inicio no puede ser mayor a la fecha fin.", "INVALID_DATE_RANGE");

        var query = _dbContext.PricingQuoteRouteAuthorizationLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId
                && x.CreatedAtUtc >= effectiveStart
                && x.CreatedAtUtc < effectiveEnd.AddDays(1));

        if (includePending && !includeAuthorized)
            query = query.Where(x => x.RouteStatus == "PENDIENTE");
        else if (!includePending && includeAuthorized)
            query = query.Where(x => x.RouteStatus == "AUTORIZADA");
        else if (includePending && includeAuthorized)
            query = query.Where(x => x.RouteStatus == "PENDIENTE" || x.RouteStatus == "AUTORIZADA");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.QuoteFolio.ToUpper().Contains(term) ||
                x.CustomerName.ToUpper().Contains(term) ||
                x.OriginName.ToUpper().Contains(term) ||
                x.DestinationName.ToUpper().Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<PricingQuoteRouteAuthorizationQueryResultLegacyDto>.Success(
            new PricingQuoteRouteAuthorizationQueryResultLegacyDto(
                effectiveStart, effectiveEnd, rows.Select(MapRouteAuthDto).ToList()));
    }

    public async Task<Result<PricingQuoteRouteAuthorizationLegacyDto>> SavePricingQuoteRouteAuthorizationLegacyAsync(
        SavePricingQuoteRouteAuthorizationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePricingQuoteRouteAuthorizationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PricingQuoteRouteAuthorizationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        PricingQuoteRouteAuthorizationLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.PricingQuoteRouteAuthorizationLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        if (entity is null)
        {
            entity = new PricingQuoteRouteAuthorizationLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            _dbContext.PricingQuoteRouteAuthorizationLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        decimal profit = Math.Round(request.CustomerSellRate - request.TotalCostExpense, 4);
        decimal marginPct = request.CustomerSellRate > 0 ? Math.Round(profit / request.CustomerSellRate, 4) : 0m;

        entity.QuoteId = request.QuoteId;
        entity.QuoteFolio = request.QuoteFolio.Trim().ToUpperInvariant();
        entity.RouteFolio = request.RouteFolio?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.CustomerName = request.CustomerName.Trim();
        entity.OriginName = request.OriginName.Trim();
        entity.DestinationName = request.DestinationName.Trim();
        entity.TotalCostExpense = request.TotalCostExpense;
        entity.CustomerSellRate = request.CustomerSellRate;
        entity.RatePerKm = request.RatePerKm;
        entity.ProfitAmount = profit;
        entity.ProfitMarginPct = marginPct;
        entity.ContactName = request.ContactName?.Trim() ?? string.Empty;
        entity.ContactEmail = request.ContactEmail?.Trim() ?? string.Empty;
        entity.RouteStatus = string.IsNullOrWhiteSpace(request.RouteStatus) ? "PENDIENTE" : request.RouteStatus.Trim().ToUpperInvariant();

        await _dbContext.SaveChangesAsync(ct);
        return Result<PricingQuoteRouteAuthorizationLegacyDto>.Success(MapRouteAuthDto(entity));
    }

    public async Task<Result<PricingQuoteRouteAuthorizationLegacyDto>> DecidePricingQuoteRouteAuthorizationLegacyAsync(
        DecidePricingQuoteRouteLegacyRequest request,
        CancellationToken ct = default)
    {
        var rec = await _dbContext.PricingQuoteRouteAuthorizationLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.RouteRecordId && x.CompanyId == request.CompanyId, ct);
        if (rec is null)
            return Result<PricingQuoteRouteAuthorizationLegacyDto>.Failure("Ruta de cotización no encontrada.", "NOT_FOUND");

        var action = request.Action?.Trim().ToUpperInvariant() ?? string.Empty;
        if (action is not ("AUTORIZAR" or "RECHAZAR"))
            return Result<PricingQuoteRouteAuthorizationLegacyDto>.Failure("Acción inválida. Use AUTORIZAR o RECHAZAR.", "VALIDATION_ERROR");

        rec.RouteStatus = action == "AUTORIZAR" ? "AUTORIZADA" : "RECHAZADA";
        rec.UpdatedAtUtc = DateTime.UtcNow;
        rec.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<PricingQuoteRouteAuthorizationLegacyDto>.Success(MapRouteAuthDto(rec));
    }

    public async Task<Result<SendPricingQuoteRouteEmailResultLegacyDto>> SendPricingQuoteRouteEmailLegacyAsync(
        SendPricingQuoteRouteEmailLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendPricingQuoteRouteEmailLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SendPricingQuoteRouteEmailResultLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var rec = await _dbContext.PricingQuoteRouteAuthorizationLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.RouteRecordId && x.CompanyId == request.CompanyId, ct);
        if (rec is null)
            return Result<SendPricingQuoteRouteEmailResultLegacyDto>.Failure("Ruta de cotización no encontrada.", "NOT_FOUND");

        var outboundMail = await _dbContext.PricingMailConfigurationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.StatusReg == 1 && x.MailType == "SALIDA")
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct);

        if (outboundMail is null)
            return Result<SendPricingQuoteRouteEmailResultLegacyDto>.Failure("No se tiene configurado un correo", "MAIL_CONFIG_MISSING");

        rec.EmailSentCount += 1;
        rec.LastEmailSentAtUtc = DateTime.UtcNow;
        rec.UpdatedAtUtc = DateTime.UtcNow;
        rec.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<SendPricingQuoteRouteEmailResultLegacyDto>.Success(new SendPricingQuoteRouteEmailResultLegacyDto(
            rec.Id, outboundMail.EmailAddress, request.ToEmail.Trim(), $"COTIZACIÓN {rec.QuoteFolio}", rec.EmailSentCount));
    }

    private static PricingQuoteRouteAuthorizationLegacyDto MapRouteAuthDto(PricingQuoteRouteAuthorizationLegacyRecord x) => new(
        x.Id, x.CompanyId, x.QuoteId, x.QuoteFolio, x.RouteFolio, x.CustomerName, x.OriginName, x.DestinationName,
        x.TotalCostExpense, x.CustomerSellRate, x.RatePerKm, x.ProfitAmount, x.ProfitMarginPct,
        x.ContactName, x.ContactEmail, x.RouteStatus, x.EmailSentCount, x.LastEmailSentAtUtc);
}
