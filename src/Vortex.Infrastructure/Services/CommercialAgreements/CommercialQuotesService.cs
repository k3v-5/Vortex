using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.CommercialAgreements;

public sealed class CommercialQuotesService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly ILogger _logger;

    public CommercialQuotesService(VortexDbContext dbContext, ITenantPolicyProvider tenantPolicyProvider, ILogger logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantPolicyProvider = tenantPolicyProvider ?? throw new ArgumentNullException(nameof(tenantPolicyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<List<FreightPricingQuoteDto>>> GetQuotesAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.FreightPricingQuotes.Where(q => q.CompanyId == companyId && !q.IsDeleted);
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(q => q.Status == status);

            var quotes = await query.OrderByDescending(q => q.Id).ToListAsync(cancellationToken);
            return Result<List<FreightPricingQuoteDto>>.Success(quotes.Select(MapDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cotizaciones para empresa {CompanyId}", companyId);
            return Result<List<FreightPricingQuoteDto>>.Failure("Error al consultar cotizaciones.");
        }
    }

    public async Task<Result<FreightPricingQuoteDto>> GetQuoteByIdAsync(int companyId, int quoteId, CancellationToken cancellationToken = default)
    {
        try
        {
            var q = await _dbContext.FreightPricingQuotes
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == quoteId && !x.IsDeleted, cancellationToken);

            return q == null
                ? Result<FreightPricingQuoteDto>.Failure("Cotización de pricing no encontrada.")
                : Result<FreightPricingQuoteDto>.Success(MapDto(q));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cotización {QuoteId}", quoteId);
            return Result<FreightPricingQuoteDto>.Failure("Error al consultar cotización.");
        }
    }

    public async Task<Result<FreightPricingQuoteDto>> CreateQuoteAsync(int companyId, CreateFreightPricingQuoteRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _tenantPolicyProvider.GetPolicy<ICommercialAgreementsPricingPolicy>(companyId);
            var count = await _dbContext.FreightPricingQuotes.CountAsync(q => q.CompanyId == companyId, cancellationToken);
            var folio = $"COT-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            var validityDays = Math.Min(request.ValidityDays, policy.MaxQuoteValidityDays);
            var subtotal = request.BaseRateAmount + request.FuelSurchargeAmount + request.TollsAmount + request.ManueversAmount + request.InsuranceFeeAmount;
            var vat = Math.Round(subtotal * 0.16m, 2);
            var total = subtotal + vat;

            var quote = new FreightPricingQuote
            {
                CompanyId = companyId,
                CustomerId = request.CustomerId,
                CustomerName = request.CustomerName,
                ContactName = request.ContactName,
                ContactEmail = request.ContactEmail,
                ContactPhone = request.ContactPhone,
                QuoteFolio = folio,
                QuoteDateUtc = DateTime.UtcNow,
                ValidityDays = validityDays,
                ExpirationDateUtc = DateTime.UtcNow.AddDays(validityDays),
                OriginAddress = request.OriginAddress,
                DestinationAddress = request.DestinationAddress,
                EstimatedDistanceKm = request.EstimatedDistanceKm,
                VehicleType = request.VehicleType,
                CargoDescription = request.CargoDescription,
                CargoWeightTons = request.CargoWeightTons,
                BaseRateAmount = request.BaseRateAmount,
                FuelSurchargeAmount = request.FuelSurchargeAmount,
                TollsAmount = request.TollsAmount,
                ManueversAmount = request.ManueversAmount,
                InsuranceFeeAmount = request.InsuranceFeeAmount,
                SubtotalAmount = subtotal,
                VatAmount = vat,
                TotalAmount = total,
                Currency = request.Currency,
                Status = "BORRADOR",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _dbContext.FreightPricingQuotes.Add(quote);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<FreightPricingQuoteDto>.Success(MapDto(quote));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al emitir cotización para cliente {CustomerName}", request.CustomerName);
            return Result<FreightPricingQuoteDto>.Failure("Error al crear cotización.");
        }
    }

    public async Task<Result<bool>> AcceptQuoteAsync(int companyId, int quoteId, string user, CancellationToken cancellationToken = default)
    {
        try
        {
            var quote = await _dbContext.FreightPricingQuotes
                .FirstOrDefaultAsync(q => q.CompanyId == companyId && q.Id == quoteId && !q.IsDeleted, cancellationToken);
            if (quote == null) return Result<bool>.Failure("Cotización no encontrada.");

            quote.Status = "ACEPTADA";
            quote.ApprovedBy = user;
            quote.ApprovedAtUtc = DateTime.UtcNow;
            quote.UpdatedAtUtc = DateTime.UtcNow;
            quote.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aceptar cotización {QuoteId}", quoteId);
            return Result<bool>.Failure("Error al aceptar cotización.");
        }
    }

    public async Task<Result<bool>> RejectQuoteAsync(int companyId, int quoteId, string reason, string user, CancellationToken cancellationToken = default)
    {
        try
        {
            var quote = await _dbContext.FreightPricingQuotes
                .FirstOrDefaultAsync(q => q.CompanyId == companyId && q.Id == quoteId && !q.IsDeleted, cancellationToken);
            if (quote == null) return Result<bool>.Failure("Cotización no encontrada.");

            quote.Status = "RECHAZADA";
            quote.RejectionReason = reason;
            quote.UpdatedAtUtc = DateTime.UtcNow;
            quote.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al rechazar cotización {QuoteId}", quoteId);
            return Result<bool>.Failure("Error al rechazar cotización.");
        }
    }

    private static FreightPricingQuoteDto MapDto(FreightPricingQuote q) => new(
        q.Id, q.CompanyId, q.CustomerId, q.CustomerName, q.ContactName, q.ContactEmail, q.ContactPhone,
        q.QuoteFolio, q.QuoteDateUtc, q.ValidityDays, q.ExpirationDateUtc, q.OriginAddress, q.DestinationAddress,
        q.EstimatedDistanceKm, q.VehicleType, q.CargoDescription, q.CargoWeightTons, q.BaseRateAmount,
        q.FuelSurchargeAmount, q.TollsAmount, q.ManueversAmount, q.InsuranceFeeAmount, q.SubtotalAmount,
        q.VatAmount, q.TotalAmount, q.Currency, q.Status, q.ApprovedBy, q.ApprovedAtUtc, q.RejectionReason);
}
