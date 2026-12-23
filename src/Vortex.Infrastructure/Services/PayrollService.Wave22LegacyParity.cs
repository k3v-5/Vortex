using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<string>> SaveCourseGradesOrTrainingWave22Async(
        CourseGradesAndTrainingWave22Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionKind, "GRADE", StringComparison.OrdinalIgnoreCase))
        {
            if (request.SelectedAttendanceIds is null || request.SelectedAttendanceIds.Count == 0)
            {
                return Result<string>.Failure("No se seleccionó Ningún registro. Seleccione alguno por favor. ");
            }
        }
        else if (string.Equals(request.ActionKind, "TRAIN", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.StartDateUtc.HasValue)
            {
                return Result<string>.Failure("Debe seleccionar la Fecha de Inicio");
            }
            if (!request.EmployeeId.HasValue || request.EmployeeId.Value <= 0)
            {
                return Result<string>.Failure("Debe seleccionar un Trabajador");
            }
        }

        _dbContext.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "TrainingAndPayrollAbcWave22",
            ReferenceId = (request.EmployeeId ?? 0).ToString(),
            Folio = $"{request.ActionKind.Trim()}-{DateTime.UtcNow:yyyyMMddHHmmss}",
            OperationCategory = request.ActionKind.Trim(),
            OperationSubType = "CAPACITACION_NOMINA",
            OperationName = "capacitacion.json",
            FormatTag = ".json",
            ReferencePath = $"/payroll/wave22/{request.ActionKind.Trim()}",
            Amount = request.Score ?? 100m,
            Status = "COMPLETADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Información almacenada correctamente!");
    }
}
