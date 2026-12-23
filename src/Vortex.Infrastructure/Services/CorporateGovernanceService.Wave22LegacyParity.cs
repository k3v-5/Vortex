using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<int>> ManageGenericLayoutOrCostCenterWave22Async(
        GovernanceGenericLayoutCostCenterWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "GovernanceLayoutCostCenterWave22",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = request.Title.Trim(),
            OperationName = $"gov22_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/governance/wave22/{request.Code.Trim()}",
            Status = "ACTIVO",
            Notes = request.LayoutSchemaKey?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
