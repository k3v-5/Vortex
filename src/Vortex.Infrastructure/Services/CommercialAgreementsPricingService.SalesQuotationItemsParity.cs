using System;
using System.Collections.Generic;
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
    public async Task<Result<List<SalesQuotationAmountLegacyDto>>> GetSalesQuotationAmountsLegacyAsync(
        int companyId, int quoteId, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.FreightSalesQuotationAmounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.FreightPricingQuoteId == quoteId && !a.IsDeleted)
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken);

        return Result<List<SalesQuotationAmountLegacyDto>>.Success(
            items.Select(a => MapAmountDto(a, string.Empty)).ToList());
    }

    public async Task<Result<SalesQuotationAmountLegacyDto>> SaveSalesQuotationAmountLegacyAsync(
        int companyId, SaveSalesQuotationAmountLegacyRequest request, string user, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.FreightSalesQuotationProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == request.IdCotizacion && !p.IsDeleted, cancellationToken);

        if (profile == null)
            return Result<SalesQuotationAmountLegacyDto>.Failure("Cotización de venta no encontrada.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? user : request.User.Trim();
        FreightSalesQuotationAmount? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.FreightSalesQuotationAmounts
                .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.Id && !a.IsDeleted, cancellationToken);
            if (entity == null)
                return Result<SalesQuotationAmountLegacyDto>.Failure("Importe de cotización no encontrado.");
        }
        else
        {
            entity = new FreightSalesQuotationAmount
            {
                CompanyId = companyId,
                FreightPricingQuoteId = request.IdCotizacion,
                FreightSalesQuotationProfileId = profile.Id,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor
            };
            _dbContext.FreightSalesQuotationAmounts.Add(entity);
        }

        entity.RouteId = request.IdRuta;
        entity.ChargeConceptId = request.IdConceptoCobro;
        entity.ConceptGroupId = request.IdConceptoAgrupador;
        entity.Subtotal = request.Subtotal;
        entity.VatAmount = request.Iva;
        entity.VatPercent = request.PorcentajeIva;
        entity.WithholdingAmount = request.IvaRet;
        entity.WithholdingPercent = request.PorcentajeIvaRet;
        entity.Currency = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        entity.Total = request.Total;
        entity.Category = request.Categoria?.Trim() ?? string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<SalesQuotationAmountLegacyDto>.Success(MapAmountDto(entity, "Registro Guardado."));
    }

    public async Task<Result<string>> DeleteSalesQuotationAmountLegacyAsync(
        int companyId, int amountId, string user, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.FreightSalesQuotationAmounts
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == amountId && !a.IsDeleted, cancellationToken);
        if (entity == null)
            return Result<string>.Failure("Importe de cotización no encontrado.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "BAJA";
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro eliminado.");
    }

    public async Task<Result<List<SalesQuotationRouteLegacyDto>>> GetSalesQuotationRoutesLegacyAsync(
        int companyId, int quoteId, CancellationToken cancellationToken = default)
    {
        var routes = await _dbContext.FreightSalesQuotationRoutes
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.FreightPricingQuoteId == quoteId && !r.IsDeleted)
            .OrderBy(r => r.Id)
            .ToListAsync(cancellationToken);

        return Result<List<SalesQuotationRouteLegacyDto>>.Success(
            routes.Select(r => MapRouteDto(r, string.Empty)).ToList());
    }

    public async Task<Result<SalesQuotationRouteLegacyDto>> SaveSalesQuotationRouteLegacyAsync(
        int companyId, SaveSalesQuotationRouteLegacyRequest request, string user, CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.FreightSalesQuotationProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.FreightPricingQuoteId == request.IdCotizacion && !p.IsDeleted, cancellationToken);

        if (profile == null)
            return Result<SalesQuotationRouteLegacyDto>.Failure("Cotización de venta no encontrada.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? user : request.User.Trim();
        FreightSalesQuotationRoute? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.FreightSalesQuotationRoutes
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == request.Id && !r.IsDeleted, cancellationToken);
            if (entity == null)
                return Result<SalesQuotationRouteLegacyDto>.Failure("Ruta de cotización no encontrada.");
        }
        else
        {
            entity = new FreightSalesQuotationRoute
            {
                CompanyId = companyId,
                FreightPricingQuoteId = request.IdCotizacion,
                FreightSalesQuotationProfileId = profile.Id,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor
            };
            _dbContext.FreightSalesQuotationRoutes.Add(entity);
        }

        entity.CustomerId = request.IdCliente;
        entity.OriginId = request.IdOrigen;
        entity.OriginName = request.Origen?.Trim() ?? string.Empty;
        entity.DestinationId = request.IdDestino;
        entity.DestinationName = request.Destino?.Trim() ?? string.Empty;
        entity.Subtotal = request.Subtotal;
        entity.VatAmount = request.Iva;
        entity.WithholdingTaxAmount = request.IvaRet;
        entity.DiscountAmount = request.CantidadDescuento;
        entity.DiscountPercent = request.PorcentajeDescuento;
        entity.Total = request.Total;
        entity.Currency = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        entity.Notes = request.Notas?.Trim() ?? string.Empty;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<SalesQuotationRouteLegacyDto>.Success(MapRouteDto(entity, "Registro Guardado."));
    }

    public async Task<Result<string>> DeleteSalesQuotationRouteLegacyAsync(
        int companyId, int routeId, string user, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.FreightSalesQuotationRoutes
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == routeId && !r.IsDeleted, cancellationToken);
        if (entity == null)
            return Result<string>.Failure("Ruta de cotización no encontrada.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "BAJA";
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro eliminado.");
    }

    private static SalesQuotationAmountLegacyDto MapAmountDto(FreightSalesQuotationAmount a, string message) =>
        new(a.Id, a.FreightPricingQuoteId, a.RouteId, a.ChargeConceptId, a.ConceptGroupId,
            a.Subtotal, a.VatAmount, a.VatPercent, a.WithholdingAmount, a.WithholdingPercent,
            a.Currency, a.Total, a.Category, message);

    private static SalesQuotationRouteLegacyDto MapRouteDto(FreightSalesQuotationRoute r, string message) =>
        new(r.Id, r.FreightPricingQuoteId, r.CustomerId, r.OriginId, r.OriginName,
            r.DestinationId, r.DestinationName, r.Subtotal, r.VatAmount, r.WithholdingTaxAmount,
            r.DiscountAmount, r.DiscountPercent, r.Total, r.Currency, r.Notes, message);
}
