using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService : ICommercialAgreementsPricingService
{
    public async Task<Result<List<SupplierQuoteItemDto>>> GetSupplierQuotesForAuthorizationAsync(
        SupplierQuoteFilterDto filter,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.SupplierQuotePurchaseOrderAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (filter.RequisitionId.HasValue && filter.RequisitionId.Value > 0)
            {
                query = query.Where(x => x.RequisitionId == filter.RequisitionId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.SupplierQuoteFolio))
            {
                query = query.Where(x => x.SupplierQuoteFolio.Contains(filter.SupplierQuoteFolio));
            }

            if (!string.IsNullOrWhiteSpace(filter.SupplierName))
            {
                query = query.Where(x => x.SupplierName.Contains(filter.SupplierName));
            }

            if (filter.QuotedPrice.HasValue && filter.QuotedPrice.Value > 0)
            {
                query = query.Where(x => x.QuotedAmount == filter.QuotedPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.RequesterName))
            {
                query = query.Where(x => x.RequesterName.Contains(filter.RequesterName));
            }

            if (!string.IsNullOrWhiteSpace(filter.DestinationType))
            {
                query = query.Where(x => x.DestinationType == filter.DestinationType);
            }

            if (!string.IsNullOrWhiteSpace(filter.SpecificDestination))
            {
                query = query.Where(x => x.SpecificDestination.Contains(filter.SpecificDestination));
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            var items = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new SupplierQuoteItemDto(
                    x.Id,
                    x.CompanyId,
                    x.RequisitionId,
                    x.SupplierQuoteFolio,
                    x.SupplierName,
                    x.SupplierRfc,
                    x.QuotedAmount,
                    x.Currency,
                    x.RequesterName,
                    x.DestinationType,
                    x.SpecificDestination,
                    x.Status,
                    x.GeneratedPurchaseOrderId,
                    x.HasAuthorizedItems,
                    x.Notes,
                    x.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<List<SupplierQuoteItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier quotes for authorization (CompanyId: {CompanyId})", filter.CompanyId);
            return Result<List<SupplierQuoteItemDto>>.Failure("Ocurrió un error al consultar las cotizaciones de proveedores.");
        }
    }

    public async Task<Result<AuthorizeSupplierQuoteResponse>> AuthorizeSupplierQuoteAsync(
        AuthorizeSupplierQuoteRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var quote = await _dbContext.SupplierQuotePurchaseOrderAuthorizationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.QuoteId && x.CompanyId == request.CompanyId, cancellationToken);

            if (quote == null)
            {
                return Result<AuthorizeSupplierQuoteResponse>.Failure($"No se encontró la cotización con ID {request.QuoteId}.");
            }

            if (quote.Status == "AUTORIZADO")
            {
                return Result<AuthorizeSupplierQuoteResponse>.Failure("La cotización ya se encuentra autorizada.");
            }

            // Generate Purchase Order ID sequence
            int nextPoId = (await _dbContext.SupplierQuotePurchaseOrderAuthorizationRecords
                .MaxAsync(x => (int?)x.GeneratedPurchaseOrderId, cancellationToken) ?? 50000) + 1;

            quote.Status = "AUTORIZADO";
            quote.GeneratedPurchaseOrderId = nextPoId;
            quote.UpdatedAtUtc = DateTime.UtcNow;
            quote.UpdatedBy = request.UserName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<AuthorizeSupplierQuoteResponse>.Success(new AuthorizeSupplierQuoteResponse(
                quote.Id,
                nextPoId,
                $"Cotización autorizada correctamente. Se generó la orden de compra con el ID: {nextPoId}"
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authorizing supplier quote ID: {QuoteId}", request.QuoteId);
            return Result<AuthorizeSupplierQuoteResponse>.Failure("Ocurrió un error al intentar autorizar la cotización.");
        }
    }

    public async Task<Result<DeauthorizeSupplierQuoteResponse>> DeauthorizeSupplierQuoteAsync(
        DeauthorizeSupplierQuoteRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var quote = await _dbContext.SupplierQuotePurchaseOrderAuthorizationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == request.QuoteId && x.CompanyId == request.CompanyId, cancellationToken);

            if (quote == null)
            {
                return Result<DeauthorizeSupplierQuoteResponse>.Failure($"No se encontró la cotización con ID {request.QuoteId}.");
            }

            if (quote.HasAuthorizedItems)
            {
                return Result<DeauthorizeSupplierQuoteResponse>.Failure("No se puede desautorizar la cotización, la orden de compra tiene artículos autorizados.");
            }

            quote.Status = "DESAUTORIZADO";
            quote.GeneratedPurchaseOrderId = null;
            quote.UpdatedAtUtc = DateTime.UtcNow;
            quote.UpdatedBy = request.UserName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<DeauthorizeSupplierQuoteResponse>.Success(new DeauthorizeSupplierQuoteResponse(
                quote.Id,
                true,
                "Cotización desautorizada correctamente."
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deauthorizing supplier quote ID: {QuoteId}", request.QuoteId);
            return Result<DeauthorizeSupplierQuoteResponse>.Failure("Ocurrió un error al intentar desautorizar la cotización.");
        }
    }
}
