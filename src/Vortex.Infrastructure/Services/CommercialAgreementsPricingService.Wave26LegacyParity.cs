using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<int>> SavePricingQuotesOrTariffCatalogWave26Async(
        CommercialPricingQuotesTariffsWave26Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "CommercialPricingQuotesTariffsWave26",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = "PRICING_W26",
            OperationName = $"prc26_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/commercial-agreements-pricing/wave26/{request.Folio.Trim()}",
            Amount = request.RateOrAmount,
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
