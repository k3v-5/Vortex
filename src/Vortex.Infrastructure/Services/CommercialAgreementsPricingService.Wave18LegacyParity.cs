using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<int>> ManagePricingQuoteOrAgreementWave18Async(
        ManagePricingQuoteOrAgreementWave18Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionType, "DELETE_AGREEMENT", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.QuoteOrAgreementId.HasValue || request.QuoteOrAgreementId.Value <= 0)
            {
                return Result<int>.Failure("Debe seleccionar un convenio de apoyo para eliminar.");
            }

            var agreement = await _dbContext.CommercialAgreements
                .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId && a.Id == request.QuoteOrAgreementId.Value && !a.IsDeleted, cancellationToken);
            if (agreement is null)
            {
                return Result<int>.Failure($"Convenio {request.QuoteOrAgreementId.Value} no encontrado.");
            }

            agreement.IsDeleted = true;
            agreement.DeletedAtUtc = DateTime.UtcNow;
            agreement.DeletedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<int>.Success(agreement.Id);
        }

        var now = DateTime.UtcNow;
        var vat = Math.Round(request.BaseRateAmount * 0.16m, 2);
        var quote = new FreightPricingQuote
        {
            CompanyId = request.CompanyId,
            CustomerName = request.CustomerOrOrigin.Trim(),
            QuoteFolio = $"COT-{now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            QuoteDateUtc = now,
            ValidityDays = 15,
            ExpirationDateUtc = now.AddDays(15),
            OriginAddress = request.CustomerOrOrigin.Trim(),
            DestinationAddress = request.DestinationName.Trim(),
            BaseRateAmount = request.BaseRateAmount,
            SubtotalAmount = request.BaseRateAmount,
            VatAmount = vat,
            TotalAmount = request.BaseRateAmount + vat,
            Currency = "MXN",
            CreatedAtUtc = now,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.FreightPricingQuotes.Add(quote);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(quote.Id);
    }
}
