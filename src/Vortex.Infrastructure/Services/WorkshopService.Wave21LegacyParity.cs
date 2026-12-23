using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> ManageAccessoriesFixedAssetOrStoreWave21Async(
        WorkshopAccessoriesFixedAssetStoreWave21Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkshopCatalogAbcWave21",
            ReferenceId = request.ItemCode.Trim(),
            Folio = request.ItemCode.Trim(),
            OperationCategory = request.CatalogKind.Trim(),
            OperationSubType = request.Description.Trim(),
            OperationName = $"wk_{request.ItemCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/workshop/wave21/{request.ItemCode.Trim()}",
            Amount = request.QuantityOrValue,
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
