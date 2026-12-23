using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> RegisterEcmDieselOrWarehouseEntryWave23Async(
        WorkshopEcmDieselWarehouseEntryWave23Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkshopEcmDieselWarehouseWave23",
            ReferenceId = request.ReferenceCode.Trim(),
            Folio = request.ReferenceCode.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = "ECM_DIESEL_ALMACEN",
            OperationName = $"wk23_{request.ReferenceCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/workshop/wave23/{request.ReferenceCode.Trim()}",
            Amount = request.QuantityOrLiters,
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
