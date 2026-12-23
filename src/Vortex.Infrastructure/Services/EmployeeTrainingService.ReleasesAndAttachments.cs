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
    public async Task<Result<EmployeeTrainingProfileDto>> UpdateTrainingProfileAsync(SaveEmployeeTrainingProfileRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var existing = await _dbContext.EmployeeTrainingProfiles
                .FirstOrDefaultAsync(p => p.EmployeeId == request.EmployeeId && p.CompanyId == request.CompanyId && !p.IsDeleted, cancellationToken);

            if (existing != null)
            {
                existing.EmployeeNumber = request.EmployeeNumber;
                existing.EmployeeName = request.EmployeeName;
                existing.Department = request.Department;
                existing.ProgramType = request.ProgramType;
                existing.TrainingStartDateUtc = request.TrainingStartDateUtc;
                existing.ClassroomHoursCompleted = request.ClassroomHoursCompleted;
                existing.SimulatorHoursCompleted = request.SimulatorHoursCompleted;
                existing.YardManeuverHoursCompleted = request.YardManeuverHoursCompleted;
                existing.SupervisedRouteHoursCompleted = request.SupervisedRouteHoursCompleted;
                existing.MentorInstructorEmployeeId = request.MentorInstructorEmployeeId;
                existing.MentorInstructorName = request.MentorInstructorName;
                existing.HasPassedMedicalPsychophysicalExam = request.HasPassedMedicalPsychophysicalExam;
                existing.HasPassedToxicologyAntidopingExam = request.HasPassedToxicologyAntidopingExam;
                existing.HasPassedCtpatBackgroundSecurityCheck = request.HasPassedCtpatBackgroundSecurityCheck;
                existing.EvaluationStatus = request.EvaluationStatus;
                existing.PerformanceNotes = request.PerformanceNotes;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = "TRAINING-ADMIN-01";
            }
            else
            {
                existing = new EmployeeTrainingProfile
                {
                    EmployeeId = request.EmployeeId,
                    EmployeeNumber = request.EmployeeNumber,
                    EmployeeName = request.EmployeeName,
                    Department = request.Department,
                    ProgramType = request.ProgramType,
                    TrainingStartDateUtc = request.TrainingStartDateUtc,
                    ClassroomHoursCompleted = request.ClassroomHoursCompleted,
                    SimulatorHoursCompleted = request.SimulatorHoursCompleted,
                    YardManeuverHoursCompleted = request.YardManeuverHoursCompleted,
                    SupervisedRouteHoursCompleted = request.SupervisedRouteHoursCompleted,
                    MentorInstructorEmployeeId = request.MentorInstructorEmployeeId,
                    MentorInstructorName = request.MentorInstructorName,
                    HasPassedMedicalPsychophysicalExam = request.HasPassedMedicalPsychophysicalExam,
                    HasPassedToxicologyAntidopingExam = request.HasPassedToxicologyAntidopingExam,
                    HasPassedCtpatBackgroundSecurityCheck = request.HasPassedCtpatBackgroundSecurityCheck,
                    EvaluationStatus = request.EvaluationStatus,
                    PerformanceNotes = request.PerformanceNotes,
                    CompanyId = request.CompanyId,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "TRAINING-ADMIN-01"
                };
                _dbContext.EmployeeTrainingProfiles.Add(existing);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new EmployeeTrainingProfileDto(
                existing.Id,
                existing.EmployeeId,
                existing.EmployeeNumber,
                existing.EmployeeName,
                existing.Department,
                existing.ProgramType,
                existing.TrainingStartDateUtc,
                existing.GraduationDateUtc,
                existing.IsGraduatedAndReleasedToSoloRoute,
                existing.ClassroomHoursCompleted,
                existing.SimulatorHoursCompleted,
                existing.YardManeuverHoursCompleted,
                existing.SupervisedRouteHoursCompleted,
                existing.TotalTrainingHoursCompleted,
                existing.MentorInstructorEmployeeId,
                existing.MentorInstructorName,
                existing.HasPassedMedicalPsychophysicalExam,
                existing.HasPassedToxicologyAntidopingExam,
                existing.HasPassedCtpatBackgroundSecurityCheck,
                existing.EvaluationStatus,
                existing.PerformanceNotes,
                existing.CompanyId
            );

            return Result<EmployeeTrainingProfileDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar expediente de capacitación de trabajador {EmployeeId}", request.EmployeeId);
            return Result<EmployeeTrainingProfileDto>.Failure("Ocurrió un error al guardar el expediente.");
        }
    }

    public async Task<Result<EmployeeTrainingProfileDto>> ReleaseEmployeeToSoloRouteAsync(ReleaseEmployeeToRouteRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var profile = await _dbContext.EmployeeTrainingProfiles
                .FirstOrDefaultAsync(p => p.Id == request.EmployeeTrainingProfileId && p.CompanyId == companyId && !p.IsDeleted, cancellationToken);

            if (profile == null)
                return Result<EmployeeTrainingProfileDto>.Failure("El expediente de formación no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<ITrainingPolicy>(companyId);

            if (!policy.IsCandidateEligibleForRouteRelease(profile))
            {
                return Result<EmployeeTrainingProfileDto>.Failure(
                    $"El candidato no cumple los criterios de la política de empresa (Horas mínimas requeridas: {policy.MinimumEscuelitaHoursRequired}h, exámenes psicofísicos/antidoping aprobados, o requerimiento de simulador/Seguridad).");
            }

            profile.IsGraduatedAndReleasedToSoloRoute = true;
            profile.GraduationDateUtc = DateTime.UtcNow;
            profile.EvaluationStatus = "GraduadoAprobadoParaRuta";
            profile.PerformanceNotes = (profile.PerformanceNotes ?? "") + $" | Liberado para ruta autónoma por {request.AuthorizingSupervisorUserId} el {DateTime.UtcNow:yyyy-MM-dd}. {request.FinalReleaseNotes}";
            profile.UpdatedAtUtc = DateTime.UtcNow;
            profile.UpdatedBy = request.AuthorizingSupervisorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new EmployeeTrainingProfileDto(
                profile.Id,
                profile.EmployeeId,
                profile.EmployeeNumber,
                profile.EmployeeName,
                profile.Department,
                profile.ProgramType,
                profile.TrainingStartDateUtc,
                profile.GraduationDateUtc,
                profile.IsGraduatedAndReleasedToSoloRoute,
                profile.ClassroomHoursCompleted,
                profile.SimulatorHoursCompleted,
                profile.YardManeuverHoursCompleted,
                profile.SupervisedRouteHoursCompleted,
                profile.TotalTrainingHoursCompleted,
                profile.MentorInstructorEmployeeId,
                profile.MentorInstructorName,
                profile.HasPassedMedicalPsychophysicalExam,
                profile.HasPassedToxicologyAntidopingExam,
                profile.HasPassedCtpatBackgroundSecurityCheck,
                profile.EvaluationStatus,
                profile.PerformanceNotes,
                profile.CompanyId
            );

            return Result<EmployeeTrainingProfileDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al liberar operador {ProfileId} para ruta", request.EmployeeTrainingProfileId);
            return Result<EmployeeTrainingProfileDto>.Failure("Ocurrió un error al autorizar la liberación para ruta.");
        }
    }

    public async Task<Result<IReadOnlyList<CourseAttachmentEvidenceDto>>> GetCourseAttachmentsAsync(int courseId, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CourseAttachmentEvidences
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (courseId > 0)
            {
                query = query.Where(a => a.TrainingCourseId == courseId);
            }

            var attachments = await query
                .OrderByDescending(a => a.CreatedAtUtc)
                .Select(a => new CourseAttachmentEvidenceDto(
                    a.Id,
                    a.TrainingCourseId,
                    a.EmployeeId,
                    a.AttachmentName,
                    a.DocumentType,
                    a.FileExtension,
                    a.ContentType,
                    a.StoragePathOrBlobToken,
                    a.FileSizeBytes,
                    a.Remarks,
                    a.CreatedAtUtc,
                    a.CompanyId
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CourseAttachmentEvidenceDto>>.Success(attachments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar evidencias del curso {CourseId}", courseId);
            return Result<IReadOnlyList<CourseAttachmentEvidenceDto>>.Failure("Ocurrió un error al obtener las evidencias documentales.");
        }
    }

    public async Task<Result<CourseAttachmentEvidenceDto>> CreateCourseAttachmentAsync(CreateCourseAttachmentRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var courseExists = await _dbContext.TrainingCourses
                .AnyAsync(c => c.Id == request.TrainingCourseId && c.CompanyId == request.CompanyId && !c.IsDeleted, cancellationToken);

            if (!courseExists)
                return Result<CourseAttachmentEvidenceDto>.Failure("El curso especificado no existe.");

            var attachment = new CourseAttachmentEvidence
            {
                TrainingCourseId = request.TrainingCourseId,
                EmployeeId = request.EmployeeId,
                AttachmentName = request.AttachmentName,
                DocumentType = request.DocumentType,
                FileExtension = request.FileExtension,
                ContentType = request.ContentType,
                StoragePathOrBlobToken = request.StoragePathOrBlobToken,
                FileSizeBytes = request.FileSizeBytes,
                Remarks = request.Remarks,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "ATTACHMENT-UPLOADER-01"
            };

            _dbContext.CourseAttachmentEvidences.Add(attachment);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CourseAttachmentEvidenceDto(
                attachment.Id,
                attachment.TrainingCourseId,
                attachment.EmployeeId,
                attachment.AttachmentName,
                attachment.DocumentType,
                attachment.FileExtension,
                attachment.ContentType,
                attachment.StoragePathOrBlobToken,
                attachment.FileSizeBytes,
                attachment.Remarks,
                attachment.CreatedAtUtc,
                attachment.CompanyId
            );

            return Result<CourseAttachmentEvidenceDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al adjuntar evidencia al curso {CourseId}", request.TrainingCourseId);
            return Result<CourseAttachmentEvidenceDto>.Failure("Ocurrió un error al registrar la evidencia documental.");
        }
    }
}
