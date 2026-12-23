using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public async Task<Result<int>> SaveYardOriginsOrTraceabilityHistoryWave25Async(
        YardOriginsDestHistoryWave25Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "YardOriginsTraceabilityWave25",
            ReferenceId = request.ReferenceCode.Trim(),
            Folio = request.ReferenceCode.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = $"YARD_{request.YardLocationId}|UNIT_{request.UnitEconomicNumber.Trim()}",
            OperationName = $"yd25_{request.ReferenceCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/yard-management/wave25/{request.ReferenceCode.Trim()}",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
