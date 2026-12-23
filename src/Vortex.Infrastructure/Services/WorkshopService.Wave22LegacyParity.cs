using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> RegisterSelfConsumptionOrPreventiveClassWave22Async(
        FuelSelfConsumptionPreventiveTaskWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkshopDieselAbcWave22",
            ReferenceId = request.Code.Trim(),
            Folio = request.Code.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = "AUTOCONSUMO_CLASIFICACION",
            OperationName = $"wk22_{request.Code.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/workshop/wave22/{request.Code.Trim()}",
            Amount = request.Liters ?? 0m,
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
