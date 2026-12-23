using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> ManageWorkshopOrderFamilyOrExternalCxpWave24Async(
        WorkshopOrderFamilyExternalCxpWave24Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkshopOrderPurchaseFamilyWave24",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.OrderKind.Trim(),
            OperationSubType = $"UNIT_{request.UnitId}",
            OperationName = $"wk24_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/workshop/wave24/{request.Folio.Trim()}",
            Amount = request.EstimatedCost,
            Status = "REGISTRADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
