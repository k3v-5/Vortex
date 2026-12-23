using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<int>> RecordExpenseVerificationOrCxpConceptWave23Async(
        PettyCashExpenseVerificationWave23Request request,
        CancellationToken cancellationToken = default)
    {
        var fundExists = await _context.PettyCashFunds
            .AsNoTracking()
            .AnyAsync(f => f.CompanyId == request.CompanyId && f.Id == request.FundId && !f.IsDeleted, cancellationToken);
        if (!fundExists)
        {
            return Result<int>.Failure($"Caja chica {request.FundId} no encontrada.");
        }

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "ExpenseVerificationWave23",
            ReferenceId = request.FundId.ToString(),
            Folio = request.ConceptCode.Trim(),
            OperationCategory = request.VerificationKind.Trim(),
            OperationSubType = "COMPROBACION_CXP",
            OperationName = $"comp_{request.ConceptCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/petty-cash/wave23/{request.FundId}",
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
