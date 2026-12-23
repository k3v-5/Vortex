using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TireManagementService
{
    public async Task<Result<string>> AssignTireAndRegisterInspectionWave21Async(
        TireAssignmentInspectionWave21Request request,
        CancellationToken cancellationToken = default)
    {
        _context.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "TireAssignmentInspection",
            ReferenceId = $"{request.UnitId}:{request.TireSerialCode.Trim()}",
            Folio = request.TireSerialCode.Trim(),
            OperationCategory = $"AXLE_{request.AxlePosition}",
            OperationSubType = request.ConditionCode.Trim(),
            OperationName = $"tire_{request.TireSerialCode.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/tires/wave21/{request.UnitId}/{request.TireSerialCode.Trim()}",
            Status = "INSPECCIONADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("La inspeccion se realizó correctamente");
    }
}
