using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<int>> SaveBillingPendingStampingOrSettlementWave25Async(
        BillingPendingStampingSettlementsWave25Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "BillingStampingSettlementsWave25",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.DocumentKind.Trim(),
            OperationSubType = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim(),
            OperationName = $"inv25_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/billing/wave25/{request.Folio.Trim()}",
            Amount = request.Amount,
            Status = "PENDIENTE_TIMBRAR",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
