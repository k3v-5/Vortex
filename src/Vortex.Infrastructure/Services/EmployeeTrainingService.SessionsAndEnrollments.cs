using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeTrainingService
{
    public async Task<Result<IReadOnlyList<TrainingModuleSessionDto>>> GetCourseSessionsAsync(int courseId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var sessions = await _dbContext.TrainingModuleSessions
                .AsNoTracking()
                .Where(s => s.TrainingCourseId == courseId && s.CompanyId == companyId && !s.IsDeleted)
                .OrderBy(s => s.SessionOrderNumber)
                .Select(s => new TrainingModuleSessionDto(
                    s.Id,
                    s.TrainingCourseId,
                    s.SessionOrderNumber,
                    s.TopicTitle,
                    s.SessionDateUtc,
                    s.StartTime,
                    s.EndTime,
                    s.DurationHours,
                    s.SessionInstructorName,
                    s.VenueRoom,
                    s.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<TrainingModuleSessionDto>>.Success(sessions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar sesiones del curso {CourseId} para CompanyId {CompanyId}", courseId, companyId);
            return Result<IReadOnlyList<TrainingModuleSessionDto>>.Failure("Ocurrió un error al consultar las sesiones.");
        }
    }

    public async Task<Result<TrainingModuleSessionDto>> CreateCourseSessionAsync(CreateTrainingModuleSessionRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var courseExists = await _dbContext.TrainingCourses
                .AnyAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);

            if (!courseExists)
                return Result<TrainingModuleSessionDto>.Failure("El curso especificado no existe.");

            var session = new TrainingModuleSession
            {
                TrainingCourseId = request.TrainingCourseId,
                SessionOrderNumber = request.SessionOrderNumber,
                TopicTitle = request.TopicTitle,
                SessionDateUtc = request.SessionDateUtc,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                DurationHours = request.DurationHours,
                SessionInstructorName = request.SessionInstructorName,
                VenueRoom = request.VenueRoom,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TRAINING-COORD-01"
            };

            _dbContext.TrainingModuleSessions.Add(session);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new TrainingModuleSessionDto(
                session.Id,
                session.TrainingCourseId,
                session.SessionOrderNumber,
                session.TopicTitle,
                session.SessionDateUtc,
                session.StartTime,
                session.EndTime,
                session.DurationHours,
                session.SessionInstructorName,
                session.VenueRoom,
                session.CompanyId
            );

            return Result<TrainingModuleSessionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar sesión al curso {CourseId}", request.TrainingCourseId);
            return Result<TrainingModuleSessionDto>.Failure("Ocurrió un error al registrar la sesión temática.");
        }
    }

    public async Task<Result<IReadOnlyList<CourseEnrollmentDto>>> GetEnrollmentsByCourseAsync(int courseId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var enrollments = await _dbContext.CourseEnrollments
                .AsNoTracking()
                .Include(e => e.TrainingCourse)
                .Where(e => e.TrainingCourseId == courseId && e.CompanyId == companyId && !e.IsDeleted)
                .OrderBy(e => e.EmployeeName)
                .Select(e => new CourseEnrollmentDto(
                    e.Id,
                    e.TrainingCourseId,
                    e.TrainingCourse != null ? e.TrainingCourse.CourseName : string.Empty,
                    e.EmployeeId,
                    e.EmployeeNumber,
                    e.EmployeeName,
                    e.Department,
                    e.JobPosition,
                    e.EnrollmentDateUtc,
                    e.Status,
                    e.AttendedSessionsCount,
                    e.AttendancePercentage,
                    e.EvaluationScore,
                    e.HasPassedCourse,
                    e.EvaluationRemarks,
                    e.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CourseEnrollmentDto>>.Success(enrollments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar inscripciones del curso {CourseId} para CompanyId {CompanyId}", courseId, companyId);
            return Result<IReadOnlyList<CourseEnrollmentDto>>.Failure("Ocurrió un error al consultar las inscripciones.");
        }
    }

    public async Task<Result<IReadOnlyList<CourseEnrollmentDto>>> GetEnrollmentsByEmployeeAsync(int employeeId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var enrollments = await _dbContext.CourseEnrollments
                .AsNoTracking()
                .Include(e => e.TrainingCourse)
                .Where(e => e.EmployeeId == employeeId && e.CompanyId == companyId && !e.IsDeleted)
                .OrderByDescending(e => e.EnrollmentDateUtc)
                .Select(e => new CourseEnrollmentDto(
                    e.Id,
                    e.TrainingCourseId,
                    e.TrainingCourse != null ? e.TrainingCourse.CourseName : string.Empty,
                    e.EmployeeId,
                    e.EmployeeNumber,
                    e.EmployeeName,
                    e.Department,
                    e.JobPosition,
                    e.EnrollmentDateUtc,
                    e.Status,
                    e.AttendedSessionsCount,
                    e.AttendancePercentage,
                    e.EvaluationScore,
                    e.HasPassedCourse,
                    e.EvaluationRemarks,
                    e.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CourseEnrollmentDto>>.Success(enrollments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar cursos del empleado {EmployeeId} para CompanyId {CompanyId}", employeeId, companyId);
            return Result<IReadOnlyList<CourseEnrollmentDto>>.Failure("Ocurrió un error al consultar el historial de capacitación.");
        }
    }

    public async Task<Result<CourseEnrollmentDto>> EnrollEmployeeAsync(CreateCourseEnrollmentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var course = await _dbContext.TrainingCourses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);

            if (course == null)
                return Result<CourseEnrollmentDto>.Failure("El curso especificado no existe.");

            var alreadyEnrolled = course.Enrollments.Any(e => e.EmployeeId == request.EmployeeId && !e.IsDeleted);
            if (alreadyEnrolled)
                return Result<CourseEnrollmentDto>.Failure("El colaborador ya está inscrito en este curso.");

            var activeCount = course.Enrollments.Count(e => !e.IsDeleted && e.Status != EnrollmentStatus.BajaODesercion);
            if (activeCount >= course.MaxAttendeesCapacity)
                return Result<CourseEnrollmentDto>.Failure($"El curso alcanzó su cupo máximo de {course.MaxAttendeesCapacity} participantes.");

            var enrollment = new CourseEnrollment
            {
                TrainingCourseId = request.TrainingCourseId,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber,
                EmployeeName = request.EmployeeName,
                Department = request.Department,
                JobPosition = request.JobPosition,
                EnrollmentDateUtc = DateTime.UtcNow,
                Status = EnrollmentStatus.Inscrito,
                AttendedSessionsCount = 0,
                AttendancePercentage = 0m,
                HasPassedCourse = false,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TRAINING-COORD-01"
            };

            _dbContext.CourseEnrollments.Add(enrollment);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CourseEnrollmentDto(
                enrollment.Id,
                enrollment.TrainingCourseId,
                course.CourseName,
                enrollment.EmployeeId,
                enrollment.EmployeeNumber,
                enrollment.EmployeeName,
                enrollment.Department,
                enrollment.JobPosition,
                enrollment.EnrollmentDateUtc,
                enrollment.Status,
                enrollment.AttendedSessionsCount,
                enrollment.AttendancePercentage,
                enrollment.EvaluationScore,
                enrollment.HasPassedCourse,
                enrollment.EvaluationRemarks,
                enrollment.CompanyId
            );

            return Result<CourseEnrollmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al inscribir colaborador {EmployeeId} en curso {CourseId}", request.EmployeeId, request.TrainingCourseId);
            return Result<CourseEnrollmentDto>.Failure("Ocurrió un error al procesar la inscripción.");
        }
    }

    public async Task<Result<CourseEnrollmentDto>> CreateAttendanceAndScoreAsync(RecordCourseAttendanceAndScoreRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var enrollment = await _dbContext.CourseEnrollments
                .Include(e => e.TrainingCourse)
                .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);

            if (enrollment == null)
                return Result<CourseEnrollmentDto>.Failure("El registro de inscripción no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<ITrainingPolicy>(companyId);

            enrollment.AttendedSessionsCount = request.AttendedSessionsCount;
            enrollment.AttendancePercentage = request.AttendancePercentage;
            enrollment.EvaluationScore = request.EvaluationScore;
            enrollment.EvaluationRemarks = request.Remarks;

            var evaluationResult = policy.EvaluateCertification(request.EvaluationScore, request.AttendancePercentage);
            enrollment.HasPassedCourse = (evaluationResult == CertificationResult.Acreditado);
            enrollment.Status = enrollment.HasPassedCourse ? EnrollmentStatus.Completado : EnrollmentStatus.Reprobado;
            enrollment.UpdatedAtUtc = DateTime.UtcNow;
            enrollment.UpdatedBy = "TRAINING-EVAL-01";

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CourseEnrollmentDto(
                enrollment.Id,
                enrollment.TrainingCourseId,
                enrollment.TrainingCourse != null ? enrollment.TrainingCourse.CourseName : string.Empty,
                enrollment.EmployeeId,
                enrollment.EmployeeNumber,
                enrollment.EmployeeName,
                enrollment.Department,
                enrollment.JobPosition,
                enrollment.EnrollmentDateUtc,
                enrollment.Status,
                enrollment.AttendedSessionsCount,
                enrollment.AttendancePercentage,
                enrollment.EvaluationScore,
                enrollment.HasPassedCourse,
                enrollment.EvaluationRemarks,
                enrollment.CompanyId
            );

            return Result<CourseEnrollmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar asistencia y evaluación de Enrollment {EnrollmentId}", request.EnrollmentId);
            return Result<CourseEnrollmentDto>.Failure("Ocurrió un error al registrar las calificaciones.");
        }
    }
}
