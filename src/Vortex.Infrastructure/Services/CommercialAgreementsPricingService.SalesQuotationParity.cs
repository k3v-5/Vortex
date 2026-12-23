using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<SalesQuotationLegacyDto>>> ListSalesQuotationsLegacyAsync(
        int companyId, CancellationToken cancellationToken = default)
    {
        var profiles = await _dbContext.FreightSalesQuotationProfiles
            .AsNoTracking()
            .Include(p => p.FreightPricingQuote)
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.FreightPricingQuoteId)
            .ToListAsync(cancellationToken);

        return Result<List<SalesQuotationLegacyDto>>.Success(
            profiles.Where(p => p.FreightPricingQuote != null && !p.FreightPricingQuote.IsDeleted)
                .Select(p => MapToSalesQuotationDto(p.FreightPricingQuote!, p, string.Empty))
                .ToList());
    }

    public async Task<Result<SalesQuotationLegacyDto>> GetSalesQuotationLegacyAsync(
        int companyId, int quoteId, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.FreightSalesQuotationProfiles
            .AsNoTracking()
            .Include(p => p.FreightPricingQuote)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == quoteId && !p.IsDeleted, cancellationToken);

        if (profile?.FreightPricingQuote == null || profile.FreightPricingQuote.IsDeleted)
        {
            return Result<SalesQuotationLegacyDto>.Failure("Ocurrio un error. Favor de contactar a Soporte.");
        }

        return Result<SalesQuotationLegacyDto>.Success(
            MapToSalesQuotationDto(profile.FreightPricingQuote, profile, string.Empty));
    }

    public async Task<Result<SalesQuotationLegacyDto>> SaveSalesQuotationLegacyAsync(
        int companyId, SaveSalesQuotationLegacyRequest request, string user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Clave))
            return Result<SalesQuotationLegacyDto>.Failure("Clave es requerido");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<SalesQuotationLegacyDto>.Failure("Nombre es requerido");
        if (!TryParseQuotationDate(request.FechaAlta, out var quoteDate))
            return Result<SalesQuotationLegacyDto>.Failure("Fecha de Alta es requerido");
        if (!TryParseQuotationDate(request.FechaVigencia, out var expirationDate))
            return Result<SalesQuotationLegacyDto>.Failure("Vigencia Hasta es requerido");
        if (request.IdCliente <= 0)
            return Result<SalesQuotationLegacyDto>.Failure("Cliente es requerido");

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");
        var currency = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        var validityDays = Math.Max(1, (int)(expirationDate.Date - quoteDate.Date).TotalDays);

        FreightPricingQuote? quote;
        FreightSalesQuotationProfile? profile;

        if (request.Id > 0)
        {
            profile = await _dbContext.FreightSalesQuotationProfiles
                .Include(p => p.FreightPricingQuote)
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == request.Id && !p.IsDeleted, cancellationToken);

            if (profile?.FreightPricingQuote == null)
                return Result<SalesQuotationLegacyDto>.Failure("No se guardo el registro. Favor de revisar.");

            quote = profile.FreightPricingQuote;
        }
        else
        {
            quote = new FreightPricingQuote
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.FreightPricingQuotes.Add(quote);
            await _dbContext.SaveChangesAsync(cancellationToken);

            profile = new FreightSalesQuotationProfile
            {
                CompanyId = companyId,
                FreightPricingQuoteId = quote.Id,
                FreightPricingQuote = quote,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.FreightSalesQuotationProfiles.Add(profile);
        }

        ApplySalesQuotationValues(quote, profile, request, quoteDate, expirationDate, validityDays, currency, actor);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SalesQuotationLegacyDto>.Success(MapToSalesQuotationDto(quote, profile, "Registro Guardado."));
    }

    public async Task<Result<string>> DeleteSalesQuotationLegacyAsync(
        int companyId, int quoteId, string user, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.FreightSalesQuotationProfiles
            .Include(p => p.FreightPricingQuote)
            .Include(p => p.Amounts)
            .Include(p => p.Routes)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == quoteId && !p.IsDeleted, cancellationToken);

        if (profile?.FreightPricingQuote == null)
            return Result<string>.Failure("Ocurrio un error, favor de contactar a Soporte.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        profile.IsDeleted = true;
        profile.DeletedAtUtc = now;
        profile.DeletedBy = actor;
        profile.Status = "BAJA";

        profile.FreightPricingQuote.IsDeleted = true;
        profile.FreightPricingQuote.DeletedAtUtc = now;
        profile.FreightPricingQuote.DeletedBy = actor;
        profile.FreightPricingQuote.Status = "BAJA";

        foreach (var amt in profile.Amounts.Where(a => !a.IsDeleted))
        {
            amt.IsDeleted = true;
            amt.DeletedAtUtc = now;
            amt.DeletedBy = actor;
            amt.Status = "BAJA";
        }

        foreach (var route in profile.Routes.Where(r => !r.IsDeleted))
        {
            route.IsDeleted = true;
            route.DeletedAtUtc = now;
            route.DeletedBy = actor;
            route.Status = "BAJA";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro eliminado.");
    }

    public async Task<Result<SalesQuotationLegacyDto>> AuthorizeSalesQuotationLegacyAsync(
        int companyId, AuthorizeSalesQuotationLegacyRequest request, string user, CancellationToken cancellationToken = default)
    {
        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        if (!await CanUserAuthorizeSalesQuotationAsync(companyId, request.UserId, actor, cancellationToken))
        {
            return Result<SalesQuotationLegacyDto>.Failure(
                "No cuenta con el permiso para autorizar cotizaciones. Favor de revisar.");
        }

        var profile = await _dbContext.FreightSalesQuotationProfiles
            .Include(p => p.FreightPricingQuote)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == request.IdCotizacion && !p.IsDeleted, cancellationToken);

        if (profile?.FreightPricingQuote == null)
            return Result<SalesQuotationLegacyDto>.Failure("No se guardó la autorización. Favor de revisar.");

        var now = DateTime.UtcNow;
        profile.IsAuthorized = true;
        profile.AuthorizedBy = actor;
        profile.AuthorizedAtUtc = now;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = now;

        profile.FreightPricingQuote.ApprovedBy = actor;
        profile.FreightPricingQuote.ApprovedAtUtc = now;
        profile.FreightPricingQuote.UpdatedBy = actor;
        profile.FreightPricingQuote.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<SalesQuotationLegacyDto>.Success(
            MapToSalesQuotationDto(profile.FreightPricingQuote, profile, "Autorización guardada."));
    }

    public async Task<Result<ConvertSalesQuotationToAgreementResultDto>> ConvertSalesQuotationToAgreementLegacyAsync(
        int companyId, int quoteId, string user, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.FreightSalesQuotationProfiles
            .Include(p => p.FreightPricingQuote)
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == quoteId && !p.IsDeleted, cancellationToken);

        if (profile?.FreightPricingQuote == null)
            return Result<ConvertSalesQuotationToAgreementResultDto>.Failure("No se encontró la cotización.");

        var requiresAuth = await _tenantPolicyProvider.IsRuleActiveAsync(
            companyId, "AUTORIZA_COTIZACIONES_VENTA", cancellationToken);
        if (requiresAuth && !profile.IsAuthorized)
        {
            return Result<ConvertSalesQuotationToAgreementResultDto>.Failure(
                "No tiene la autorización para convertir a Convenio. Revise.");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var quote = profile.FreightPricingQuote;
        var agreement = new CommercialFreightAgreement
        {
            CompanyId = companyId,
            CustomerId = quote.CustomerId ?? 0,
            AgreementFolio = $"{quote.QuoteFolio}-CONV",
            AgreementName = quote.CargoDescription,
            AgreementType = "CONVENIO_DESDE_COTIZACION",
            StartDateUtc = quote.QuoteDateUtc,
            EndDateUtc = quote.ExpirationDateUtc,
            Status = "ACTIVO",
            Currency = quote.Currency,
            MinimumMonthlyBillingAmount = quote.TotalAmount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.CommercialFreightAgreements.Add(agreement);
        await _dbContext.SaveChangesAsync(cancellationToken);

        profile.ConvertedAgreementId = agreement.Id;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        profile.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ConvertSalesQuotationToAgreementResultDto>.Success(
            new ConvertSalesQuotationToAgreementResultDto(
                agreement.Id, quote.Id, agreement.AgreementFolio, "Cotización convertida a convenio."));
    }

    private async Task<bool> CanUserAuthorizeSalesQuotationAsync(
        int companyId, int? userId, string actor, CancellationToken ct)
    {
        var userSpecificKey = $"PERMITIR_AUTORIZA_COTIZACIONES_VENTA:{actor}";
        if (await _tenantPolicyProvider.IsRuleActiveAsync(companyId, userSpecificKey, ct))
            return true;

        var globalRuleVal = await _tenantPolicyProvider.GetRuleValueAsync(
            companyId, "PERMITIR_AUTORIZA_COTIZACIONES_VENTA", ct);
        if (!string.IsNullOrWhiteSpace(globalRuleVal))
        {
            var tokens = globalRuleVal.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tokens.Any(t => t.Equals("*", StringComparison.Ordinal) ||
                                t.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                                t.Equals("1", StringComparison.Ordinal) ||
                                t.Equals(actor, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        if (userId.HasValue && userId.Value > 0)
        {
            var overrides = await _dbContext.UserPermissionOverrides
                .AsNoTracking()
                .Where(o => o.UserId == userId.Value && !o.IsDeleted &&
                            (o.CompanyId == null || o.CompanyId == companyId) &&
                            o.Permission == "PERMITIR_AUTORIZA_COTIZACIONES_VENTA")
                .ToListAsync(ct);

            if (overrides.Any(o => !o.IsGranted))
                return false;
            if (overrides.Any(o => o.IsGranted))
                return true;
        }

        return false;
    }

    private static void ApplySalesQuotationValues(
        FreightPricingQuote quote, FreightSalesQuotationProfile profile, SaveSalesQuotationLegacyRequest request,
        DateTime quoteDate, DateTime expirationDate, int validityDays, string currency, string actor)
    {
        quote.CustomerId = request.IdCliente;
        quote.CustomerName = request.Cliente?.Trim() ?? string.Empty;
        quote.QuoteFolio = request.Clave!.Trim();
        quote.CargoDescription = request.Nombre!.Trim();
        quote.QuoteDateUtc = quoteDate;
        quote.ExpirationDateUtc = expirationDate;
        quote.ValidityDays = validityDays;
        quote.OriginAddress = request.Origen?.Trim() ?? string.Empty;
        quote.DestinationAddress = request.Destino?.Trim() ?? string.Empty;
        quote.SubtotalAmount = request.Subtotal;
        quote.VatAmount = request.Iva;
        quote.TotalAmount = request.Total;
        quote.Currency = currency;
        quote.UpdatedBy = actor;
        quote.UpdatedAtUtc = DateTime.UtcNow;

        profile.BusinessUnitCode = request.IdUnidadDeNegocio?.Trim() ?? string.Empty;
        profile.Alias = request.Alias?.Trim() ?? string.Empty;
        profile.State = request.Estado?.Trim() ?? string.Empty;
        profile.Municipality = request.Municipio?.Trim() ?? string.Empty;
        profile.OriginId = request.IdOrigen;
        profile.OriginName = request.Origen?.Trim() ?? string.Empty;
        profile.DestinationId = request.IdDestino;
        profile.DestinationName = request.Destino?.Trim() ?? string.Empty;
        profile.WithholdingTaxAmount = request.IvaRet;
        profile.DiscountPercent = request.PorcentajeDescuento;
        profile.DiscountAmount = request.CantidadDescuento;
        profile.Notes = request.Notas?.Trim() ?? string.Empty;
        profile.LegendId = request.IdLeyenda;
        profile.LegendText = request.Leyenda?.Trim() ?? string.Empty;
        profile.PaymentTerms = request.TerminoPago?.Trim() ?? string.Empty;
        profile.ServiceType = request.Servicio?.Trim() ?? string.Empty;
        profile.SalesRep = request.RepVentas?.Trim() ?? string.Empty;
        profile.TransitDays = request.DiasTransito?.Trim() ?? string.Empty;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = DateTime.UtcNow;
    }

    private static SalesQuotationLegacyDto MapToSalesQuotationDto(
        FreightPricingQuote quote, FreightSalesQuotationProfile profile, string message) =>
        new(
            quote.Id, quote.CompanyId, quote.QuoteFolio, quote.CargoDescription, quote.Status,
            quote.QuoteDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            quote.ExpirationDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            profile.BusinessUnitCode, profile.Alias, quote.CustomerId ?? 0, quote.CustomerName,
            profile.State, profile.Municipality, profile.OriginId, profile.OriginName,
            profile.DestinationId, profile.DestinationName, quote.Currency,
            quote.SubtotalAmount, quote.VatAmount, profile.WithholdingTaxAmount, quote.TotalAmount,
            profile.DiscountPercent, profile.DiscountAmount, profile.Notes,
            profile.LegendId, profile.LegendText, profile.PaymentTerms, profile.ServiceType,
            profile.SalesRep, profile.TransitDays, profile.IsAuthorized, profile.AuthorizedBy,
            profile.AuthorizedAtUtc, profile.ConvertedAgreementId, message);

    private static bool TryParseQuotationDate(string? value, out DateTime parsed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            parsed = default;
            return false;
        }

        string[] formats = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy"];
        return DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed)
               || DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed);
    }
}
