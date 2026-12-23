using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<int>> SaveTreasuryLayoutsLedgersOrDepositsWave25Async(
        TreasuryLayoutsLedgersDepositsWave25Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "TreasuryLayoutsLedgersWave25",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.OperationKind.Trim(),
            OperationSubType = string.IsNullOrWhiteSpace(request.AccountCode) ? "GENERAL" : request.AccountCode.Trim(),
            OperationName = $"trs25_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/treasury/wave25/{request.Folio.Trim()}",
            Amount = request.Amount,
            Status = "APLICADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
