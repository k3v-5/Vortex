using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<int>> SaveWorkshopAppointmentsOrServiceOrderWave25Async(
        WorkshopAppointmentsExternalOrderWave25Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "WorkshopAppointmentAndServiceWave25",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = $"UNIT_{request.UnitId}",
            OperationName = $"wk25_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/workshop/wave25/{request.Folio.Trim()}",
            Amount = request.EstimatedAmount,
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
