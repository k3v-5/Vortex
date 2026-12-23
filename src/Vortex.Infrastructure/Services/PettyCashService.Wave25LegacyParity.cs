using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<int>> SavePettyCashReplenishmentOrExtraordinaryWave25Async(
        PettyCashReplenishmentsExtraordinaryWave25Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.FundId > 0)
        {
            var fundExists = await _context.PettyCashFunds
                .AsNoTracking()
                .AnyAsync(f => f.CompanyId == request.CompanyId && f.Id == request.FundId && !f.IsDeleted, cancellationToken);
            if (!fundExists)
                return Result<int>.Failure($"Caja chica {request.FundId} no encontrada.");
        }

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "PettyCashReplenishmentWave25",
            ReferenceId = request.FundId.ToString(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.OperationKind.Trim(),
            OperationSubType = "CAJA_CHICA_W25",
            OperationName = $"pc25_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/petty-cash/wave25/{request.Folio.Trim()}",
            Amount = request.Amount,
            Status = "REGISTRADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
