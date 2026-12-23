using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<string>> BatchGradeEnrollmentsAsync(
        BatchCourseGradeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.SelectedEnrollments == null || request.SelectedEnrollments.Count == 0)
            return Result<string>.Failure("No se seleccionó Ningún registro. Seleccione alguno por favor.");

        try
        {
            var enrollmentIds = request.SelectedEnrollments.Select(x => x.EnrollmentId).Distinct().ToList();
            var enrollments = await _dbContext.CourseEnrollments
                .Where(e => e.CompanyId == request.CompanyId &&
                            (request.TrainingCourseId == 0 || e.TrainingCourseId == request.TrainingCourseId) &&
                            enrollmentIds.Contains(e.Id) &&
                            !e.IsDeleted)
                .ToListAsync(cancellationToken);

            if (enrollments.Count == 0)
                return Result<string>.Failure("¡Ocurrió un error al guardar información, intente nuevamente por favor!");

            var policy = _tenantPolicyProvider.GetPolicy<ITrainingPolicy>(request.CompanyId);
            var performer = string.IsNullOrWhiteSpace(request.GradedBy) ? "SYSTEM" : request.GradedBy.Trim();

            foreach (var item in request.SelectedEnrollments)
            {
                var entity = enrollments.FirstOrDefault(e => e.Id == item.EnrollmentId);
                if (entity == null) continue;

                entity.EvaluationScore = item.EvaluationScore;
                entity.AttendancePercentage = item.AttendancePercentage;
                if (!string.IsNullOrWhiteSpace(item.Remarks))
                    entity.EvaluationRemarks = item.Remarks.Trim();

                var evalResult = policy.EvaluateCertification(item.EvaluationScore, item.AttendancePercentage);
                entity.HasPassedCourse = evalResult == CertificationResult.Acreditado;
                entity.Status = item.Status ?? (entity.HasPassedCourse ? EnrollmentStatus.Completado : EnrollmentStatus.Reprobado);
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = performer;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("¡Información almacenada correctamente!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en calificación masiva de curso {CourseId} empresa {CompanyId}", request.TrainingCourseId, request.CompanyId);
            return Result<string>.Failure("El registro no fue actualizado, intente más tarde o llame a soporte por favor.");
        }
    }

    public async Task<Result<string>> RemoveAttendeeFromCourseAsync(
        int enrollmentId,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var enrollment = await _dbContext.CourseEnrollments
                .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

            if (enrollment == null)
                return Result<string>.Failure("No se pudo eliminar el Trabajador, por favor contacte a soporte.");

            var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
            enrollment.IsDeleted = true;
            enrollment.Status = EnrollmentStatus.BajaODesercion;
            enrollment.DeletedAtUtc = DateTime.UtcNow;
            enrollment.DeletedBy = performer;
            enrollment.UpdatedAtUtc = DateTime.UtcNow;
            enrollment.UpdatedBy = performer;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("Se elimino el Trabajador Correctamente.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de baja asistente {EnrollmentId} en empresa {CompanyId}", enrollmentId, companyId);
            return Result<string>.Failure("No se pudo eliminar el Trabajador, por favor contacte a soporte.");
        }
    }
}
