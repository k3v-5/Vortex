using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<Wave26ActionResultDto>> SavePtuOvertimeHomeOfficeOrAmarradoresWave26Async(
        PayrollPtuOvertimeHomeOfficeWave26Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.IsCancelAction && request.SelectedSettlementCount <= 0)
            return Result<Wave26ActionResultDto>.Failure("Seleccione al menos una liquidación para cancelar");

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "PayrollPtuOvertimeAmarradoresWave26",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = request.IsCancelAction ? "CANCELACION_PTU" : "NOMINA_W26",
            OperationName = $"pay26_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/payroll/wave26/{request.Folio.Trim()}",
            Amount = request.TotalAmount,
            Status = request.IsCancelAction ? "CANCELADO" : "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var msg = request.IsCancelAction ? "Proceso de Cancelación Completado" : "Registro Procesado";
        return Result<Wave26ActionResultDto>.Success(new Wave26ActionResultDto(rec.Id, msg));
    }
}
