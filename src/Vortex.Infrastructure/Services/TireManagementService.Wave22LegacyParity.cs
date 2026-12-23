using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService
{
    public async Task<Result<int>> RegisterTireDamageClassificationWave22Async(
        TireDamageClassificationWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "TireDamageClassificationWave22",
            ReferenceId = request.DamageCode.Trim(),
            Folio = request.DamageCode.Trim(),
            OperationCategory = "CLASIFICACION_DANIO_LLANTA",
            OperationSubType = request.DamageName.Trim(),
            OperationName = $"t_dmg_{request.DamageCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/tires/wave22/{request.DamageCode.Trim()}",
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
