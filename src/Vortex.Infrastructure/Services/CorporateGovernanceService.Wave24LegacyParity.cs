using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<int>> ManageSatBlacklistLabelOrFormulaWave24Async(
        GovernanceSatBlacklistLabelFormulaWave24Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "GovernanceSatBlacklistLabelWave24",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.CatalogKind.Trim(),
            OperationSubType = request.Title.Trim(),
            OperationName = $"gov24_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/governance/wave24/{request.Code.Trim()}",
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
