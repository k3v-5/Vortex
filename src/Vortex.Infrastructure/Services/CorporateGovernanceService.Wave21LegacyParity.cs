using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<int>> ManageActionsLayoutBaseCatalogWave21Async(
        GovernanceActionsLayoutBaseWave21Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "GovernanceAbcCatalogWave21",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = request.Title.Trim(),
            OperationName = $"gov_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/governance/wave21/{request.Code.Trim()}",
            Status = "ACTIVO",
            Notes = request.LayoutPayload?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
