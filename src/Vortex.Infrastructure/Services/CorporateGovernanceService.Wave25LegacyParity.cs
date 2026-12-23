using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<int>> SaveGovernanceCrmAttachmentsKpiOrWarehouseWave25Async(
        GovernanceCrmAttachmentsKpiWarehouseWave25Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "GovernanceCrmKpiWarehouseWave25",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = string.IsNullOrWhiteSpace(request.Title) ? request.Code.Trim() : request.Title.Trim(),
            OperationName = $"gov25_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/corporate-governance/wave25/{request.Code.Trim()}",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
